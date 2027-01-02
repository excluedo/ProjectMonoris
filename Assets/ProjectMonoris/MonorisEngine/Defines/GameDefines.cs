using System.Collections.Generic;using UnityEngine;using Sirenix.OdinInspector;
using MonorisEngine.Core;

namespace MonorisEngine.Defines
{


    public class GameDefines { }

    public enum TeamType { Player, Enemy, Another } // ＊＊ここは後に修正


    public struct MyBeerData
    {
        public LayerMask myLayer;
        public LayerMask myFlyingLayer;
        public LayerMask myInvincibleLayer;
        public LayerMask myLaunchingLayer;
        public LayerMask myPlacementLayer;

        public LayerMask enemyLayer;
        public LayerMask enemyFlyingLayer;
        public LayerMask enemyInvincibleLayer;
        public LayerMask enemyLaunchingLayer;
        public LayerMask enemyPlacementLayer;

        public LayerMask groundLayer;

        public int direction;
    }

    // 攻撃中の先行入力用
    public enum ReservedAction { None, Attack, Smash, ChargedSmash, Special, Jump, Dodge, Guard, Scope }

    // 各種ゲージシフトのイベントハンドラー用
    public class GaugeShiftNotify
    {
        public bool isActive;
        public GaugeType type;
        public float value;
        public GaugeShiftType shiftType;
        public ShiftMode shiftMode;
        public bool isShiftMaxValue; // 最大値をシフト
        public bool canHappyDelete; // シフトにより可能かどうか

        public void Default()
        {
            isActive = false;
            type = GaugeType.None;
            value = 0f;
            shiftType = GaugeShiftType.Add;
            shiftMode = ShiftMode.Shift;
            isShiftMaxValue = false;
            canHappyDelete = false;
        }
    }

    public class StatusShiftNotify
    {
        public bool isActive;
        public StatusType type;
        public float value;
        public StatusShiftType shiftType;

        public void Default()
        {
            isActive = false;
            type = StatusType.None;
            value = 0f;
            shiftType = StatusShiftType.Add;
        }
    }

    public enum GaugeShiftType
    {
        Add,
        AddCurrentMultiple, // 現在値の％分だけ増減
        AddMaxMultiple, // 最大値の％分だけ増減
        SetCurrentMultiple, //　現在値より％固定
        SetMaxMultiple, //　最大値より％固定
    }

    public enum StatusShiftType
    {
        Add,
        SetMultiple,
    }

    public enum ShiftMode
    {
        Shift, // 単純シフト
        ShiftAndNotGain, // シフトするが現在値よりも増加はしない
        ShiftAndNotReduce, // シフトするが現在値よりも減少はしない
    }


    public enum ActionType
    {
        None, Move, Attack, Smash, Charging, ChargeMax, ChargedSmash, Special, Guard, Parry,
        Scope, ScopeCharging, Shoot, Dodge, Dash, Jump, Refresh, IsGrounded, IsAirborne,
    }

    public enum StatusType
    {
        None, STR, AGI, DEX, INT, VIT, LUK
    }

    public enum GaugeType
    {
        None, HP, Stamina, Special, Guard, Break, Anger
    }


    // ステータス後付け計算系イベントハンドラー用
    public class StatusModifierShiftNotify
    {
        public float value;
        public bool isMultiple;
    }


    
    /// <summary>
    /// Powerd by Dyson.   
    /// [ bool dysonSwitch, Vector3 dysonPivot, float dysonPower, int dysonFrames ]
    /// </summary>
    public struct DysonSettings
    {
        public bool dysonSwitch;
        public Transform dysonPivot;
        public Vector2 dysonPivotOffset;
        public float dysonPower_X;
        public float dysonPower_Y;
        public int dysonFrames;
    }


    [System.Serializable]
    public struct ShadingPrefabData
    {
        public GameObject prefab;
        public Vector2 position;
    }

    public enum HitboxType { Circle, Box, None }
    public enum ShadePoint { Pivot, Random }


    [System.Serializable]
    public struct HitboxArr
    {
        public HitboxType hitboxType;
        public Vector2 offset;
        public Vector2 hitboxSize;
        public int angle;

        private void ResetAngle() => angle = 0;
    }

    [System.Serializable]
    public struct PrefabShadeSetting
    {
        public GameObject shadePrefab;
        public int shadingFrame;
        public ShadePoint shadePointType;
        public Vector2 point;
        public float randomPointSize;
        public int setSum;
    }

    public enum KnockbackType
    {
        Outward,    // 自分から外側へ（自然な反発）
        Facing,     // 自分の向いている方向へ（コンボ・追い打ち用）
        Inward      // 自分の方へ引き寄せる（集敵用）
    }

    public enum KnockbackTime
    {
        Minimal,   // 弱攻撃用（一瞬だけ）
        Short,     // 中攻撃用（コンボのつなぎ）
        Medium,    // 強攻撃用（しっかりのけぞる）
        Long,      // 必殺技用（大きな隙ができる）
        Extreme    // 最大溜め攻撃・大技用（しばらく動けない）
    }


    public enum SpecialAttackType
    {
        Nt, Hi, Lw, Fr, Bk
    }


    public struct ShooterInfo
    {
        public Transform shooterTransform; // シューター本体のTransform（コライダー除外や追従用）
        //public int shooterDirection; // シューターの向き
        public TeamType myTeam; // 所属チーム
        public TeamType[] targetTeams; // 攻撃対象（味方/敵/第三勢力など）
        public int shootingDex; // 射撃時のシューターのDEX
        public int shootingLuk; // 射撃時のシューターのLUK
    }

    public struct ShootingGunInfo
    {
        public ShootingInfo shootingInfo;
        public BulletDataSO bulletData;
        public Vector2 spawnPosition; // 銃口から計算された実発生座標
        public int launchAngle; // 照準軸
    }

    // 弾道の種類
    public enum BulletTrajectoryType
    {
        Straight, // 直進（ノーマル）
        Gravity, // 重力落下（手榴弾・放物線
        Homing, // 誘導（ターゲット追従）
        SineWave, // サイン波（くねくね蛇行）
        LaserInstant // 即時ヒット（着弾まで一瞬のビーム）
    }

    // ノックバックの方向タイプ
    public enum BulletKnockbackType
    {
        Directional, // 弾の進行方向へ吹き飛ばす（通常）
        Outward, // 弾の着弾点から放射状に弾き飛ばす
        Inward // 逆に弾の着弾点へギュッと引き寄せる（ブラックホール弾！）
    }



    [System.Serializable]
    public struct AttackSet
    {
        public AttackSet_Ground Ground;
        public AttackSet_Air Air;
        public AttackSet_ChargedGround ChargedGround;
        public AttackSet_ChargedAir ChargedAir;
        public AttackSet_SpecialGround SpecialGround;
        public AttackSet_SpecialAir SpecialAir;
        public AttackSet_Parry parry;
    }

    [System.Serializable]
    public struct AttackSet_Ground
    {
        public AttackDataSO initialAttack_Ground;
        public AttackDataSO attackHi_Ground;
        public AttackDataSO attackLw_Ground;
        public AttackDataSO initialSmash_Ground;
        public AttackDataSO smashHi_Ground;
        public AttackDataSO smashLw_Ground;
        public AttackDataSO dashAttack_Ground;
        public AttackDataSO dashSmash_Ground;

        public List<AttackDataSO> GetAttacksList()
        {
            var list = new List<AttackDataSO>();

            if (initialAttack_Ground != null) list.Add(initialAttack_Ground);
            if (attackHi_Ground != null) list.Add(attackHi_Ground);
            if (attackLw_Ground != null) list.Add(attackLw_Ground);
            if (initialSmash_Ground != null) list.Add(initialSmash_Ground);
            if (smashHi_Ground != null) list.Add(smashHi_Ground);
            if (smashLw_Ground != null) list.Add(smashLw_Ground);
            if (dashAttack_Ground != null) list.Add(dashAttack_Ground);
            if (dashSmash_Ground != null) list.Add(dashSmash_Ground);

            return list;
        }
    }

    [System.Serializable]
    public struct AttackSet_Air
    {
        public AttackDataSO initialAttack_Air;
        public AttackDataSO attackHi_Air;
        public AttackDataSO attackLw_Air;
        public AttackDataSO initialSmash_Air;
        public AttackDataSO smashHi_Air;
        public AttackDataSO smashLw_Air;
        public AttackDataSO dashAttack_Air;
        public AttackDataSO dashSmash_Air;

        public List<AttackDataSO> GetAttacksList()
        {
            var list = new List<AttackDataSO>();

            if (initialAttack_Air != null) list.Add(initialAttack_Air);
            if (attackHi_Air != null) list.Add(attackHi_Air);
            if (attackLw_Air != null) list.Add(attackLw_Air);
            if (initialSmash_Air != null) list.Add(initialSmash_Air);
            if (smashHi_Air != null) list.Add(smashHi_Air);
            if (smashLw_Air != null) list.Add(smashLw_Air);
            if (dashAttack_Air != null) list.Add(dashAttack_Air);
            if (dashSmash_Air != null) list.Add(dashSmash_Air);

            return list;
        }
    }

    [System.Serializable]
    public struct AttackSet_ChargedGround
    {
        public AttackDataSO chargedSmashHi_Ground;
        public AttackDataSO chargedSmashLw_Ground;
        public AttackDataSO chargedSmashFr_Ground;
        public AttackDataSO chargedSmashBk_Ground;
        public AttackDataSO chargedSmashNt_Ground;

        public List<AttackDataSO> GetAttacksList()
        {
            var list = new List<AttackDataSO>();

            if (chargedSmashHi_Ground != null) list.Add(chargedSmashHi_Ground);
            if (chargedSmashLw_Ground != null) list.Add(chargedSmashLw_Ground);
            if (chargedSmashFr_Ground != null) list.Add(chargedSmashFr_Ground);
            if (chargedSmashBk_Ground != null) list.Add(chargedSmashBk_Ground);
            if (chargedSmashNt_Ground != null) list.Add(chargedSmashNt_Ground);

            return list;
        }
    }

    [System.Serializable]
    public struct AttackSet_ChargedAir
    {
        public AttackDataSO chargedSmashHi_Air;
        public AttackDataSO chargedSmashLw_Air;
        public AttackDataSO chargedSmashFr_Air;
        public AttackDataSO chargedSmashBk_Air;
        public AttackDataSO chargedSmashNt_Air;

        public List<AttackDataSO> GetAttacksList()
        {
            var list = new List<AttackDataSO>();

            if (chargedSmashHi_Air != null) list.Add(chargedSmashHi_Air);
            if (chargedSmashLw_Air != null) list.Add(chargedSmashLw_Air);
            if (chargedSmashFr_Air != null) list.Add(chargedSmashFr_Air);
            if (chargedSmashBk_Air != null) list.Add(chargedSmashBk_Air);
            if (chargedSmashNt_Air != null) list.Add(chargedSmashNt_Air);

            return list;
        }
    }

    [System.Serializable]
    public struct AttackSet_SpecialGround
    {
        public AttackDataSO specialHi_Ground;
        public AttackDataSO specialLw_Ground;
        public AttackDataSO specialFr_Ground;
        public AttackDataSO specialBk_Ground;
        public AttackDataSO specialNt_Ground;

        public List<AttackDataSO> GetAttacksList()
        {
            var list = new List<AttackDataSO>();

            if (specialHi_Ground != null) list.Add(specialHi_Ground);
            if (specialLw_Ground != null) list.Add(specialLw_Ground);
            if (specialFr_Ground != null) list.Add(specialFr_Ground);
            if (specialBk_Ground != null) list.Add(specialBk_Ground);
            if (specialNt_Ground != null) list.Add(specialNt_Ground);

            return list;
        }
    }

    [System.Serializable]
    public struct AttackSet_SpecialAir
    {
        public AttackDataSO specialHi_Air;
        public AttackDataSO specialLw_Air;
        public AttackDataSO specialFr_Air;
        public AttackDataSO specialBk_Air;
        public AttackDataSO specialNt_Air;

        public List<AttackDataSO> GetAttacksList()
        {
            var list = new List<AttackDataSO>();

            if (specialHi_Air != null) list.Add(specialHi_Air);
            if (specialLw_Air != null) list.Add(specialLw_Air);
            if (specialFr_Air != null) list.Add(specialFr_Air);
            if (specialBk_Air != null) list.Add(specialBk_Air);
            if (specialNt_Air != null) list.Add(specialNt_Air);

            return list;
        }
    }

    [System.Serializable]
    public struct AttackSet_Parry
    {
        public AttackDataSO parry;
        public AttackDataSO heavyParry;

        public List<AttackDataSO> GetAttacksList()
        {
            var list = new List<AttackDataSO>();

            if (parry != null) list.Add(parry);
            if (heavyParry != null) list.Add(heavyParry);

            return list;
        }
    }



        public struct AerialComboState
    {
        public bool canAerial;
        public bool canAerialHi;
        public bool canAerialLw;
        public bool hasAerialResetByHi;
    }


    public struct HitReactionRequest
    {
        //public bool isGuarded; // ガードした！
        //public bool isJustGuarded; // ジャスガ成功！
        //public bool isParried; // パリィ成功！
        //public int InflictedStunFrames; // スタンお見舞いフレーム数

        public Vector2 forceVector;
        public int knockbackFrames;
        public int hitStopFrames;
        public float shakeIntensity;
        public int shakeFrames;
        public int flashFrames;
        public bool disableAerialFreeze; // true でエアリアル滞空なしに吹っ飛ばす 
        public bool enableAerialSnap;
        [Tooltip("0なら無効。正の値ならヒット時にアタックポイントへキュッと引き寄せる力")]
        public float inwardPullForce;
        [Tooltip("0なら無効。ヒット時にアタックポイントへ高度をキュッと引き寄せる力")]
        public float aerialYSnapAmount;
        [Tooltip("上記２つのアタックポイント（吸着位置）からのオフセット座標")]
        public Vector2 snapPivotPosition;
        [Header("=== 地面バウンド設定 ===")]
        [Tooltip("True なら叩きつけ時に地面激突でポーンと跳ねる")]
        public bool enableGroundBounce;
        [Tooltip("跳ね返りの高さ（Y速度）")]
        public float bounceUpwardForce;

        public void Default()
        {
            forceVector = Vector2.zero;
            knockbackFrames = 0;
            hitStopFrames = 0;
            shakeIntensity = 0;
            shakeFrames = 0;
            flashFrames = 0;
            disableAerialFreeze = false;
            enableAerialSnap = false;
            inwardPullForce = 0;
            aerialYSnapAmount = 0;
            snapPivotPosition = Vector2.zero;
            enableGroundBounce = false;
            bounceUpwardForce = 0;
        }
    }


    [System.Serializable]
    public struct ResourceGainPref
    {
        // 成功／ヒット時に自分が得るリソース回復倍率
        [Range(0, 100), SuffixLabel("%")] public float staminaGainMult; 
        [Range(0, 100), SuffixLabel("%")] public float breakGaugeGainMult; 
        [Range(0, 100), SuffixLabel("%")] public float guardGaugeGainMult; 
        [Range(0, 100), SuffixLabel("%")] public float specialGaugeGainMult; 
    }

    [System.Serializable]
    public struct ResourceReducePref
    {
        // 成功／ヒット時に相手から削るリソース減衰倍率
        [Range(0, 100), SuffixLabel("%")] public float staminaReduceMult;
        [Range(0, 100), SuffixLabel("%")] public float breakGaugeReduceMult;
        [Range(0, 100), SuffixLabel("%")] public float guardGaugeReduceMult;
        [Range(0, 100), SuffixLabel("%")] public float specialGaugeReduceMult;
    }

    [System.Serializable]
    public struct StatusAilmentGainPref
    {
        [Range(0, 100), SuffixLabel("%")] public float poisonBuildUpMult; // 毒
        [Range(0, 100), SuffixLabel("%")] public float paralysisBuildUpMult; // 麻痺
        [Range(0, 100), SuffixLabel("%")] public float dizzyBuildUpMult; // ピヨリ
        [Range(0, 100), SuffixLabel("%")] public float burnBuildUpMult; // 火傷
        [Range(0, 100), SuffixLabel("%")] public float sleepBuildUpMult; // 眠り
    }

    [System.Serializable]
    public struct TakenDamageReducePref
    {
        // 被害に倍率をかけます
        [Range(0, 100), SuffixLabel("%")] public float takeDamageMult;
        [Range(0, 100), SuffixLabel("%")] public float staminaReduceMult;
        [Range(0, 100), SuffixLabel("%")] public float breakGaugeReduceMult;
        [Range(0, 100), SuffixLabel("%")] public float guardGaugeReduceMult;
        [Range(0, 100), SuffixLabel("%")] public float specialGaugeReduceMult;
        [Range(0, 100), SuffixLabel("%")] public float statusAilmentBuildUpMult;
    }

    




    public enum VelocityMode
    {
        Add, Set, SetHorizontalOnly, SetVerticalOnly
    }

    public struct VelocityRequest
    {
        public Vector2 velocity;
        public VelocityMode mode;
    }

    /// <summary>
    /// エネミーが自分の技のリーチを知るために利用
    /// </summary>
    public struct EffectiveReach
    {
        public float Xmax;
        public float Xmin;
        public float Ymax;
        public float Ymin;
    }

    /// <summary>
    /// エネミーがプレイヤーを発見する能力。[視力] ・ [感覚] ・ [視力＋感覚] ・ [どこにいても発見]
    /// </summary>
    public enum SenseType { Sight, Presence, Absolute }

    /// <summary>
    /// エネミーの怒りゲージがたまる条件（複数選択可）
    /// </summary>
    public enum AngryTrigger { damaged, nearPlayer, foundPlayer, missAttack, avoidAttack, guardAttack }

    /// <summary>
    /// 平時の行動。Linear（直線巡回）Random（ランダム点移動）Patrol（Waypoint巡回）Sentry（見張り）Idle（休憩）
    /// Sleeping（寝て索敵範囲縮小）ReturnHome（初期位置に戻る）
    /// JumpToNextGround（進行方向にある床に飛ぶ）Reverse（方向転換）
    /// </summary>
    public enum AmbientMoveType {
        Linear, Random, Patrol, Sentry, Idle, Sleep, ReturnHome, JumpToNextGround, Reverse }

    public enum TransitionTrigger { 
        Time, Health, Stamina, DistanceToTarget, DistanceToHome, AngryLevel, WaitCount, Random,
        FindCliff, StopCliff,
    }

    [System.Serializable]
    public struct TransitionTriggerSet
    {
        public TransitionTrigger trigger;
        public float threshold; // しきい値
    }

    [System.Serializable]
    public struct AmbientMoveRoutine
    {
        public AmbientMoveType moveType;
        public TransitionTriggerSet[] triggers;
    }


    /// <summary>
    /// 🌟 聖典：ターゲット（とうふ君）を発見したエネミーが起こす、生命の意思決定アクションの理
    /// </summary>
    public enum FoundedActionType
    {
        // --------------------------------------------------
        // 🛡️ 創造主が切り拓きし、絶対の王道アクション
        // --------------------------------------------------

        /// <summary> その場で威嚇し、プレイヤーを睨みつけて硬直させる（威嚇） </summary>
        Intimidate,

        /// <summary> 通常移動速度で、じわじわとプレイヤーとの距離を詰める（追いかける） </summary>
        Chase,

        /// <summary> ダッシュ速度（maxDashSpeed）で、狂気的に一直線に追いかける（ダッシュで追いかける） </summary>
        DashChase,

        /// <summary> プレイヤーから一定の間合い（nearDistance）をキープし、近寄らせない（一定距離を置く） </summary>
        KeepDistance,

        /// <summary> プレイヤーと逆の方向ベクトルへ、全力の速度で逃げ惑う（全力で逃げる） </summary>
        Flee,

        /// <summary> 自分の座標よりY軸が高いコライダー（床）を探し、必死によじ登って逃げる（高い場所へ逃げる） </summary>
        EscapeToHighGround,

        // --------------------------------------------------
        // 🫖 アッサム・アーキテクチャが贈る、0.1流のスパイス・アクション
        // --------------------------------------------------

        /// <summary> プレイヤーの周囲を、内積を維持しながらカニ歩きでジリジリと周回する（円舞の様子見） </summary>
        CircleOrbit,

        /// <summary> その場で武器（神機）を構え、攻撃を受けると1.5倍で反撃する『見切り状態』に入る（誘い受け） </summary>
        MikiriStance,

        /// <summary> 発見と同時に OnStateChanged イベントをキックし、周囲の仲間を強制追跡に呼ぶ（警報の狼煙） </summary>
        AlertOthers,

        /// <summary> プレイヤーから逃げ回りながら、足元にトラッププレハブをポイポイ射出する（嫌がらせトラップ） </summary>
        TrapPlacement,

        /// <summary> 押し合い（Sumo）物理を限界突破させ、ロケット頭突きでプレイヤーを崖まで押し出す（ロケット激突） </summary>
        RocketRam,

        /// <summary> バタッと倒れて Dizzy（ぴより）状態に擬態し、プレイヤーが背を向けた瞬間に奇襲する（死んだふり） </summary>
        PlayDead,

        /// <summary> 戦う意思を1bitも無くし、プレイヤーの後ろを甘えるようにトトトッと完全同期して歩く（おねだり周回） </summary>
        AdoringFollow
    }


    public struct FoundedActionRoutine
    {
        public FoundedActionType ActionType; // 敵発見時のアクション
        public TransitionTriggerSet[] Triggers; // アクションを終わらせるためのトリガー配列
    }


    [SerializeField]
    public struct EnemyRank
    {
        // 祝福度。高いほどより正確にこちらの行動を予測してくる
        public BlessedRank blessedRank;

        [Header("性格")] // どれも 1f ～ -1f の範囲で、１が強く -１で弱くなる
        [Range(-1, 1)] public float persistentMult; // しつこい　ー　これいるかな？
        [Range(-1, 1)] public float energishMult; // 元気　ー　移動が速いなど
        [Range(-1, 1)] public float braveMult; // 勇敢　ー　高い場所からも余裕で飛び降りる。マイナスで臆病、一定距離を保とうとする、危なくなると逃げるなど　
        [Range(-1, 1)] public float logicistMult; // 論理的　ー　最も効率的な行動をとろうとする。マイナスで非効率な選択を取る
        [Range(-1, 1)] public float calmMult; // 冷静　ー　すぐ攻撃を仕掛けるか、こちらの出方を伺うかなど。マイナスで血気盛んになる
        [Range(-1, 1)] public float decisiveMult; // 意思決定　ー　この倍率でアクションを即決する。マイナスで非選択アクションを選ぶ 
        [Range(-1, 1)] public float opportunistMult; // 目ざとい（ハイエナ）ー こちらのぴよりやダウン、後隙（WindDown）の時だけ猛烈に詰めて高火力を刺す
        [Range(-1, 1)] public float independentMult; // 独立性 ー 周囲に仲間がいなくても平気でかかってくる。-1では1体になると急に臆病になって逃げ惑う
        public int decitionTime; // アクション決定から実行までのラグ
        public int thinkingCoolTime; // 意思決定を行う間隔
    }

    public enum BlessedRank
    {
        Unblessed, // 0: 祝福を受けぬ一般個体（ノーマルモンスター）
        Grace, // 1: ほのかな恩寵（かろうじて祝福を受けた個体）
        Sacred, // 2: 確かな神聖（明確な聖なる力を宿した強敵）
        Exalted, // 3: 崇高なる祝福（神聖を超えた気高き領域）
        Ultimate, // 4: 究極（祝福が極限まで高まった存在）
        Giver, // 5: 祝福を授けし者・至高（他者に祝福を与えるレベル）
        Beyond, // 6: 超越（世界の理を超えた存在）
        Genesis, // 7: 創世・神格（世界を創り出す神そのものの領域！！）
    }
}



