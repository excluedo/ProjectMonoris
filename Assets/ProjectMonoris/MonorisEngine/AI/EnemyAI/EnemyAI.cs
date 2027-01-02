using UnityEngine;using System.Linq;using System.Collections.Generic;
using MonorisEngine.Directors;
using MonorisEngine.Core;
using MonorisEngine.Defines;
using MonorisEngine.Logic.EnemyAI.Ambient;
using MonorisEngine.Logic.EnemyAI.Decision;



namespace MonorisEngine.Logic.EnemyAI
{
    public class EnemyAI : IEnemyAI
    {

        AIPhaseData[] phases;
        AIPhaseData phase;
        EnemyAISetting setting;

        // 重いSqrt演算を回避するため距離の２乗をストックしておく
        float[] _sqrDetectionRanges; 

        bool canSee; // ターゲット発見状態かどうか
        int currentPhase; // 現在のエネミーフェイズ番号

        // コンストラクタ
        public EnemyAI(ref CharacterContext ctx)
        {
            currentPhase = 0;

            // 不変なるメンバ変数を代入
            phases = ctx.MyAIBehavior.enemyPhases; // 敵の全フェーズデータ

            // 初期フェーズをセット
            if (phases.Length > 0)
            {
                phase = phases[currentPhase];
                setting = phase.aiSetting; // 敵の行動理念
            }

            // 重いSqrt演算を回避するため索敵範囲をニ乗してストック
            var aiBehavior = ctx.MyAIBehavior;
            int length = aiBehavior.enemyPhases.Length;
            _sqrDetectionRanges = new float[length];
            for(int i = 0; i < length; i++)
            {
                float r = aiBehavior.enemyPhases[i].aiSetting.detectionRange;
                _sqrDetectionRanges[i] = r * r;
            }

            // 最大攻撃射程を記憶させておく
            UpdateAggressiveRange(ref ctx);
        }


        // property
        public AIPhaseData PhaseData => phase;
        public EnemyAISetting Setting => setting;




        public void UpdateAggressiveRange(ref CharacterContext ctx)
        {
            //var allAttacks = ctx.BodyCtx.attackSet.GetAttacksList();
            //if (allAttacks == null || allAttacks.Count == 0) return;

            //float maxReach = allAttacks.Max(atk => atk.reach.Xmax);
            //ctx.enemyAI.aggressiveRange = maxReach;
        }


        public void DecideNextAction(ref CharacterContext ctx)
        {
            // 破棄されたキャラの参照（Missing）が残っていたら安全に null 化してお掃除

            // コントローラ入力の初期化
            ResetAllInput(ref ctx);


            // フェーズ移行があればフェーズデータの更新
            if (ctx.enemyAI.currentEnemyPhase != currentPhase)
            {
                // （タイピング面倒なので）メンバ変数を更新
                ctx.enemyAI.currentEnemyPhase = currentPhase; // 現在のフェーズデータ
                setting = phases[currentPhase].aiSetting; // 敵の行動理念
                ctx.enemyAI.sqrDetectionRange = _sqrDetectionRanges[currentPhase]; // 索敵距離
            }


            // 状態判断
            if (ctx.state.isDizzy) // ぴより中は何もしない
                return;

            if (ctx.state.isPhaseTransition) // フェーズ移行モーション中
                return;

            // フェーズ遷移を判断
            if (ctx.stateOfLive.currentHealth 
                <=  ctx.MyStats.baseParam.maxHP * phases[currentPhase].hpThreshold)
            {
                if (currentPhase < phases.Length - 1)
                {
                    ctx.state.isPhaseTransition = true;
                    currentPhase++;
                    return;
                }

            }


            // 床の検知
            ctx.AISystems.GroundCheck.CheckGroundForward(ref ctx);


            Vector2 targetPosition;

            // 一番近いターゲットのポジション、ターゲットまでの距離を取得
            (targetPosition, ctx.enemyAI.sqrDistanceToTarget, ctx.enemyAI.targetCol) = GetTargetPlayerInfo(ref ctx);


            float distance = ctx.enemyAI.sqrDistanceToTarget; // ターゲットとの距離
            Vector2 targetVector = Vector2.zero; // ターゲットとの角度差

            // 敵の索敵センスによってターゲットを探す
               /*　絶対見つけるマンの場合にdetectionRangeを書き忘れたときのため　👇️条件追加 */
            if (_sqrDetectionRanges[currentPhase] >= distance || setting.senseType == SenseType.Absolute) 
            {
                // 絶対見つけるマンと感覚で見つけるマン
                if (setting.senseType == SenseType.Absolute || setting.senseType == SenseType.Presence)
                {
                    canSee = true;
                    ( _ , targetVector) = SearchTarget(ref ctx, targetPosition); // ターゲットとの角度差を取得
                }

                // 視力だのみの索敵
                else
                {
                    (canSee, targetVector) = SearchTarget(ref ctx, targetPosition);

                    // 接触があれば発見状態にする
                    if (ctx.state.isSumoOffering)
                    {
                        canSee = true;
                        targetVector = (targetPosition - (Vector2)ctx.physics.position).normalized;
                    }
                }

               

            }

            // 発見したら　FoundTarget　ステートへ
            if (!ctx.enemyAI.isFoundTarget && !ctx.enemyAI.isKeepSearching && canSee)
                ctx.state.foundTarget = true;

            // 見つけたよフラグを更新
            ctx.enemyAI.isFoundTarget = canSee;


            // 視野角度（おめめの角度 ・ 頭の角度?）の更新
            if (canSee && targetVector != Vector2.zero)
            {
                Vector2 angle = ctx.enemyAI.currentViewAngle; 
                Vector2 nextViewAngle = Vector2.Lerp(angle, targetVector, setting.viewAngleLerp);
                ctx.enemyAI.currentViewAngle = nextViewAngle.normalized;
            }


            // 見失った
            if (ctx.enemyAI.isFoundTarget && !canSee)
            {
                ctx.enemyAI.isFoundTarget = false;
                ctx.enemyAI.isKeepSearching = true;
                ctx.enemyAI.keepSearchingTimeCount = setting.searchDuration; // サーチタイマーセット！
            }


            // みつからないよ～（クゥ～ン…）
            if (ctx.enemyAI.isKeepSearching)
            {
                if (ctx.enemyAI.keepSearchingTimeCount > 0)
                    ctx.enemyAI.keepSearchingTimeCount--;

                else
                {
                    ctx.enemyAI.isKeepSearching = false;
                    ctx.enemyAI.isLingering = true;
                    ctx.enemyAI.lingeringTimeCount = setting.lingeringDuration; // 残留タイマーセット！
                }
            }


            // みつからなくてくやしい（残留ウロウロ）
            if (ctx.enemyAI.isLingering)
            {
                if (ctx.enemyAI.lingeringTimeCount > 0)
                    ctx.enemyAI.lingeringTimeCount--;

                else
                {
                    ctx.enemyAI.isLingering = false;
                }
            }



            // ターゲットとの距離によってアクションを決定
            if (canSee)
                DecideAction(ref ctx, targetPosition);
            else
                AmbientMove(ref ctx);


                // バイタル計算

                // 怒りゲージ上昇計算



                SetContext_IsTiltStick(ref ctx); // スティック入力決定後に実行
        }



        /// <summary>
        /// 一番近いプレイヤーまでの距離を計算して返す
        /// </summary>
        /// <returns>一番近いプレイヤーまでの距離</returns>
        (Vector2, float, Collider2D) GetTargetPlayerInfo(ref CharacterContext ctx)
        {

            float minSqrDist = float.MaxValue;
            Vector2 targetPosition = Vector2.zero;
            Collider2D playerCol = null;

            // 複数プレイヤーの中からターゲットを決める（マルチプレイやらんけど (ﾉ´∀｀*)ﾃﾍｯ ）
            foreach (var player in GameDirector.Instance.ActiveCharacterList)
            {
                Vector2 playerPos = player.GetMyPosition;
                playerCol = player.GetContext.MyCollider;

                // 🌟 ここが「皆伝」のキレ味！ sqrMagnitude で比較！（計算負荷バカ軽い！）
                float sqrDist = (playerPos - (Vector2)ctx.physics.position).sqrMagnitude;

                // プレイヤーが複数いれば近いヤツを狙う
                if (sqrDist < minSqrDist)
                {
                    minSqrDist = sqrDist;
                    targetPosition = playerPos;
                }
            }

            float finalSqrDistance = (minSqrDist == float.MaxValue) ? 0 : minSqrDist;
            return (targetPosition, finalSqrDistance,  playerCol);
        }


        /// <summary>
        /// 視力頼みの索敵
        /// </summary>
        /// <param name="target">ターゲットプレイヤーのTransform.position</param>
        /// <returns>ターゲットが見つかればTrue, Trueの場合はターゲットとの角度差を返す（Falseなら180）</returns>
        (bool, Vector2) SearchTarget(ref CharacterContext ctx, Vector2 target)
        {
            // 自分からターゲットへのベクトル（アンカーポイントである自分を引く）
            Vector2 targetVector = target - (Vector2)ctx.physics.position;

            Vector2 viewAngle; // 自分の視線ベクトル

            int myDirection = ctx.charaCtx.characterDirection >= 0 ? 1 : -1;

            // ターゲット発見状態ならターゲットの方向
            if (canSee)
            {
                viewAngle = ctx.enemyAI.currentViewAngle;
            }
            // キョロキョロモードのとき
            else if (ctx.enemyAI.currentAmbientType == AmbientMoveType.Sentry)
            {
                viewAngle = ctx.enemyAI.currentViewAngle;
            }
            // そうでなければ自分の向きをベクトルで取得
            else
            {
                viewAngle = ctx.charaCtx.characterDirection >= 0 ? Vector2.right : Vector2.left;
            }

            // 内積計算で自分の視野ベクトルとターゲットとの角度差を算出
            Vector2 targetNormal = targetVector.normalized;
            float dot = Vector2.Dot(viewAngle, targetNormal);

            // 内積結果が自分の視野角以内ならばターゲット発見 Σ( 'д') !!
            // pref.viewAngleはCosθ（内積結果）なので仲良し度（どっちがより大きいか・1に近いか）で判断
            if (dot >= setting.viewAngle)
            {
                // あとは視線上に障害物（Ground）が無いかをチェック！
                LayerMask ground = GameDirector.Instance.groundLayer;
                bool groundCheck = !Physics2D.Linecast(ctx.physics.position, target, ground);

                return (groundCheck, targetNormal);
            }

            return (false, Vector2.zero);
        }



        void DecideAction(ref CharacterContext ctx, Vector2 targetPosition)
        {
            // ターゲットまでの距離
            float sqrDist = ctx.enemyAI.sqrDistanceToTarget;

            float nearDist = setting.nearDistance;
            float aggressiveDist = ctx.enemyAI.aggressiveRange;
            float currentRange = setting.detectionRange /* ここに状態異常時の視野減衰倍率などを淹れる */;

            // 索敵範囲が狭まっている場合
            if (nearDist <= currentRange) nearDist = currentRange;
            if (aggressiveDist <= currentRange) aggressiveDist = currentRange;

            // sqrに変換
            float sqrNearDist = nearDist * nearDist;
            float sqrAggressiveDist = aggressiveDist * aggressiveDist;
            float sqrCurrentRange = currentRange * currentRange;
            
            // ターゲットとの距離によってアクションを決定
            if (sqrDist <= sqrAggressiveDist) // 攻擊が当たる間合いに入った
            {
                // 繰り出す攻擊を選定・取得
                ctx.currentAttackData = ctx.AISystems.CombatDecision.DecideCombatAction(ref ctx);
            }
            else if (sqrDist <= sqrNearDist)
            {

            }
            else if (sqrDist <= sqrCurrentRange)
            {

            }
        }


        void AmbientMove(ref CharacterContext ctx)
        {
            ctx.AISystems.Ambient.AmbientRoutine(ref ctx);
        }


        void ResetAllInput(ref CharacterContext ctx)
        {
            ctx.charaCtx.moveInput = Vector2.zero;
            ctx.charaCtx.isDodgeDown = false;
            ctx.charaCtx.isDodgePress = false;
            ctx.charaCtx.isDodgeRelease = false;
            ctx.charaCtx.isJumpPress = false;
            ctx.charaCtx.isJumpDown = false;
            ctx.charaCtx.isAttackPress = false;
            ctx.charaCtx.isAttackDown = false;
            ctx.charaCtx.isSmashPress = false;
            ctx.charaCtx.isSmashDown = false;
            ctx.charaCtx.isSpecialPress = false;
            ctx.charaCtx.isSpecialDown = false;
            ctx.charaCtx.isSpecialRelease = false;
        }

        void SetContext_IsTiltStick(ref CharacterContext ctx)
        {
            ctx.charaCtx.isTiltMoveStick = ctx.Systems.Moving.IsTiltMoveStick(ref ctx);
        }




#if UNITY_EDITOR

        public void DrawViewGismo(ref CharacterContext ctx)
        {
            Vector3 myPos = ctx.physics.position;
            int dir = ctx.charaCtx.characterDirection;

            var setting = ctx.MyAIBehavior.enemyPhases[ctx.enemyAI.currentEnemyPhase].aiSetting;

            float range = setting.detectionRange; // 索敵距離
            float viewCos = setting.viewAngle; // 例：0.707（45度）

            float halfAngle = Mathf.Acos(Mathf.Clamp(viewCos, -1f, 1f)) * Mathf.Rad2Deg; // 度数に変換
            float totalAngle = halfAngle * 2.0f; // 視野角45度だとすると、視野のトータルは90度！

            // 扇形の端っこのベクトルを計算
            Vector3 forward = (dir >= 0) ? Vector3.right : Vector3.left;
            Vector3 fromDirection = Quaternion.Euler(0, 0, -halfAngle) * forward; //下側の境界線へ回転

            // Sceneビューにメガホン視野を投影
            UnityEditor.Handles.color = new Color(0f, 1f, 1f, 0.15f); // 半透明シアン
            UnityEditor.Handles.DrawSolidArc(myPos, Vector3.forward, fromDirection, totalAngle, range);

            // 境界線をくっきりさせるためにワイヤーフチドリも描画
            UnityEditor.Handles.color = new Color(0f, 1f, 1f, 0.6f);
            UnityEditor.Handles.DrawWireArc(myPos, Vector3.forward, fromDirection, totalAngle, range);
            // 扇の２つの直線（壁）も繋いでドロー
            Gizmos.color = new Color(0f, 1f, 1f, 0.6f);
            Gizmos.DrawLine(myPos, myPos + fromDirection * range);
            Vector3 toDirection = Quaternion.Euler(0, 0, totalAngle) * fromDirection;
            Gizmos.DrawLine(myPos, myPos + toDirection * range);
        }

#endif


        // End Of Class
    }

    // End Of Name Space
}