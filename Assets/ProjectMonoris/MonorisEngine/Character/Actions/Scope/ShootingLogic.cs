using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;
using MonorisEngine.Directors;
using MonorisEngine.Directors.Tools;

namespace MonorisEngine.Logic
{

    public class ShootingLogic : IShootingLogic
    {
        int fireCooldownCounter;


        public void ShootingInitialization(ref CharacterContext ctx)
        {
            fireCooldownCounter = 0;

            // 銃ごとの画面内同時存在上限を BulletDataSO からセット
            if (ctx.BulletData != null)
            {
                ctx.Systems.ShootingInfo.SetNewBullet(ctx.BulletData.maxOnScreenBullets);
            }
        }

        public void TickShooting(ref CharacterContext ctx)
        {
            if (fireCooldownCounter > 0)
            {
                fireCooldownCounter--;
            }

            // Shoot 入力がない、または連射クールタイム中なら何もしない
            if (!ctx.charaCtx.isFlarePress || fireCooldownCounter > 0) return;

            var gunData = ctx.RWPData;
            var bulletData = ctx.BulletData;
            if (gunData == null || bulletData == null) return;

            int launchAngle = ctx.Systems.Scope.CurrentAimAngle;
            Vector2 muzzlePos = ctx.equipCtx.rangedWPBeer.MuzzlePos.position;

            ShooterInfo shooterInfo = new ShooterInfo
            {
                shooterTransform = ctx.Systems.myBeer.GetMyHandPivot,
                myTeam = ctx.myTeam,
                targetTeams = ctx.targetTeams,
                shootingDex = ctx.MyStats.baseParam.DEX,
                shootingLuk = ctx.MyStats.baseParam.LUK
            };

            ShootingGunInfo gunInfo = new ShootingGunInfo
            {
                shootingInfo = ctx.Systems.ShootingInfo,
                bulletData = ctx.BulletData,
                spawnPosition = muzzlePos,
                launchAngle = launchAngle
            };

            // プールから弾を発射
            if (BulletPoolManager.Instance.Spawn(shooterInfo, gunInfo, gunData))
            {
                // 連射間隔（銃の基本値 + 弾側の補正値）をセット
                fireCooldownCounter = Mathf.Max(1, gunData.fireRateFrames + bulletData.fireRateFrames);

                // リコイル（照準軸の180度真逆方向へ自身を後退させる）
                if (gunData.shootingRecoilForce > 0f)
                {
                    Vector2 launchDir = BulletAngleTable.DegToNormalizedDir(launchAngle);
                    ctx.Systems.Moving.PushVelocityRequest(
                        ref ctx, -launchDir * gunData.shootingRecoilForce, VelocityMode.Add
                        );
                }

            }
        }


        // End Of Class
    }

    // End Of Name Space
}