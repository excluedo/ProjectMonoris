using UnityEngine;using Sirenix.OdinInspector;
namespace MonorisEngine.Defines
{

    [CreateAssetMenu(fileName = "NewBullet", menuName = "MonorisEngine/BulletData")]
    public class BulletDataSO : ScriptableObject
    {
        [Header("💣 基本情報")]
        public string bulletId = "bullet_gatling_01";
        public string bulletName = "BulletName";
        public Sprite bulletSprite; // 弾丸の見た目（TrailRendererなどを含む）
        public float boxSize = 0.2f; // 正方形1個のサイズ（AABBで接触判定を回すため、当たり判定は正方形）
        public int segmentCount = 1; // boxSize × segmentCount = 弾丸の当たり判定
        public int maxOnScreenBullets = 30; // 何発分のプールを作成するか
        public int fireRateFrames = 0; // Gunの発射間隔にプラス
        public bool isLongLazer = false; // True で 障害物に当たると当たった場所を頂点として反射していくレーザーになる
        public bool canDestroy = true; // 銃弾破壊攻擊で破壊できるか

        // ==========================================
        [Header("📐 弾道・移動物理（Trajectory & Physics）")]
        // ==========================================
        public BulletTrajectoryType trajectoryType = BulletTrajectoryType.Straight;

        [Tooltip("初速")]
        public float bulletSpeedMult = 1.0f; // バレットのスピード倍率

        [Tooltip("加速度（0なら定速、プラスなら徐々に加速、マイナスなら減速）")]
        public float acceleration = 0.0f;

        [Tooltip("最高速度制限")]
        public float maxSpeed = 40.0f;


        // --- 誘導弾（Homing）用パラメータ ---
        [ShowIf("trajectoryType", BulletTrajectoryType.Homing)]

        [Header("--- 誘導・旋回設定 ---")]
        [Tooltip("直で吸い付くSet（自機向け）か、慣性で膨らんで再加速するAdd（敵ボス向け）か")]
        public VelocityMode velocityMode = VelocityMode.Set;

        [Tooltip("ターゲットを動的に再検索する間隔（5フレーム周期でCPU超軽量！）")]
        public int searchTargetPerFrames = 5;
        [Tooltip("ターゲットを動的に再検索する回数")]
        public int searchTargetCount = 60;
        [Tooltip("１フレームで旋回できる角度")]
        public int rotateAimDegPerFrame = 5;

        [Header("--- 溜め・停止演出（Juice） ---")]
        [Tooltip("旋回を開始する前の減速摩擦（ピタッ!!を防止するなめらかブレーキ）")]
        public float turningFriction = 0.9f;
        [Tooltip("旋回時にその場に一瞬溜める（加速させない）フレーム数")]
        public int turningStop = 0; // ターンするときにこのフレーム数その場にとどまる


        // --- 重力弾（Gravity）用パラメータ ---
        [ShowIf("trajectoryType", BulletTrajectoryType.Gravity)]
        [Tooltip("弾丸にかかる重力倍率")]
        public float gravityScale = 1.0f;


        // --- サイン波弾（SineWave）用パラメータ ---
        [ShowIf("trajectoryType", BulletTrajectoryType.SineWave)]
        public float waveAmplitude = 1.5f; // 振幅（横ゆれの大きさ）
        public float waveFrequency = 10.0f; // 周波数（ゆれの速さ）


        // ==========================================
        [Header("⏱️ 判定・寿命・貫通・生成（Hit & Penetration）")]
        // ==========================================
        [SuffixLabel("F")]
        [Tooltip("弾丸の自然消滅までの寿命フレーム")]
        public int lifeTimeFrames = 180;

        [Tooltip("HitBoxの判定半径")]
        public float hitRadius = 0.3f;

        [Tooltip("敵を貫通できる枚数（0なら1体に当たって消滅、3なら3体貫通、-1で無限貫通！）")]
        public int penetrationCount = 0;

        [Tooltip("地形（壁・地面）に当たった時に跳ね返る回数（0なら即消滅）")]
        public int bounceCount = 0;

        [Tooltip("跳ね返り時の速度維持率（1.0ならエネルギー減衰なし）")]
        public float bounceBounciness_X = 0.8f;
        public float bounceBounciness_Y = 0.8f;

        [Tooltip("消滅時に生成するプレハブ")]
        public GameObject createVanishingPrefab;

        // ==========================================
        [Header("💥 ダメージ・状態異常・与ノックバック")]
        // ==========================================
        [Tooltip("GunDataの基本威力にかけるダメージ補正倍率")]
        public float damageMult = 1.0f;
        public float criticalMult = 1.0f;

        public BulletKnockbackType knockbackType = BulletKnockbackType.Directional;

        [Tooltip("爆発物フラグ（ Despawn 時に爆発する）")]
        public bool isExprosive = false;
        [Tooltip("爆発半径")]
        [EnableIf("isExprosive", true)]
        public float explosionRadius = 1.5f;

        [Tooltip("敵に与えるヒットストップフレーム")]
        [SuffixLabel("F")] public int hitStopFrames = 4;

        //[Tooltip("属性（物理・炎・氷・雷・聖・闇など）")]
        //public ElementType elementType = ElementType.Physical;

        //[Tooltip("状態異常の蓄積値（例：凍結値、毒値）")]
        //public float statusAilmentBuildup = 0.0f;

        // ==========================================
        [Header("✨ VFX & SE 演出")]
        // ==========================================
        public GameObject hitVFXPrefab; // 敵着弾時VFX
        public GameObject terrainHitVFXPrefab; // 地形着弾時VFX
        public GameObject vanishVFXPrefab; // 消滅時VFX
        public AudioClip hitSE; // 着弾SE
        public AudioClip bounceSE; // 跳ね返りSE
        public AudioClip vanishSE; // 消滅SE



        // End Of Class
    }

    // End Of Name Space
}

public class BulletData
{
    
}
