using UnityEngine;
using System.Collections.Generic;
using Sirenix.OdinInspector;

namespace MonorisEngine.Defines
{

    [System.Serializable]
    public struct BaseParam
    {
        // 基礎能力値
        public int maxHP;
        public int STR;
        public int AGI;
        public int DEX;
        public int INT;
        public int VIT; 
        public int LUK;

        // 各種ゲージ
        public float maxStamina; // 最大スタミナ
        public float maxSpecialGauge; // 最大必殺ゲージ量
        public float maxGuardGauge; // 最大ガードゲージ
        public float maxAngerGauge; // 最大怒りゲージ

        // 状態異常耐性
        public float[] ailmentResistMult_Arr;
        [Range(0, 100)] public float stunResistMult; // スタン耐性値（100で完全耐性）
        [Range(0, 100)] public float stunResistMult; // スタン耐性値（100で完全耐性）
        [Range(0, 100)] public float dizzyResistMult; // ぴより耐性値（100で完全耐性）
        [Range(0, 100)] public float sleepResistMult; // 眠り耐性値（100で完全耐性）
        [Range(0, 100)] public float paralyzeResistMult; // 麻痺性値（100で完全耐性）
        [Range(0, 100)] public float poisonResistMult; // 毒耐性値（100で完全耐性）
        [Range(0, 100)] public float burnResistMult; // 火傷性値（100で完全耐性）

        public int ailmentWindDownFrames; // 状態異常終了から行動可能までのフレーム数

        // 遠距離兵装
        public int scopeSeupFrames; // 遠距離兵装の準備にかかるフレーム数
        public int scopeWindDownFrames; // 遠距離兵装を仕舞うのにかかるフレーム数
        public int aimSensibility; // 遠距離兵装の１フレームでの最大回転角度
        [Tooltip("素早く向きを変えられるか、上方回転より向きを変えるか")]
        public bool canQuickAimTurn;

        // リフレッシュモード
        public int refreshEnterFrames;
        public float refreshPerFrame;

        public int endurance; // 忍耐力　ー　コンテキストのangerGaugeが忍耐力を上回ると怒りモードへ
        public float coolOffAnger; // 怒り状態のクールオフ速度
        public float staminaConsumptionMult; // スタミナ消費倍率
        public float staminaRecovery; // スタミナ回復速度
        public float staminaRecovery_atAngry; // 怒り時スタミナ回復速度
        public float dizzyRecovery; // ぴより回復速度

        public bool hasBreakGauge; // ブレイクゲージを持っているか
        /// <summary>1フレームで何%ブレイクゲージを回復するか</summary>
        [Range(0, 100), SuffixLabel("%")] public float healBrakeGaugeMultOneFrame;
        [Range(0, 100), SuffixLabel("%")] public float brokenEnterHPMult; // HP×この値 でBrokenモードへ入る
        public int brokenDuration; // ブロークン状態終了までのフレーム数
        public int justGuardBrokenAdvantage; // ジャスガしたときのブロークン回復フレーム数
    }

    public struct RecoveryPercentagePerFrame
    {

    }


    [System.Serializable]
    public struct DodgePref
    {
        public int totalDodgeFrames; // 合計ドッジフレーム数
        public int dodgeCancellableFrame; // ドッジキャンセルが可能になるフレーム
        public int canJumpCancelFrame; // ジャンプキャンセルが可能になるフレーム
        public int invincibilityEndFrame; // 無敵が終わるフレーム
        public float dodgePower; // ドッジ横方向の推進力
        public float dodgeVerticalPower; // ドッジ縦方向の推進力（最初に一度だけかかる）
        public int dodgeFrictionStartFrame; // ドッジ摩擦が始まるフレーム
        public int dodgeBrakeStartFrame; // ドッジブレーキが始まるフレーム
        public int canDashAttackFrames; // ドッジ開始からこのフレーム数の間に攻擊ボタンでダッシュアタック
        public float dodgeFrictionalForce; // ドッジの摩擦減速。この値だけ毎フレーム速度が引かれる
        public float dodgeBrakingForce; // キャラによるドッジのブレーキ。毎フレーム速度に掛け算
        public int dodgeCooldownFrames; // ドッジクールダウンまでに必要なフレーム数
        public float brakeDodgeEnd; // ドッジ終了時に勢いを殺すためのブレーキ
        public float corneringExternalForce; // 法線が変化したときの外力（ポンと飛ぶ）
        public int dodgeWindDownFrames; // ドッジ終了後の余韻（専用モーション）再生フレーム数
    }

    [System.Serializable]
    public struct ScopingDodgePref
    {
        public int totalDodgeFrames; // 合計ドッジフレーム数
        public int dodgeCancellableFrame; // ドッジキャンセルが可能になるフレーム
        public int canJumpCancelFrame; // ジャンプキャンセルが可能になるフレーム
        public int invincibilityEndFrame; // 無敵が終わるフレーム
        public float dodgePower; // ドッジ横方向の推進力
        public float dodgeVerticalPower; // ドッジ縦方向の推進力（最初に一度だけかかる）
        public int dodgeFrictionStartFrame; // ドッジ摩擦が始まるフレーム
        public int dodgeBrakeStartFrame; // ドッジブレーキが始まるフレーム
        public int canDashAttackFrames; // ドッジ開始からこのフレーム数の間に攻擊ボタンでダッシュアタック
        public float dodgeFrictionalForce; // ドッジの摩擦減速。この値だけ毎フレーム速度が引かれる
        public float dodgeBrakingForce; // キャラによるドッジのブレーキ。毎フレーム速度に掛け算
        public int dodgeCooldownFrames; // ドッジクールダウンまでに必要なフレーム数
        public float brakeDodgeEnd; // ドッジ終了時に勢いを殺すためのブレーキ
        public float corneringExternalForce; // 法線が変化したときの外力（ポンと飛ぶ）
        public int dodgeWindDownFrames; // ドッジ終了後の余韻（専用モーション）再生フレーム数
    }


    [System.Serializable]
    public struct JumpPref
    {
        public int jumpMomentumFrames;
        public float jumpForce;
        public float jumpKnockUpForce;
        public float maxJumpHeight;
        public float minJumpHeight;
        public float jumpEndGravity;
        public float risingGravityMult; // 上昇中の重力にバイアス
        public int maxJumpCount;
        public int coyoteTimeFrames;
    }

    [System.Serializable]
    public struct LandingPref
    {
        [Header("接地接近を検知する高さ (デフォルト0.6f)")]
        public float NearGroundDistance;
        public float fearlessVelocity;
        public float terryfyingVelocity;
        public float painfulVelocity;
        public float toDeadVelocity;
        public int smartLandingFrames;
        public int stableLandingFrames;
        public int painfulLandingFrames;
        public int MiraculousLandingFrames;
        public int hollyShitLandingFrames;
    }

    [System.Serializable]
    public struct StandingUpPref
    {
        public int smartStandUpFrames;
        public int stableStandUpFrames;
        public int painfulStandUpFrames;
        public int miraculousStandUpFrames;
        public int hollyShitStandUpFrames;
        public int smartCanNotMoveFrames;
        public int stableCanNotMoveFrames;
        public int painfulCanNotMoveFrames;
        public int miraculousCanNotMoveFrames;
        public int hollyShitCanNotMoveFrames;
    }

    [System.Serializable]
    public struct DashPref
    {
        public float maxDashSpeed;
        public float turningFriction;
        [Header("この値の時間（sec）方向キー入力が無ければダッシュ終了")]
        public int dashEndCountFrame;
    }

    [System.Serializable]
    public struct ParryPref
    {
        public string parryName; // パリィ攻擊の名称
        public float parryCostStamina; // パリィ攻擊に必要なスタミナ
        public bool canParryInAir; // 空中パリィを許可するか

        [SuffixLabel("F")] public int parryStartupFrames; // パリィ発生までのフレーム数
        [SuffixLabel("F")] public int parryWindowFrames; // パリィ受付フレーム数
        [SuffixLabel("F")] public int parryWindDownFrames; // パリィ後隙フレーム数
        [SuffixLabel("F")] public int parriedStunFrames; // パリィで与えるスタンのフレーム数

        public ResourceGainPref resourceGainMult;
        public ResourceReducePref resourceReduceMult;
        public TakenDamageReducePref damageTakenMult;

        public Vector2 parryMove; // パリィでの移動量
        public Vector2 parryKnockbackPower; // パリィのノックバックパワー
        public Vector2 parryRange; // パリィ判定の範囲
        public Vector2 parryRangePivot; // AttackPoint からパリィ判定までの位置補正 
        public float parryAttackDamage; // パリィ自体の攻撃力
    }

    [System.Serializable]
    public struct BattlePref
    {
        [Header("攻撃時の方向入力しきい値")]
        public float inputThreshold;

        /// <summary>
        /// // 🍙🍙🍙　この間、Mikiri状態になります!!
        /// </summary>
        [Space(20)]
        [Header("溜め開始 → 溜め完了 → 保持 （→ 不発）")]
        public int chargeStartFrames;
        public int chargeThresholdFrames;
        public int chargedHoldingFrames;

        [Space(20)]
        [Header("攻撃中のMass変更")]
        [SerializeField] public float normalMass;
        [SerializeField] public float attackingMass;

        [Space(20)]
        [Header("方向キーによる踏み込み移動距離補正")]
        public float strongMoveMult;
        public float defaultMoveMult;
        public float weakMoveMult;
        [Header("方向キーによる与ノックバック補正")]
        public float strongKnockMult;
        public float weakKnockMult;
        [Space(20)]
        [Header("先行入力受付フレーム数")]
        public int reservationHoldingFrames;
        [Space(20)]
        [Header("被撃時のフラッシュカラー")]
        public Color hitFlashColor;
    }

    [System.Serializable]
    public struct MovingPref
    {
        [Header("足元の横幅　プレイヤーで0.4くらい？")]
        public float footWidth;  // 足元の横幅　0.4くらい？
        public float admitGroundDist; // 接地と認める地面との距離

        [Header("Horizontal")]
        public float maxMoveSpeed;
        public float moveLerp;
        public float fliction;
        public float turningFliction;
        public float landingFliction;
        public float slopeBonusRate; // 斜面を歩く早さ
        public float normalChangeLerp; // 法線がカクッと切り替わらないように
        [Header("空中操作")]
        public float jumpingMoveLerp;
        public float jumpingFliction;
        [Header("溜め中の挙動")]
        [SerializeField, Range(0, 1)] public float chargingHolizontaMoveMult;

        [Space(20)]
        [Header("Vertical")]
        [SerializeField, Range(0, 1)] public float chargingVerticaMoveMult;
        [Header("滑空")]
        public float floatingVerticalMoveMult;
    }


    [System.Serializable]
    public struct GravityPref
    {
        public float risingGravity;
        public float fallingGravity;
        public float OriginalGravity;
        public float knockDawningGravityMult; // ノックアップの下降時の重力にバイアス（ふわっと落とす）
        public float knockUppingGravityMult; // ノックアップの上昇時の重力にバイアス（ふわっと浮かす）
        public float knockUpApexGravityMult; // ノックアップの頂点付近の重力にバイアス　（ふわぁっと）
        public float knockUpApexVelocityY; // Y速度がこの値以下になれば ApecGravityMult（上記バイアス）が働く
        public int aerialFreezeFrames; // 空中で攻擊をうけたときの滞空フレーム数
        [SerializeField, Range(0, 5)] public float chargingGravityMult;
    }

    [System.Serializable]
    public struct SumoPref
    {
        public float sumoForceMult;
        public float primaryDistance;
        public float primarySlipMult;
        public float attackingMaxPushSpeed; // 攻擊中の踏み込みでぶっ飛ばしてしまわないようにこの値でClampをかける
    }





    [CreateAssetMenu(fileName = "NewStats", menuName = "MonorisEngine/PlayerStats")]
    public class CharacterStatsSO : ScriptableObject
    {
        [Header("特殊移動後の速度倍率")]
        public float brakeAttackMoveEnd = 0.1f;

        [Space(20)]
        [Header("パラメータ")]
        public BaseParam baseParam = new BaseParam();

        [Space(20)]
        [Header("ドッジの設定")]
        public DodgePref dodgePref = new();
        public DashPref dashPref = new();
        public DodgePref scopingDodgePref = new();

        [Space(20)]
        [Header("ジャンプの設定")]
        public JumpPref jumpPref = new JumpPref();

        [Space(20)]
        [Header("着地設定")]
        public LandingPref LandingPref = new LandingPref();

        /// <summary>
        /// HP残量や直前の被弾等に応じて立ち上がる早さを変える。
        /// </summary>
        [Space(20)]
        [Header("立ち上がり設定")]
        public StandingUpPref StandUpPref = new StandingUpPref();

        [Space(20)]
        [Header("--- Guard Data Reference ---")]
        public GuardDataSO guardData;

        [Space(20)]
        [Header("パリィ設定")]
        public ParryPref[] parryPrefs;

        [Space(20)]
        [Header("移動設定")]
        public MovingPref movingPref = new MovingPref();

        [Space(20)]
        [Header("重力設定")]
        public GravityPref gravityPref = new GravityPref();

        [Space(20)]
        [Header("攻撃時に利用する変数")]
        public BattlePref battlePref = new BattlePref();

        [Space(20)]
        [Header("押し合い問答")]
        public SumoPref sumoPref = new SumoPref();
    }

}
