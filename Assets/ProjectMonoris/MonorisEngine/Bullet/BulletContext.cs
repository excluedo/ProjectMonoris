using UnityEngine;
using MonorisEngine.Defines;
using MonorisEngine.Controllers;
using MonorisEngine.Logic;

namespace MonorisEngine.Core
{

    public struct BulletContext
    {
        public float dt;

        public BulletSystems Systems;

        public RangedWeaponDataSO gunData; // ガンデータ
        public BulletDataSO bulletData; // バレットデータ
        public ShooterInfo shooterInfo; // 発射したキャラクターの情報
        public ShootingGunInfo gunInfo; // 発射方向・発射位置・ベースダメージ

        public float currentSpeed; // 現在のスピード
        public Vector2 currentVelocity; // 現在の移動速度ベクトル
        public Vector2 currentPosition; // 現在位置
        public Vector2 currentDirNormal; // 現在の向きの単位ベクトル
        public int currentBulletAngle; // 現在のバレットの飛行角度（-180°～180°）

        public int remainingLifeFrames; // 残り寿命フレーム（LifeTimeFramesから減算）
        public int remainingPenetration; // 残り貫通枚数
        public int remainingBounce; // 残り跳ね返り回数

        public bool isAlive; // 生存フラグ

        public IBulletMonoBeer MyBeer => Systems.BulletBeer;
        public IBulletController MyController => Systems.BulletController;
        public IBulletCalculator Calculator => Systems.BulletCalculator;

       
    }

    public struct BulletSystems
    {
        public IBulletMonoBeer BulletBeer; // バレットプレハブに付くMonoBeer
        public IBulletController BulletController; // バレットのコントローラ
        public IBulletCalculator BulletCalculator; // バレット用計算機
    }

    public static class CreateBulletSystems
    {
        public static void CreateSystems(ref BulletContext bulletCtx, IBulletMonoBeer bulletBeer)
        {
            bulletCtx.Systems.BulletBeer = bulletBeer;
            bulletCtx.Systems.BulletController = new BulletController(ref bulletCtx);
            bulletCtx.Systems.BulletCalculator = new BulletCalculator();
        }
    }

    // End Of Name Space
}