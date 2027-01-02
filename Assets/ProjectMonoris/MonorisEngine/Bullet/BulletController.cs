using UnityEngine;using System.Collections.Generic;using MonorisEngine.Directors;
using MonorisEngine.Directors.Tools;
using MonorisEngine.Core;
using MonorisEngine.Defines;
using MonorisEngine.Logic;
using MonorisEngine.Physics;

namespace MonorisEngine.Controllers
{

    public class BulletController : IBulletController
    {
        IBulletMonoBeer bulletBeer;
        Vector2[] collisionsPosition;

        readonly Collider2D[] hitResults = new Collider2D[7];
        readonly List<Collider2D> alreadyHitTargets = new();
        ContactFilter2D hitFilter;


        public BulletController(ref BulletContext bulletCtx)
        {
            bulletBeer = bulletCtx.MyBeer;
        }


        public void Initialization(ShooterInfo shooterInfo, ShootingGunInfo gunInfo, RangedWeaponDataSO gunData)
        {
            ref var bulletCtx = ref bulletBeer.GetBulletContext;

            var bulletData = gunInfo.bulletData;
            bulletCtx.gunData = gunData; // ガンデータ
            bulletCtx.bulletData = bulletData; // バレットデータ
            bulletCtx.shooterInfo = shooterInfo; // 射撃者からの必要情報
            bulletCtx.gunInfo = gunInfo; // 銃からの必要情報

            bulletCtx.currentSpeed = gunData.bulletSpeed * bulletData.bulletSpeedMult; // 初速スピード
            bulletCtx.currentDirNormal = BulletAngleTable.DegToNormalizedDir(gunInfo.launchAngle); // 方向単位ベクトル
            bulletCtx.currentVelocity = bulletCtx.currentSpeed * bulletCtx.currentDirNormal; // 初速ベクトル
            bulletCtx.currentPosition = gunInfo.spawnPosition; // 初期位置
            bulletCtx.currentBulletAngle = gunInfo.launchAngle; // バレットの向き（角度）

            bulletCtx.remainingLifeFrames = bulletData.lifeTimeFrames; // 寿命
            bulletCtx.remainingPenetration = bulletData.penetrationCount; // 貫通枚数
            bulletCtx.remainingBounce = bulletData.bounceCount; // 跳弾回数

            bulletCtx.Calculator.InitializeBulletCalculator(bulletData);

            bulletCtx.isAlive = true; // 生存フラグ

            int count = Mathf.Max(bulletData.segmentCount, 1); // バレットの当たり判定（正方形）がいくつ並ぶか
            collisionsPosition = new Vector2[count]; // 当たり判定リスト
            collisionsPosition[0] = gunInfo.spawnPosition; // リストの当たり判定１番さんの初期位置を確定

            Vector2 stepOffset = bulletCtx.currentDirNormal * bulletData.boxSize; // 発射方向に boxSize 分だけ進む1ステップのオフセット量

            // 1つ前のAABB座標から stepOffset 分ずらして次の判定Boxを配置
            for (int i = 1; i < count; i++)
            {
                collisionsPosition[i] = collisionsPosition[i - 1] + stepOffset;
            }

            alreadyHitTargets.Clear();

            // ターゲットチームに応じた HitBox レイヤーを設定
            LayerMask targetMask = 0;
            if (shooterInfo.targetTeams != null)
            {
                foreach (var t in shooterInfo.targetTeams)
                {
                    if (t == TeamType.Enemy) targetMask 
                            |= GameDirector.EnemyHitBoxLayer | GameDirector.EnemyPlacementHitBoxLayer;
                    if (t == TeamType.Player) targetMask
                            |= GameDirector.PlayerHitBoxLayer | GameDirector.PlayerPlacementHitBoxLayer;
                }
            }
            hitFilter = new ContactFilter2D
            {
                useLayerMask = true,
                useTriggers = false,
            };
            hitFilter.SetLayerMask(targetMask);

        }


        public void Tick(ref BulletContext bulletCtx)
        {
            // 寿命管理
            if (--bulletCtx.remainingLifeFrames < 0)
            {
                DeSpawnSelf(ref bulletCtx);
                return;
            }

            var calculator = bulletCtx.Calculator;

            Vector2 nextVelocity = bulletCtx.bulletData.trajectoryType switch
            {
                BulletTrajectoryType.Straight => calculator.CalculateStraightVelocity(ref bulletCtx),
                BulletTrajectoryType.Homing => calculator.CalculateHomingVelocity(ref bulletCtx),
                BulletTrajectoryType.Gravity => calculator.CalculateGravityVelocity(ref bulletCtx),
                BulletTrajectoryType.LaserInstant => calculator.CalculateLaserInstantVelocity(ref bulletCtx),
                BulletTrajectoryType.SineWave => calculator.CalculateSineWaveVelocity(ref bulletCtx),
                _ => Vector2.zero,
            };
            Vector2 moveAmount = nextVelocity * bulletCtx.dt;
            Vector2 boxSizeVec = new Vector2(bulletCtx.bulletData.boxSize, bulletCtx.bulletData.boxSize);

            // 壁との衝突判定（先頭〜全セグメントで最も近い衝突を調べる）
            float minWallHitDist = 1f;
            Vector2 wallHitNormal = Vector2.zero;
            bool hasWallHit = false;

            foreach (var wall in GameDirector.Instance.StaticWallList)
            {
                if (wall == null) continue;

                for (int i = 0; i < collisionsPosition.Length; i++)
                {
                    Bounds segBounds = new Bounds(collisionsPosition[i], boxSizeVec);
                    if (AABBCalculator.SweepAABB(segBounds, moveAmount, wall.bounds, out float dist, out Vector2 normal))
                    {
                        if (dist < minWallHitDist)
                        {
                            minWallHitDist = dist;
                            wallHitNormal = normal;
                            hasWallHit = true;
                        }
                    }
                }
            }

            Vector2 finalMoveAmount = moveAmount;

            if (hasWallHit)
            {
                // 衝突地点まで移動
                finalMoveAmount = moveAmount * minWallHitDist;

                if (bulletCtx.remainingBounce > 0)
                {
                    // 跳ね返り（速度ベクトルを壁の法線で反射）
                    bulletCtx.remainingBounce--;
                    bulletCtx.currentVelocity = Vector2.Reflect(nextVelocity, wallHitNormal);

                    Vector2 reflectedDir = Vector2.Reflect(bulletCtx.currentDirNormal, wallHitNormal);
                    bulletCtx.currentBulletAngle = BulletAngleTable.NormalizedDirToAngleDeg(reflectedDir);
                    bulletCtx.currentDirNormal = BulletAngleTable.DegToNormalizedDir(bulletCtx.currentBulletAngle);

                    if (bulletCtx.bulletData.trajectoryType == BulletTrajectoryType.Gravity)
                    {
                        // グレネードタイプなら、跳ね返ったときの速度を抑える（リアルな挙動にするため）
                        var vel = bulletCtx.currentVelocity;
                        var data = bulletCtx.bulletData;
                        bulletCtx.currentVelocity = new Vector2(
                            vel.x * data.bounceBounciness_X, vel.y * data.bounceBounciness_Y
                            );
                    }
                }
                else
                {
                    // 跳ね返り回数が尽きたら消滅
                    DeSpawnSelf(ref bulletCtx);
                    return;
                }
            }


            // 全セグメントの座標を更新しつつ、キャラとの当たり判定
            for (int i = 0; i < collisionsPosition.Length; i++)
            {
                collisionsPosition[i] += finalMoveAmount;

                Vector2 knockDir = BulletAngleTable.DegToNormalizedDir(bulletCtx.currentBulletAngle);


                int hitCount = Physics2D.OverlapBox(collisionsPosition[i], boxSizeVec, 0f, hitFilter, hitResults);
                for (int k = 0; k < hitCount; k++)
                {
                    Collider2D col = hitResults[k];

                    if (TryApplyHitToTarget(ref bulletCtx, col, knockDir) == false) continue;

                    // 貫通判定
                    if (bulletCtx.remainingPenetration > 0)
                    {
                        bulletCtx.remainingPenetration--;
                    }
                    else
                    {
                        DeSpawnSelf(ref bulletCtx);
                        return;
                    }
                }
            }

            // 論理座標と見た目の座標を同期
            bulletCtx.currentPosition = collisionsPosition[0];
            bulletCtx.MyBeer.ChangeMyWorldPosition(bulletCtx.currentPosition);
            bulletCtx.MyBeer.ChangeMyRotation(bulletCtx.currentBulletAngle);

        }


        bool TryApplyHitToTarget(ref BulletContext bulletCtx, Collider2D col, Vector2 knockDir)
        {
            if (alreadyHitTargets.Contains(col)) return false;

            ICharacterMonoBeer targetBeer = GameDirector.Instance.GetActiveCharacter(col);
            if (targetBeer == null) return false;

            ref CharacterContext targetCtx = ref targetBeer.GetContext;
            if (targetCtx.battleCtx.isInvincible) return false; // 相手が無敵状態なら無視

            alreadyHitTargets.Add(col);

            // ダメージ通知を組み立てて相手へ送信
            if (!targetCtx.state.isHitStopping || !targetCtx.battleCtx.isAttackerHitStop)
            {
                DamagedNotification notify = CreateBulletDamageNotification(ref bulletCtx, knockDir);
                targetCtx.battleCtx.damagedNotification = notify;
                targetCtx.Systems.Broadcaster.BroadcastDamageNotification(ref targetCtx, ref notify);
            }

            return true;
        }


        DamagedNotification CreateBulletDamageNotification(ref BulletContext bulletCtx, Vector2 knockDir)
        {
            DamagedNotification notify = new();
            notify.Default();

            // ※ ダメージ式は後で StatFormulaSO に繋ぎ替え可
            float baseDamage = 
                bulletCtx.gunData.attackPowerMult * bulletCtx.bulletData.damageMult * bulletCtx.shooterInfo.shootingDex;
            notify.damage = baseDamage;

            notify.hitReaction = new HitReactionRequest
            {
                forceVector = knockDir * 5f, // 仮のノックバック力
                knockbackFrames = 8,
                hitStopFrames = bulletCtx.bulletData.hitStopFrames,
                shakeIntensity = GameDirector.Instance.baseShakeIntensity,
                shakeFrames = GameDirector.Instance.baseShakeDuration,
                flashFrames = GameDirector.Instance.baseFlashDuration
            };

            return notify;
        }


        void DeSpawnSelf(ref BulletContext bulletCtx)
        {
            // 爆発物設定されていれば、消滅位置で範囲判定！
            if (bulletCtx.bulletData.isExprosive && bulletCtx.bulletData.explosionRadius > 0f)
            {
                // 直撃時にすでに登録されたターゲットがあればクリアして爆風判定する（または二重ヒット防止ならそのまま）
                alreadyHitTargets.Clear();

                int hitCount = Physics2D.OverlapCircle(
                    bulletCtx.currentPosition,
                    bulletCtx.bulletData.explosionRadius,
                    hitFilter,
                    hitResults
                    );

                for (int i = 0; i < hitCount; i++)
                {
                    Collider2D col = hitResults[i];
                    Vector2 dir = ((Vector2)col.transform.position - bulletCtx.currentPosition);
                    Vector2 knockDir = dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector2.up;

                    TryApplyHitToTarget(ref bulletCtx, col, knockDir);
                }
            }

            // ※ createVanishingPrefab があればここで生成！

            bulletCtx.isAlive = false;
            BulletPoolManager.Instance.DeSpawn(
                bulletBeer.GetMyObject, bulletCtx.gunInfo.shootingInfo, bulletCtx.shooterInfo.myTeam);
        }


       


        // End Of Class
    }

    // End Of Name Space
}