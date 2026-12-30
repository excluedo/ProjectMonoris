using UnityEngine;using System.Collections.Generic;using System.Linq;
using MonorisEngine.Directors;
using MonorisEngine.Core;
using MonorisEngine.Defines;
using MonorisEngine.Physics;


namespace MonorisEngine.Logic.EnemyAI.Decision
{
    public class CombatDecision : IAI_Combat
    {
        EnemyAISetting pref;

        int currentPhase;

        // コンストラクタ
        public CombatDecision(ref CharacterContext ctx)
        {
            if (ctx.MyAIBehavior.enemyPhases.Length > 0)
                pref = ctx.MyAIBehavior.enemyPhases[0].aiSetting;
        }


        public AttackDataSO DecideCombatAction(ref CharacterContext ctx)
        {

            var evaluator = ctx.EvaluatorSys;
            List<AttackDataSO> validAttackList = GetValidAttackList(ref ctx);

            foreach (var atk in validAttackList.ToArray())
            {
                // ヒット判定発生フレームのターゲットの位置を予測して、当たらないと判断した技は除外する
                if (!JudgeAccuratelyHitRange(ref ctx, atk)) validAttackList.Remove(atk);
            }

            AttackDataSO attackData = evaluator.Logicist.ApplyLogicistThinking(ref ctx);


            return attackData;
        }


        List<AttackDataSO> GetValidAttackList(ref CharacterContext ctx)
        {
            var attackSet = ctx.MyAttackSet;
            List<AttackDataSO> candidates = new List<AttackDataSO>();

            if (ctx.state.isGrounded) // 接地中
            {
                // チャージ完了状態なら溜めスマッシュ、そうでなければ通常こうげきをリストに追加
                if (ctx.battleCtx.isCharged) candidates.AddRange(attackSet.ChargedGround.GetAttacksList());
                else candidates.AddRange(attackSet.Ground.GetAttacksList());

                // 必殺技が打てる状態なら必殺技リストを追加
                if (ctx.stateOfLive.isSpecialReady) candidates.AddRange(attackSet.SpecialGround.GetAttacksList());
            }
            else // 空中
            {
                // チャージ完了状態なら溜めスマッシュ、そうでなければ通常こうげきをリストに追加
                if (ctx.battleCtx.isCharged) candidates.AddRange(attackSet.ChargedAir.GetAttacksList());
                else candidates.AddRange(attackSet.Air.GetAttacksList());

                // 必殺技が打てる状態なら必殺技リストを追加
                if (ctx.stateOfLive.isSpecialReady) candidates.AddRange(attackSet.SpecialAir.GetAttacksList());
            }

            // クールタイム中の技を除外する
            var skillCoolMap = ctx.battleCtx.skillCoolMap;
            candidates.RemoveAll(atk => skillCoolMap.ContainsKey(atk));

            return candidates;
        }


        bool JudgeAccuratelyHitRange(ref CharacterContext ctx, AttackDataSO _attackData)
        {
            // キャラの１フレームの移動距離を確認して、指定範囲に収まればスキル使用、そうでなければスタンバイフラグを立てておく
            var targetCol = ctx.enemyAI.targetCol;
            ICharacterMonoBeer targetBeer = GameDirector.Instance.GetActiveCharacter(targetCol);
            if (targetBeer == null) return false;

            // 相手の現在の速度を取得
            var targetCtx = targetBeer.GetContext;
            Vector2 targetVel = targetCtx.physics.currentVelocity;

            // ヒットボックス発生フレームまでのターゲットの移動距離を、現在のターゲットの速度より予測
            var hitFrame = _attackData.hitStartFrame;
            float totalTime = hitFrame * GameDirector.Instance.framePerSec;
            float targetGravity = targetCtx.physics.currentGravity;
            Vector2 totalMoving;

            if (targetCtx.state.isGrounded)
            {
                // 地上なら水平移動のみ
                totalMoving = new Vector2(targetVel.x * totalTime, 0f);
            }
            else
            {
                // 空中なら放物線運動（ y = v0 * t + 0.5 * g * t^2
                float predictedY = (targetVel.y * totalTime) + (0.5f * targetGravity * totalTime * totalTime);
                totalMoving = new Vector2(targetVel.x * totalTime, predictedY);
            }

            // 予測地点
            Vector2 startPos = targetCtx.physics.position;
            Vector2 targetPredictedPosition = startPos + totalMoving;

            // ターゲットから一番近いGroundオブジェクトを取得
            targetCtx.Systems.GroundAABB.FloorChecker(ref targetCtx);
            Collider2D closestWall = targetCtx.Systems.GroundAABB.GetClosestFloorCollider;

            // 相手のAABBが移動ルート上で壁や床に激突するかスキャン

            if (closestWall != null && AABBCalculator.SweepAABB(
                targetCol.bounds, totalMoving, closestWall.bounds, out float hitDist, out Vector2 normal))
            {
                // 壁にぶつかった位置の確定
                Vector2 wallHitPos = startPos + (totalMoving * hitDist);
                targetPredictedPosition = wallHitPos;

                // 横壁に激突した場合
                if (Mathf.Abs(normal.x) > 0.7f) // 横壁だった場合は、さらに↓落下
                {
                    float t1 = totalTime * hitDist; // 激突までの時間
                    float t2 = totalTime * (1f - hitDist); // 残りの時間

                    // 激突時点のY速度　→　残り時間の垂直落下量
                    float hitVelY = targetVel.y + (targetGravity * t1);
                    float remainingY = (hitVelY * t2) + (0.5f * targetGravity * t2 * t2);

                    // 床がない場合の落下予定Y座標
                    float unconstrainedY = wallHitPos.y + remainingY;

                    // StaticWallList から落下ルート上の床を検索
                    float extentsX = targetCol.bounds.extents.x; // extents で横幅の半分の位置
                    float extentsY = targetCol.bounds.extents.y; // extents で縦幅の半分の位置

                    float feetStartY = wallHitPos.y - extentsY; // 落下開始時の足元Y
                    float feetTargetY = unconstrainedY - extentsY; // 落下完了時の足元Y 

                    float highestFloorY = float.MinValue;

                    // シーン内の全床AABBと数式比較
                    foreach (var wall in GameDirector.Instance.StaticWallList)
                    {
                        if (wall == null) continue;
                        Bounds w = wall.bounds;

                        // X軸の範囲が被っているか？（キャラの幅の中に床があるか）
                        if (wallHitPos.x + extentsX > w.min.x && wallHitPos.x - extentsX < w.max.x)
                        {
                            // 落下スタート地点より下、かつ落下予定地より上にある床か？
                            if (w.max.y <= feetStartY + 0.1f && w.max.y >= feetTargetY)
                            {
                                if (w.max.y > highestFloorY)
                                {
                                    highestFloorY = w.max.y; // 一番高い床を保持！
                                }
                            }
                        }
                    }

                    // 床が見つかればその床の上で着地をストップ！無ければそのまま空中落下
                    if (highestFloorY > float.MinValue)
                    {
                        targetPredictedPosition.y = highestFloorY + extentsY; // 床の上面＋足元オフセット =（キャラの中心）
                    }
                    else
                    {
                        targetPredictedPosition.y = unconstrainedY;
                    }
                }
            }

            // Calm バイアス適用
            // calmMult: 1.0f（完璧に未来位置を狙う）〜 -1.0f（頭に血が上り現在位置しか見えない）
            float calm = ctx.MyAIBehavior.enemyPhases[ctx.enemyAI.currentEnemyPhase]
                .aiSetting.enemyRank.calmMult;
            float calmWeight = Mathf.Clamp01((calm + 1.0f) * 0.5f); // -1~1 を 0.0~1.0 に正規化

            // Calmの高さに応じて、相手の現在地（startPos）と未来予測地（targetPredictedPosition）をLerp補完
            Vector2 finalTargetPos = Vector2.Lerp(startPos, targetPredictedPosition, calmWeight);

            // 最終算出された targetPos が攻撃範囲（ヒットボックス）にはいっているか判定
            return IsInAttackRange(ctx.physics.position, finalTargetPos, _attackData);

        }


        public bool IsInAttackRange(Vector2 position, Vector2 targetPosition, AttackDataSO _attackData)
        {
            Vector2 dist = targetPosition - position;
            dist.x = Mathf.Abs(dist.x);
            var range = _attackData.reach;

            return dist.x >= range.Xmin && dist.x <= range.Xmax && dist.y >= range.Ymin && dist.y <= range.Ymax;
        }

    }

}

