using UnityEngine;using Sirenix.OdinInspector;
namespace MonorisEngine.Defines
{

    [CreateAssetMenu(fileName = "NewGun", menuName = "MonorisEngine/GunData")]
    public class RangedWeaponDataSO : ScriptableObject
    {
        [Header("🔫 基本情報")]
        public string rangedWPName = "RangedWeaponName";
        [PreviewField(60), HideLabel]
        public Sprite rangedWPSprite;

        // ==========================================
        [Header("🎯 構え（GunReady）＆ エイム設定")]
        // ==========================================
        [Tooltip("空中での構え許可")]
        public bool canScopeInAir = true;

        [Tooltip("空中構え中の落下速度倍率（小さいほどゆっくり降りる）")]
        [Range(0f, 1f)] public float scopingHoverMult = 0.15f;

        [Tooltip("構え中の向き変更を許可するか")]
        public bool canChangeScopingDir;

        [Tooltip("構えの回転角度制限（正面方向）最小値（推奨：270以上～360(0)～90以下）")]
        public int scopeRotationLimit_Min = 270;
        [Tooltip("構えの回転角度制限（正面方向）最大値（推奨：Min以上～360(0)～90以下）")]
        public int scopeRotationLimit_Max = 90;

        [Tooltip("構えにかかる時間倍率（銃の重さや複雑さを演出）")]
        public float scopeSetupTimeMult = 1.0f;
        [Tooltip("仕舞うのにかかる時間倍率（銃の重さや複雑さを演出）")]
        public float scopeWindDownTimeMult = 1.0f;

        [Tooltip("構え中の移動速度倍率（0.5なら歩き移動？）")]
        [Range(0f, 1f)] public float scopingMoveSpeedMult = 0.5f;

        [Tooltip("スティックによる照準軸の追従速度倍率")]
        public float aimSensibilityMult = 1.0f;

        [Tooltip("エイムガイドライン（レーザーサイト）の色")]
        public Color aimLineColor = Color.red;

        [Tooltip("照準線の射程距離")]
        public float aimLineLength = 15.0f;

        // ==========================================
        [Header("🌀 吸収（GunAbsorb）＆ Recoil権ストック設定")]
        // ==========================================
        [Tooltip("Recoil権を1ストック溜めるのに必要な吸収時間（フレーム）")]
        public int absorbRequiredTime = 60;

        [Tooltip("チャージして保持できる最大Recoil権ストック数")]
        [Range(1, 7)] public int maxRecoilStock = 3;

        [Tooltip("吸収完了時にピカッと光るVFXプレハブ")]
        public GameObject absorbCompleteVFX;

        // ==========================================
        [Header("💥 射撃（Standard Shoot）設定")]
        // ==========================================
        public GameObject muzzleFlashPrefab; // マズルフラッシュVFX

        [SuffixLabel("F")] public int fireRateFrames = 10; // 連射間隔（フレーム）
        public float bulletSpeed = 25.0f; // 弾速
        public float attackPowerMult = 1.5f; // ダメージ倍率
        public float bulletKnockbackForce = 2.0f; // 与ノックバック力（×バレットの単位ベクトル方向にノックバックさせる）

        [Tooltip("射撃時のリコイルフォース（Kickback）")]
        public float shootingRecoilForce = 2.0f; // この値×照準軸の180度真逆方向へ自身を後退させる

        // ==========================================
        [Header("🚀 エナジーチャージ＆フルミネイトバスター（Fulminate Buster）設定")]
        // ==========================================
        [Tooltip("最大溜めに使えるリコイルストック")]
        public int maxUsingRecoil = 3;

        [Tooltip("１リコイルストック分のチャージに必要なフレーム")]
        public int chargeFramesPerOneStock = 45;

        [Tooltip("通常弾に対するダメージ倍率")]
        public float recoilDamageMult = 1.5f;

        [Tooltip("ストック１つ分に対する自機へのリコイルフォース（空中撃ちでジャンプ移動にも使える！）")] 
        public float recoilForcePerOneStock = 3.0f; // この値×チャージストック数×照準軸の180度真逆方向へ自身を後退させる

        [SuffixLabel("F")] public int recoilHitStopFrames = 12; // フルミネイトバスター１ストック辺りのヒットストップ
        public float recoilCameraShakeForce = 0.8f; // カメラシェイク強度

        // ==========================================
        [Header("🎵 SE＆サウンド効果")]
        // ==========================================
        public AudioClip shootSE;
        public AudioClip recoilShootSE;
        public AudioClip absorbLoopSE;
        public AudioClip absorbCompleteSE;



        // End Of Class
    }

    // End Of Name Space
}
