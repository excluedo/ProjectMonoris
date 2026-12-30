using UnityEditor;using UnityEngine;using System.Collections.Generic;
using MonorisEngine.Directors;
using MonorisEngine.Core;
using MonorisEngine.Defines;



namespace MonorisEngine.Physics
{

    public class FutureSightResolver : IOracleCaster
    {
        List<RaycastHit2D> groundCastResults;
        List<RaycastHit2D> enemyCastResults;

        int frameCounter;


        public FutureSightResolver()
        {
            groundCastResults = new List<RaycastHit2D>();
            enemyCastResults = new List<RaycastHit2D>();
        }



        public void CastAndResolvePath(ref CharacterContext ctx)
        {
            // コライダーが無ければリターン
            var boxCol = ctx.MyCollider;
            if (boxCol == null || !boxCol) return;

            // Sumo判定初期化
            ctx.state.isSumoOffering = false;


            float dt = ctx.deltaTime;

            Vector2 velocity = ctx.physics.currentVelocity;
            float gravity = ctx.physics.currentGravity;
            Rigidbody2D rb = ctx.MyRb;

            //今フレームの進みたい距離を計算
            Vector2 moveDistance = new Vector2(velocity.x, (velocity.y - gravity * dt)) * dt; // 秒速 * 時間
            Vector2 finalMoveDist = Vector2.zero;
            float skinWidth = 0.02f; // 埋まらないための薄い皮

            // 判定の前にオブジェクトへの埋まりこみを解消
            Depenetration(ref ctx);

            ctx.physics.myAABB = ctx.MyCollider.bounds;

            // 🌟 儀式：物理座標を強制的に最新化せよ！！！
            // これを入れないと rb.Cast は古い場所（めり込んだ場所）で判定してしまいますぞ！
            Physics2D.SyncTransforms();



            // 三顧之礼（最大３回の未来予知ループ）
            for (int i = 0; i < 3; i++)
            {
                if (moveDistance.sqrMagnitude < 0.000000001f) break;

                float minHitDist = float.MaxValue;  // 移動距離から何％の位置に壁があるか（0.0f ～ 1.0f）
                Vector2 hitNormal = Vector2.zero;
                bool hasHit = false;

                // 数理スキャン：GameDirectorの壁リストを全捜査
                foreach (var wall in GameDirector.Instance.StaticWallList)
                {
                    // 自分のAABBと壁のAABBの交差距離を計算
                    if (AABBCalculator.SweepAABB(ctx.physics.myAABB, moveDistance, wall.bounds, out float dist, out Vector2 normal))
                    {
                        if (dist < minHitDist)
                        {
                            minHitDist = dist;
                            hitNormal = normal;
                            hasHit = true;
                        }
                    }
                }

                if (!hasHit)
                {
                    finalMoveDist += moveDistance; // 障害物なし！
                    break;
                }

                // 壁の手前までの距離を確定
                float actualDistToWall = moveDistance.magnitude * minHitDist;
                float safeDist = Mathf.Max(0, actualDistToWall - skinWidth);
                finalMoveDist += moveDistance.normalized * safeDist;

                // 残りのエネルギー（leftover）を滑りベクトルに変換
                Vector2 leftover = moveDistance * (1.0f - minHitDist);
                moveDistance = CalculateSlide(leftover, hitNormal);


                // 頭が天井にげきとつ
                if (hitNormal.y < -0.5f) // 60度より急なのは壁！
                {
                    // 頭をうったのでY↑速度をパージします
                    ctx.Systems.Moving.PushVelocityRequest(ref ctx, 0, VelocityMode.SetVerticalOnly);
                    ctx.physics.currentVelocity.y = 0;
                    moveDistance.y = 0;
                }


                // 壁激突時のX速度のパージ
                if (Mathf.Abs(hitNormal.x) > 0.866f) // 60度より急なのはは壁！
                {
                    ctx.Systems.Moving.PushVelocityRequest(ref ctx, 0, VelocityMode.SetHorizontalOnly);
                    ctx.physics.currentVelocity.x = 0;
                    moveDistance.x = 0;
                }
            }

            // 最終的な移動量をBrew
            ctx.physics.movingThisFrame = finalMoveDist;

            if (ctx.actionCtx.isDodgeOffering) // 自分がドッジ中
            {
                ctx.physics.movingThisFrame = finalMoveDist;
                return;
            }


            // 敵をスキャン
            ICharacterMonoBeer hitEnemyBeer = null;
            Vector2 enemyHitNormal = Vector2.zero;
            bool hasEnemyHit = false;
            float minEnemyHitDist = float.MaxValue;

            foreach (var enemyBeer in GameDirector.Instance.ActiveCharacterList)
            {
                if (enemyBeer == null) continue;

                ref var enemyCtx = ref enemyBeer.GetContext;
                var charaCol = enemyBeer.GetMyCollider;

                // 破棄済み（Missing）または Null のコライダー、自分自身はスルー
                if (charaCol == null || !charaCol) continue;
                if (charaCol == ctx.MyCollider) continue;

                // すり抜け判定中ははSumoしない
                if (ctx.battleCtx.canPassThroughEnemies || enemyCtx.battleCtx.canPassThroughEnemies)
                {
                    continue;
                }

                // ドッジ中はすり抜ける
                if (ctx.actionCtx.isDodgeOffering || enemyCtx.actionCtx.isDodgeOffering)
                {
                    continue;
                }

                // ドテッ☆中はすり抜ける
                if (ctx.state.isKnockDown || enemyCtx.state.isKnockDown)
                {
                    continue;
                }

                // 起き上がり中はすり抜ける
                if (ctx.state.isStandUpping || enemyCtx.state.isStandUpping)
                {
                    continue;
                }

                // ノックバック中はSumoしない
                if (ctx.state.isKnockbacking || enemyCtx.state.isKnockbacking)
                {
                    continue;
                }

                // エアリアル吹き飛びの地上付近で1フレームSumoしてしまう、とかのガード
                if (ctx.state.isKnockUpping || enemyCtx.state.isKnockUpping ||
                    ctx.state.isKnockFalling || enemyCtx.state.isKnockFalling ||
                    ctx.state.isBlownAway || enemyCtx.state.isBlownAway)
                {
                    continue;
                }

                // Dysonの効果を打ち消さないように
                if (ctx.battleCtx.isApplyDysonForce || enemyCtx.battleCtx.isApplyDysonForce)
                {
                    continue;
                }

                // フェーズ移行中にSumoされたらカッコ悪いやろが！！
                if (ctx.state.isPhaseTransition || enemyCtx.state.isPhaseTransition ||
                    ctx.state.isAngerMax || enemyCtx.state.isAngerMax)
                {
                    continue;
                }

                // 崖際ブレーキ中にSumoされて押されて死ぬのは切ない(T_T)
                if (ctx.enemyAI.isBrakingOnNearCliff || enemyCtx.enemyAI.isBrakingOnNearCliff)
                {
                    continue;
                }

                // HappyDeleteモーション中に障害物にならないように
                if (ctx.stateOfLive.currentHealth <= 0 || enemyCtx.stateOfLive.currentHealth <= 0)
                {
                    continue;
                }

                // お互いが地上にいるときのみSumoを評価する
                if (!ctx.state.isGrounded || !enemyCtx.state.isGrounded)
                {
                    continue; // どちらかが空中にいる、もしくは衝突判定がOFFなら後述Sumo をスルーする
                }

                // 自分のAABBと相手のAABBの交差距離を計算
                if (AABBCalculator.SweepAABB(
                    ctx.physics.myAABB, finalMoveDist, enemyBeer.GetMyCollider.bounds, out float dist, out Vector2 normal)
                    )
                {
                    if (dist < minEnemyHitDist)
                    {
                        minEnemyHitDist = dist;
                        enemyHitNormal = normal;
                        hasEnemyHit = true;
                        hitEnemyBeer = enemyBeer; // 衝突した相手を記録
                    }
                }
                // すでに重なっているかをチェックして重なっていれば引き離す
                else
                {
                    if (enemyBeer != null)
                    {
                        // 重なっているか調べて、重なっていれば互いゆるりと距離をとる
                        SoftDepenetration(ref ctx, enemyBeer);
                    }
                }
            }

            if (hasEnemyHit) // 敵と衝突している
            {
                if (hitEnemyBeer != null)
                {
                    float actualEnemyHitDist = finalMoveDist.magnitude * minEnemyHitDist;
                    // 押し合い問答❤️❤️
                    Vector2 nextVelocity = Sumo(
                        ref ctx, hitEnemyBeer, actualEnemyHitDist, enemyHitNormal, ctx.physics.currentVelocity);

                    ctx.physics.currentVelocity.x = nextVelocity.x; // Velocityガッチャンコの後だからここは直接代入
                    finalMoveDist.x = nextVelocity.x * dt;
                }
            }


            // 押し合いのあとにもう一度壁チェック
            float minWallHitDist = float.MaxValue; // 移動距離から何％の位置に壁があるか（0.0f ～ 1.0f）
            Vector2 wallHitNormal = Vector2.zero;
            bool hasWallHit = false;

            foreach(var wall in GameDirector.Instance.StaticWallList)
            {
                // 自分のAABBと壁のAABBで未来予知スキャン
                if (AABBCalculator.SweepAABB(ctx.physics.myAABB, finalMoveDist, wall.bounds, out float dist, out Vector2 normal))
                {
                    // 乗っている床は無視
                    if (normal.y > 0.5f) continue;

                    if (dist < minWallHitDist)
                    {
                        minWallHitDist = dist;
                        wallHitNormal = normal;
                        hasWallHit = true;
                    }
                }
            }

            if (hasWallHit)
            {
                // 本物の「横壁」や「天井」があったらその手前でピタッと停止
                float actualDistToWall = finalMoveDist.magnitude * minWallHitDist;
                float safeDist = Mathf.Max(0, actualDistToWall - 0.02f);
                finalMoveDist = finalMoveDist.normalized * safeDist;
            }


            // 今フレームの移動距離決定！
            ctx.physics.movingThisFrame = finalMoveDist;

        }



       



        /// <summary>
        /// オブジェクトの重なり（埋まりこみ）解消（押し出し）
        /// </summary>
        void Depenetration(ref CharacterContext ctx)
        {
            for ( int i = 0; i < 5; i++)
            {
                Collider2D overlap = ctx.Systems.GroundAABB.GetOverlapGround(ref ctx);

                if (overlap == null) return; // 重なっているGroundが無ければリターン

                Bounds bounds = overlap.bounds; // 重なっているGroundのAABB
                Bounds myBounds = ctx.physics.myAABB; // 自分のAABB

                // 上下左右の重なりを比べ、一番距離の短い方へ押し出す //
                Vector2 purgeX = new Vector2(bounds.min.x - myBounds.max.x , 0);
                if (Mathf.Abs(purgeX.x) > Mathf.Abs(bounds.max.x - myBounds.min.x))
                    purgeX.x = bounds.max.x - myBounds.min.x;

                Vector2 purgeY = new Vector2(0, bounds.min.y - myBounds.max.y);
                if (Mathf.Abs(purgeY.y) > Mathf.Abs(bounds.max.y - myBounds.min.y))
                    purgeY.y = bounds.max.y - myBounds.min.y;

                //Vector2 purgeOverlapDist = (purgeX.sqrMagnitude < purgeY.sqrMagnitude) ? purgeX : purgeY;

                float velX = Mathf.Abs(ctx.physics.currentVelocity.x);
                float velY = Mathf.Abs(ctx.physics.currentVelocity.y);

                Vector2 purgeOverlapDist;
                if (velX > velY)
                {
                    // 横移動メインなら、縦方向の押し戻し（Y）に「1.5倍」のめり込みペナルティをかけ、横押し出し（X）を優先！
                    purgeOverlapDist = (purgeX.sqrMagnitude < purgeY.sqrMagnitude * 1.5f) ? purgeX : purgeY;
                }
                else
                {
                    // 縦移動メインなら、横方向の押し戻し（X）に「1.5倍」のペナルティをかけ、縦押し出し（Y）を優先！
                    purgeOverlapDist = (purgeY.sqrMagnitude < purgeX.sqrMagnitude * 1.5f) ? purgeY : purgeX;
                }


                // もろもろの更新
                ctx.Systems.myBeer.ChangeMyPosition(purgeOverlapDist);
                Physics2D.SyncTransforms(); // ポジションチェンジの結果を即時反映
                ctx.physics.position += (Vector3)purgeOverlapDist;
                ctx.physics.myAABB.center += (Vector3)purgeOverlapDist;
            }
        }



        public void SoftDepenetration(ref CharacterContext ctx, ICharacterMonoBeer enemyBeer)
        {
            ref var enemyCtx = ref enemyBeer.GetContext;

            if (ctx.actionCtx.isDodgeOffering || enemyCtx.actionCtx.isDodgeOffering ||
                ctx.battleCtx.canPassThroughEnemies || enemyCtx.battleCtx.canPassThroughEnemies)
            {
                frameCounter = 0;
                return;
            }

            Bounds myBounds = ctx.physics.myAABB;
            Bounds enemyBounds = enemyBeer.GetContext.physics.myAABB;

            // お互いのAABBが重なっているか？
            if (myBounds.Intersects(enemyBounds))
            {
                if (frameCounter == 0)
                    frameCounter = 10;

                // X軸のめり込み量を算出
                float overlapX = Mathf.Min(myBounds.max.x - enemyBounds.min.x, enemyBounds.max.x - myBounds.min.x);
                if (overlapX <= 0) return;

                // 押し戻す方向
                float directionX = Mathf.Sign(myBounds.center.x - enemyBounds.center.x);
                if (directionX == 0) directionX = ctx.charaCtx.characterDirection;

                float pushAmount;
                // フレームが1（最終フレーム）になったら、完全に重ならない位置に動かす
                if (frameCounter == 1)
                {
                    pushAmount = (overlapX + 0.1f) * directionX;
                }
                else
                {
                    // 残りフレーム数で均等に割った今フレームの押し出し位置
                    pushAmount = (overlapX / frameCounter) * directionX;
                }

                // 自分と相手に半分ずつ移動リクエスト
                ctx.Systems.myBeer.ChangeMyPosition(new Vector2(pushAmount * 0.5f, 0));

                enemyCtx.Systems.myBeer.ChangeMyPosition(new Vector2(-pushAmount * 0.5f, 0));


                // 物理座標の同期をして、1フレームカウント減らす
                frameCounter--;
                Physics2D.SyncTransforms();
            }
            else
            {
                frameCounter = 0; // 重なりが消えたら安全のためカウントリセット
            }
        }



        Vector2 CalculateSlide(Vector2 leftOver, Vector2 normal)
        {
            float dot = Vector2.Dot(leftOver, normal);
            Vector2 slippedVector = leftOver;

            if (dot < 0) // 🌟 速度が「面に向かっている（Dotがマイナス）時だけスライドさせる！
            {
                slippedVector = leftOver - normal * dot; // 斜面を滑るように移動
            }
            else // 🌟 と思っていたけど接地時も斜面に沿うようにスライドさせる！
            {
                slippedVector = leftOver - normal * dot;
            }

            return slippedVector;
        }

        //Vector2 CalculateDownhillMove(Vector2 move, Vector2 normal)
        //{
        //    float dot = Vector2.Dot(move, normal);

        //    Vector2 downhillVector = move * dot;

        //    if (dot < 0)
        //    {
        //        move -= downhillVector;
        //    }
        //    else
        //    {

        //    }
        //    Vector2 downhillVector = move * dot;

        //    return move + downhillVector;
        //}


        // Hakkeyyoi Hakkeyyoi Nokotta Nokotta //
        Vector2 Sumo(
            ref CharacterContext ctx, ICharacterMonoBeer enemyBeer, float distance, Vector2 normal, Vector2 myVelocity
            )
        {

            SumoPref pref = ctx.MyStats.sumoPref;
            float primaryDistance = pref.primaryDistance;

            Vector2 myFinalV;
            Vector2 enemyFinalV;
            Vector2 enemyVellocity = enemyBeer.GetContext.physics.currentVelocity;

            float myMass = ctx.physics.mass;
            float enemyMass = enemyBeer.GetContext.physics.mass;
            float myAbsPower = myMass * Mathf.Abs(myVelocity.x);
            float enemyAbsPower = enemyMass * Mathf.Abs(enemyVellocity.x);

            if (ctx.state.isAttacking)

            // ゼロ除算・NaN回避
            if (myAbsPower + enemyAbsPower <= 0.0001f) return myVelocity; // 0.0001fはFloatのブレ対処

            float safeDenominator = myAbsPower + enemyAbsPower + 0.01f;

            myFinalV = new Vector2
                // ↓分母安全化と制限
               (myVelocity.x * enemyAbsPower / safeDenominator * pref.sumoForceMult,
               myVelocity.y);

            enemyFinalV = new Vector2
                (myVelocity.x * myAbsPower / safeDenominator * pref.sumoForceMult, 0);

            Debug.Log($"{ctx.MyCollider.name}:{GetType().Name} myFinalV={myFinalV} enemyFinalV={enemyFinalV} safeDenominator={safeDenominator}");

            if (Mathf.Abs(normal.x) > 0.01f && distance <= primaryDistance)
            {
                float overlapDepth = primaryDistance - distance;
                float totalMass = myMass + enemyMass;

                float myPrimaryX = 
                    (overlapDepth * pref.primarySlipMult / totalMass * enemyMass) * normal.x;
                float enemyPrimaryX =
                    (overlapDepth * pref.primarySlipMult / totalMass * myMass) * -normal.x;

                myFinalV.x += myPrimaryX;
                enemyFinalV.x += enemyPrimaryX;
                Debug.Log($"{ctx.MyCollider.name}:{GetType().Name} myFinalV={myFinalV} enemyFinalV={enemyFinalV} overlapDepth={overlapDepth}");
            }

            ctx.state.isSumoOffering = true;


            ref var enemyCtx = ref enemyBeer.GetContext; // 相手のお茶を拝借

            if (ctx.state.isAttacking) // 攻擊中の踏み込みでぶっ飛ばしてしまうのを防ぐ
            {
                var maxPushSpeed = ctx.MyStats.sumoPref.attackingMaxPushSpeed;
                myFinalV.x = Mathf.Clamp(myFinalV.x, -maxPushSpeed, maxPushSpeed);
                enemyFinalV.x = Mathf.Clamp(enemyFinalV.x, -maxPushSpeed, maxPushSpeed);
            }

            enemyCtx.state.isSumoOffering = true; // 君は～…ボクと～……Sumo中なんだぞっ!!♡
            enemyCtx.Systems.Moving.PushVelocityRequest(
                ref enemyCtx, enemyFinalV, VelocityMode.Add); 


            return myFinalV;
        }



#if UNITY_EDITOR

        public void DrawFuturePath(ref CharacterContext ctx)
        {
            Gizmos.color = Color.green;
            Vector3 start = ctx.physics.position;
            Vector3 end = start + (Vector3)ctx.physics.movingThisFrame;
            Gizmos.DrawLine(start, end);
            Gizmos.DrawWireSphere(end, 0.2f);
        }

#endif

        // End Of Class
    }


    public static class AABBCalculator
    {
        /// <summary>
        /// 2つのAABB（軸平行境界ボックス）間におけるスイープ（移動予測）衝突判定を行います。
        /// 指定された移動ベクトル（move）に沿って移動した際、最初に衝突する位置の割合（0.0f〜1.0f）と衝突面の法線ベクトルを算出します。
        /// </summary>
        /// <param name="b1">移動を行うオブジェクト（自分）のAABB Bounds</param>
        /// <param name="move">今フレームで試行する移動量ベクトル</param>
        /// <param name="b2">判定対象（壁・床・敵など）のAABB Bounds</param>
        /// <param name="hitDist">衝突が発生するまでの移動割合（0.0f: 即座に衝突 〜 1.0f: 衝突なし/移動完了）</param>
        /// <param name="normal">衝突した面の法線ベクトル（壁の向いている方向）</param>
        /// <returns>移動経路上で衝突が発生した場合は true、衝突しなかった場合は false</returns>
        public static bool SweepAABB(Bounds b1, Vector2 move, Bounds b2, out float hitDist, out Vector2 normal)
        {
            hitDist = 1.0f; // 1.0 = 衝突なし
            normal = Vector2.zero;

            // 移動量が0の軸においては重なっていなければ衝突はしない（0除算予防）
            if (move.x == 0)
            {
                if (b1.max.x <= b2.min.x || b1.min.x >= b2.max.x) return false;
            }
            if (move.y == 0)
            {
                if (b1.max.y <= b2.min.y || b1.min.y >= b2.max.y) return false;
            }

            // 衝突までの距離を軸ごとに計算
            float xInvEntry, yInvEntry, xInvExit, yInvExit; // 入口座標と出口座標

            if (move.x > 0)
            {
                xInvEntry = b2.min.x - b1.max.x;
                xInvExit = b2.max.x - b1.min.x;
            }
            else
            {
                xInvEntry = b2.max.x - b1.min.x;
                xInvExit = b2.min.x - b1.max.x;
            }

            if (move.y > 0)
            {
                yInvEntry = b2.min.y - b1.max.y;
                yInvExit = b2.max.y - b1.min.y;
            }
            else
            {
                yInvEntry = b2.max.y - b1.min.y;
                yInvExit = b2.min.y - b1.max.y;
            }

            float xEntry, xExit, yEntry, yExit;

            // 衝突までの時間比率（0.0～1.0）を算出（衝突までの距離が移動距離の何％にあたるのかを計算）
            xEntry = (move.x == 0) ? float.NegativeInfinity : xInvEntry / move.x; // 前はMathf.Abs(vx)だった。今はバグ中
            xExit = (move.x == 0) ? float.PositiveInfinity : xInvExit / move.x;
            yEntry = (move.y == 0) ? float.NegativeInfinity : yInvEntry / move.y;
            yExit = (move.y == 0) ? float.PositiveInfinity : yInvExit / move.y;

            // 最も遅い進入時間が本当の衝突時間
            float entryTime = Mathf.Max(xEntry, yEntry); // 例：10%でX軸が進入しても実際の着地はYが50％で進入したとき

            // 出口はX軸かY軸かどちらか早く出た方
            float exitTime = Mathf.Min(xExit, yExit); // ダミー（壁をすり抜けたいとかで出口計算が必要であればあとで追加しよう）

            // 衝突判定ロジック（重なりがあれば衝突！）
            // A: XとYの重なり期間に共通部分がない（ニアミス）
            // B: 衝突が未来すぎる（1.0f以降）
            // C: 衝突が過去である（0.0f未満）
            if (entryTime > exitTime || xEntry > 1.0f || yEntry > 1.0f || entryTime < -0.01f)
                return false;

            hitDist = entryTime;

            // 法線の確定：どっちの軸が先に当たったか
            if (xEntry > yEntry)
                normal = (move.x > 0) ? Vector2.left : Vector2.right;
            else
                normal = (move.y > 0) ? Vector2.down : Vector2.up;

            //// 移動ベクトルが壁の法線と同じ方向（内積が0以上＝離れる、または平行移動）を向いているなら、衝突とはみなさない！
            //if (Vector2.Dot(move, normal) >= 0.0f)
            //    return false;

            return true;

        }
    }

    // End Of Name Space
}


