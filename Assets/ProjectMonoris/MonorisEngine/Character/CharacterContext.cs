using UnityEngine;using UnityEngine.Playables;using System;
using System.Collections.Generic;
using MonorisEngine.Directors;
using MonorisEngine.Controllers;
using MonorisEngine.Defines;
using MonorisEngine.States;
using MonorisEngine.Physics;
using MonorisEngine.Logic;
using MonorisEngine.Logic.EnemyAI;
using MonorisEngine.Logic.EnemyAI.Ambient;
using MonorisEngine.Logic.EnemyAI.Decision;
using MonorisEngine.Logic.EnemyAI.Decision.Idling;
using MonorisEngine.Logic.EnemyAI.Searching;
using MonorisEngine.Logic.EnemyAI.Decision.Evaluator;
using MonorisEngine.Logic.EnemyAI.Decision.Founded;
using MonorisEngine.TimelineExtensions;


namespace MonorisEngine.Core
{

    /// <summary>
    /// ( ^^) _旦~~
    /// </summary>
    public struct CharacterContext
    {
        public float deltaTime;

        // 個人情報
        public string myName;
        public bool isAI;
        public TeamType myTeam;
        public TeamType[] targetTeams;
        public CharacterLayerSettings LayerSetting;

        // クラス保持
        public Systems Systems;
        public EquipmentSystems EquipmentSys;
        public AISystems AISystems;
        public AmbientSystems AmbientSys;
        public FoundedSystems FoundedSys;
        public EvaluatorSystems EvaluatorSys;

        // ステート管理
        public StateType stateType;
        public StateType currentState;
        public CharacterState state;

        // 状態管理
        public CharacterStateOfLive stateOfLive;
        public CharacterPhysics physics;
        public CharacterFrameContext charaCtx;
        public ActionFrameContext actionCtx;
        public BattleFrameContext battleCtx;
        public EquipmentSystems equipCtx;

        // アクション運用
        public PlayableDirector PlayableDirector;
        public AttackDataSO currentAttackData;
        public AerialComboState aerial;  // 空中コンボシステム
        public CharacterReservation reservation; // リザーブ
        public AttackProgress attack; // アタックロジックの運用

        // AI運用
        public EnemyAIContext enemyAI;

        // キャラのアタッチ情報取得用
        public CharacterDataSO MyCharaData => Systems.myBeer?.GetMyCharaData;
        public CharacterStatsSO MyStats => Systems.myBeer?.GetMyStats;
        public AIBehaviorSO MyAIBehavior => Systems.myBeer?.GetMyAIBehavior;
        public BoxCollider2D MyCollider => Systems.myBeer?.GetMyCollider;
        public BoxCollider2D MyHitBox => Systems.myBeer?.GetMyHitBox;
        public Rigidbody2D MyRb => Systems.myBeer?.GetMyRigidBody;
        public SpriteRenderer MySprite => Systems.myBeer?.GetMySpriteRenderer;
        public Color MyOriginalColor => Systems.myBeer?.GetMyOriginalColor ?? Color.white;
        public Transform MyAttackPoint => Systems.myBeer?.GetMyAttackPoint;
        public Transform MyHandPivot => Systems.myBeer?.GetMyHandPivot;
        public AttackSet MyAttackSet => Systems.myBeer?.GetMyAttackSet ?? new AttackSet();
        
        // キャラの装備情報取得用
        public RangedWeaponDataSO RWPData => equipCtx.rangedWPBeer.WPData;
        public BulletDataSO BulletData => equipCtx.rangedWPBeer.BulletData;

        // ぜひ簡易取得したい頻繁に利用するアイテムたち
        public IParameter Parameter => Systems.Parameter;
        

        public void ResetContext()
        {
            this = default;
        }
    }

    
    public struct Systems
    {
        public ICharacterMonoBeer myBeer { get; set; } // 自分の親
        public IController Controller { get; set; }
        public IStatusAuthority StatusAuthority { get; set; }
        public IParameter Parameter { get; set; }
        public IStatusShifter StatusShifter { get; set; }
        public IBroadcaster Broadcaster { get; set; }
        public ShootingInfo ShootingInfo { get; set; }
        public ITimelineAnalyzer TimelineAnalizer { get; set; }
        public IState State { get; set; }
        public IHealth Health { get; set; }
        public IAilment Ailment { get; set; }
        public IHitReaction HitReaction { get; set; }
        public IBufferInput BufferInput { get; set; }
        public IAttackHandler AttackHandler { get; set; }
        public ISpecialEnter SpecialEnter { get; set; }
        public IJump Jump { get; set; }
        public IDodge Dodge { get; set; }
        public IDash Dash { get; set; }
        public IMoving Moving { get; set; }
        public IGravity Gravity { get; set; }
        public IDrawGizmo GizmoDrawer { get; set; }
        public IAttackLogic Attack { get; set; }
        public IGuardLogic Guard { get; set; }
        public IRefresh Refresh { get; set; }
        public IScopeLogic Scope { get; set; }
        public IShootingLogic Shooting { get; set; }
        public IDamageResolver Damage { get; set; }
        public IOracleCaster Caster { get; set; }
        public IGroundAABB GroundAABB { get; set; }
        public AISystems AI;
        public EquipmentSystems EquipmentSys;
    }

    public struct EquipmentSystems
    {
        public IRangedWeaponMonoBeer rangedWPBeer;
        public IRangedWeaponController rangedWPCon;
        public IBulletController bulletCon;
    }

    public struct AISystems
    {
        public IEnemyAI EnemyAI { get; set; }
        public IAI_ActionTransition ActionTransition { get; set; }
        public IAI_GroundChecker GroundCheck { get; set; }
        public IAI_BrakingOnCliff BrakeOnCliff { get; set; }
        public IAI_Ambient Ambient { get; set; }
        public IAI_Combat CombatDecision { get; set; }
        public IAI_Founded FoundedDecision { get; set; }
        public AmbientSystems AmbientSys;
        public FoundedSystems FoundedSys;
        public EvaluatorSystems EvaluatorSys;
    }

    public struct AmbientSystems
    {
        public IAmbient_Idle Idle { get; set; }
        public IAmbient_Linear Linear { get; set; }
        public IAmbient_Patrol Patrol { get; set; }
        public IAmbient_Random Random { get; set; }
        public IAmbient_ReturnHome Return { get; set; }
        public IAmbient_Sentry Sentry { get; set; }
        public IAmbient_Sleep Sleep { get; set; }
    }

    public struct FoundedSystems
    {
        public IFounded_AdoringFollow AdoringFollow { get; set; }
        public IFounded_AlertOthers AlertOthers { get; set; }
        public IFounded_Chase Chase { get; set; }
        public IFounded_CircleOrbit CircleOrbit { get; set; }
        public IFounded_DashChase DashChase { get; set; }
        public IFounded_EscapeToHighGround EscapeToHighGround { get; set; }
        public IFounded_Flee Flee { get; set; }
        public IFounded_Intimidate Intimidate { get; set; }
        public IFounded_KeepDinstance KeepDistance { get; set; }
        public IFounded_MikiriStance MikiriStance { get; set; }
        public IFounded_PlayDead PlayDead { get; set; }
        public IFounded_RocketRam RocketRam { get; set; }
        public IFounded_TrapPlacement TrapPlacement { get; set; }
    }

    public struct EvaluatorSystems
    {
        public IDecision_BlessedRankEvaluator BlessedRank { get; set; }
        public IDecision_BraveEvaluator Brave { get; set; }
        public IDecision_CalmEvaluator Calm { get; set; }
        public IDecision_DecisiveEraluator Decisive { get; set; }
        public IDecision_EnergishEvaluator Energish { get; set; }
        public IDecision_IndependentEvaluator Independent { get; set; }
        public IDecision_LogicistEvaluator Logicist { get; set; }
        public IDecision_OpportunistEvaluator Opportunist { get; set; }
        public IDecision_PersistentEvaluator Persistent { get; set; }
    }



    public struct CharacterLayerSettings
    {
        public LayerMask myLayer;
        public LayerMask myInvincibleLayer;
        public LayerMask myPlacementLayer;
        public LayerMask enemyLayer;
        public LayerMask enemyPlacementLayer;
    }


    public enum StateType
    {
        None, Refreshing, RefreshWindDown,
        AssamState, ActionState,
        AttackStartup, Attacking, AttackComboReception, AttackFollowThrough, AttackWindDown,
        SmashStartup, SmashMisfire, SpecialStartup,

        RangedWPSetup, RangedWPScoping, RangedWPWindDown, RangedWPShooting,
        RangedWPRecoil,  RingCommand,

        JumpRising, JumpWindDown,
        Dodging, DodgeWindDown,
        Guarding, GuardWindDown,

        Rising, Floating, Falling, Grounded, Airborne, AirborneTurning, NearGround, Landing, StandingUp,
        Idle, Frictioning, Moving, Dashing, Turning, DashTurning, SlopeSlipping,

        Damaging, BlownAway, KnockDown, GetUp, HitStopping, Knockbacking, KnockUpping, KnockFalling, LeanBacking,
        AngerMax, BrakeTransition, Stunning, AilmentWindDown, Dizzying, Sleeping,

        // エネミーステート
        Searching, PhaseTransition, FoundTarget,
    }

  

    public struct DamagedNotification
    {
        public float damage; // HPダメージ
        public float breakGaugeDamageMult; // ブレイクゲージダメージ倍率
        public float staminaDamageMult; // スタミナダメージ倍率
        public float specialGaugeDamageMult; // スペシャルゲージ減少倍率
        public float guardGaugeDamage; // ガードゲージダメージ
        public float poisonBuildUpMult; // 毒ゲージ蓄積値
        public float paralysisBuildUpMult; // 麻痺ゲージ蓄積値
        public float dizzyBuildUpMult; // ぴよりゲージ蓄積値
        public float burnBuildUpMult; // 火傷ゲージ蓄積値
        public float sleepBuildUpMult; // 睡眠ゲージ蓄積値
        public bool isCritical; // クリティカルヒット

        public HitReactionRequest hitReaction; // ヒットリアクション

        public void Default()
        {
            damage = 0; breakGaugeDamageMult = 0; staminaDamageMult = 0; specialGaugeDamageMult = 0;
            guardGaugeDamage = 0; poisonBuildUpMult = 0; paralysisBuildUpMult = 0; dizzyBuildUpMult = 0;
            burnBuildUpMult = 0; isCritical = false;
        }
    }

    public enum LandingIntensity
    {
        SmartLanding, StableLanding, PainfulLanding, MiraculousLanding, HollyShitLanding
    }

    public enum StandUpSpeed
    {
        SmartStandUp, StableStandUp, PainfulStandUp, MiraculousStandUp, HollyShitStandUp,
    }

    public enum Vitality
    {
        Healthy, Wounded, Broken, NearDeath
    }


    public struct CharacterStateOfLive
    {
        public float currentHealth; // 現在のHP
        public float currentStamina; // 現在のスタミナ
        public float currentBreakGauge; // 現在のブレイクゲージ
        public float currentGuardGauge; // 現在のガードゲージ
        public float currentAngerGauge; // 怒りゲージ

        public float currentSpecialGauge; // 現在の必殺ゲージ量
        public float maxSpecialGauge; // 最大必殺ゲージ量
        public bool isSpecialReady; // ゲージ満タン（発動可能）フラグ！

        public float currentDizzyBuildUpGauge; // ぴより蓄積値
        public float currentPoisonBuildUpGauge; // 毒蓄積値
        public float currentParalyzeBuildUpGauge; // 麻痺蓄積値
        public float currentBurnBuildUpGauge; // 火傷蓄積値
        public float currentSleepBuildUpGauge; // 睡眠蓄積値
        public bool isPoison; // 毒フラグ

        public LandingIntensity landing; // 着地のはげしさ
        public StandUpSpeed standUp; // 立上りのむつかしさ
        public Vitality vitality; // 健康状態
        public bool isAngerMax; // 怒り状態

        public bool isSuperArmorFrame; // スパアマ中
        public bool isHyperArmorFrame; // ハイアマ中
        public bool hasArmorBreak; // アーマーブレイクされた
    }

    public struct AttackProgress
    {
        public int totalAttackFrames; // 攻撃の合計時間
        public int currentFrame;       // 現在のフレーム
        public int currentTotalFrames; // 総経過フレーム
        public int currentHitDuration; // 当たり判定発生フレーム
        public int comboReceptionEndFrame; // コンボ受付終了フレーム
        public int currentStepFrame; // 現在のステップ（AttackSettingの攻撃設定）のフレーム
        public int totalStepFrames; // ステップの合計フレーム
        public int repeatIndex;     // 攻撃リピートのカウント
        public int hitIndex;           // AttackSettingsの現在のステップを示すポインタ
        public float secPerFrame;

        public AttackSettingSO[] settings;  // メインアクター
    }


    public struct CharacterPhysics
    {
        public Vector2 currentVelocity;
        public Vector2 movingThisFrame;
        public Vector3 localScale;
        public Vector3 position;
        public Bounds myAABB;
        public float footWidth; // 足元の横幅
        public ContactFilter2D filter;
        public float mass;
        public Queue<VelocityRequest> velocityRequestQueue;
        public Queue<float> gravityRequestQueue;
        public float currentGravity;

        /// <summary>
        /// Landingステートで利用。着地寸前の速度を保持する。
        /// </summary>
        public float landingVelocityY;

        /// <summary>
        /// 接地の場合の地面の法線。坂道でのムービングに利用。
        /// </summary>
        public Vector2 currentGroundNormal;
        public Vector2 currentWorkingNormal;
        public Transform currentGroundTransform; // 接地中の地面
        public Collider2D currentGroundCollider; // 接地中の地面のコライダー
        public ContactFilter2D groundCastFilter;

        public Vector2 previousPosition; // ループ開始時のポジション
        public Vector2 deltaNormal; // 今フレームで進もうとしている距離の単位ベクトル
    }

    public struct CharacterFrameContext
    {
        public Vector2 moveInput;
        public bool isTiltMoveStick;
        public Vector2 scopeInput;
        public bool isTiltScopeStick;
        public bool isDodgeDown;
        public bool isDodgePress;
        public bool isDodgeRelease;
        public bool isJumpDown;
        public bool isJumpPress;
        public bool isJumpRelease;
        public bool isGuardDown;
        public bool isGuardPress;
        public bool isGuardRelease;
        public bool isFlareDown;
        public bool isFlarePress;
        public bool isFlareRelease;
        public bool isGearDown;
        public bool isGearPress;
        public bool isGearRelease;
        public bool isAttackDown;
        public bool isAttackPress;
        public bool isAttackRelease;
        public bool isSmashDown;
        public bool isSmashPress;
        public bool isSmashRelease;
        public bool isSpecialDown;
        public bool isSpecialPress;
        public bool isSpecialRelease;

        public bool isLv1Executed; // base.Execute() によるLv1ステートへの遷移を防ぐ
        public bool isLv2Executed; // base.Execute() によるLv2ステートへの遷移を防ぐ
        public bool isStateTransitionAnyAlse; // リザーブ実行の際に同じアクションのEnterに入れるようにする
        public bool hasStateTransitioned; // ステート移行フラグ

        public int characterDirection; // キャラの向き
        public bool isCharDirEqualInputDir; // スティック入力がキャラの向きと同じかどうか
        public bool isCharDirIgnoreInputDir; // スティック入力とキャラの向きが違うかどうか

        public bool justGroundingFrame; // 空中から地面に落ちた、まさにそのフレーム

        public bool isGearHold; // ギアボタンホールドがしきい値を超えた（Dropで false に戻す）
        public bool isGearTap; // ギアボタンタップ（Drop で false に戻す）
    }


    public struct ActionFrameContext
    {
        // Grounded　▶　Airborne　遷移用
        public bool isDodgeRising; // ドッジ上昇
        public bool isRisingAttack; // 上昇攻撃を放った

        public int coyoteFrameCounter; // コヨーテ！！
        public bool isJumpMomentum; // ジャンプ初動
        public int dashEndCounter; // このフレーム方向入力なしでダッシュ終了！

        public bool canAct; // アクション可否
        public bool canMove; // 移動可否
        public bool canBufferInput; // BaseStateでのリザーブ許可
        public ReservedAction currentAction; // 現在のアクションを取得

        public bool canDodgedInAir; // 空中ドッジ可否
        public bool canJumpInAir; // 空中ジャンプ可否
        public bool isDodgeOffering; // ドッジ中
        public bool isScopingDodgeOffering; // スコープドッジ中
        public bool isJumpOffering; // ジャンプ中

        public float verticalMovePercentage; // Y軸移動にバイアス
        public float horizontalMovePercentage; // X軸移動にバイアス
        public int currentJumpCount; // ジャンプ（空中ジャンプ含む）回数

    }


    public struct BattleFrameContext
    {
        public DamagedNotification damagedNotification; // ダメージデータ
        public Dictionary<AttackDataSO, int> skillCoolMap { get; set; }

        public bool isDamagedByEnemy; // 自分の敵から攻撃を食らった
        public bool isMissedAttack; // 攻撃が当たらなかった
        public bool isAvoidedMyAttack; // 攻撃を避けられた
        public bool isGuardedMyAttack; // 攻撃を防御された

        public bool canInterruptSpecial;
        public bool isDuringHitActive; // 攻撃のヒット判定中
        public bool isApplyDysonForce; // Dyson！！
        public bool isContinuousDyson; // 攻擊をジャンプやドッジでキャンセルしたときにもDysonが最後までちゃんと働くように
        public bool isStopAttackRequest;
        public bool isAttackerHitStop; // アタッカーのヒットストップフラグ
        public int attackerHitStopCounter; // アタッカー用ヒットストップカウンター
        public bool isHitFlashing; // ヒットフラッシュ中
        public bool isHitShaking; // ヒットシェイク中
        public bool isAttackerHitStopEndFrame; // ヒットストップ終了フレーム（ストップ明けのリザーブアクション実行用）
        public bool isBeforeCharging; // スマッシュの溜めに移行中
        public bool isCharging; // スマッシュ溜め中
        public bool isCharged; // 溜め完了（チャージスマッシュ発動可）
        public bool canPassThroughEnemies; // 攻撃時の敵すり抜けフレームでTrueにする

        public bool isInvincible; // 無敵中！
        public bool isBroken; // ブレイク中
        public bool isGotJustGuard; // ジャスガを喰らった
        public bool isSuccessJustGuard; // ジャスガ成功した
        public int justGuardedStunFrames; // ジャスガを喰らってスタンするフレーム数
        public bool isParrying; // パリィ判定フレーム中
        public bool isGotParry; // パリィを喰らった
        public bool isSuccessParry; // パリーが成功した
        public int parryLeanBackFrames; // パリーを喰らってのけぞるフレーム数

        public int hitStopCounter; // ヒットストップ＆ヒットシェイク共通のカウンター
        public int knockbackCounter; // ヒットストップ明けの、ノックバックカウンター
        public int leanBackCounter; // リーンバック（のけぞり）カウンター
        public Vector2 knockbackForce; // 被弾時のノックバック

        public bool applyGroundBounce; // 地面激突でバウンド
        public float bounceUpwardForce; // バウンドの強さ

        // DPS
        public float logicalDPS;
        public float physicalDPS;

        /// <summary>
        /// スマッシュ前の見切りタイム。さあさあみごと見切られよ!!
        /// </summary>
        public bool isTryMikiri;

        /// <summary>
        /// 見切りお見事。業前!!!（被クリティカルヒット）防御無視　ダメージにボーナス×1.5　相手にはハイパーアーマー付与
        /// </summary>
        public bool Wazamae;


    }



    public struct EnemyAIContext
    {
        public AmbientMoveType currentAmbientType; // 現在の平時の行動タイプ

        public int currentEnemyPhase; // エネミーフェーズナンバー

        public Vector2 currentViewAngle; // 現在の視線の角度
        public bool isFoundTarget; // ターゲットを見つけたよフラグ
        public bool isKeepSearching; // 見失ったけどさがすのだ！
        public bool isLingering; // 未練がましい。見つからなかったくやしい
        public int keepSearchingTimeCount; // 見失ったけどさがすタイマー
        public int lingeringTimeCount; // くやしさタイマー

        public float aggressiveRange; // 最大攻擊射程
        public float sqrDistanceToTarget; // ターゲットまでの距離
        public Collider2D targetCol; // ターゲットのCollider2D
        public float sqrDistanceToHome; // 拠点までの距離

        // 重いSqrt演算を回避するため距離の２乗をストック
        public float sqrDetectionRange; // 現在の索敵範囲（寝たら極小にするとか）

        public bool isNearCliff; // 移動中にすぐそこが崖際だと気づいた
        public bool isBrakingOnNearCliff; // 崖際ブレーキ中
        public bool isOnCliff; // 崖際にたどり着いた
        public Vector2 groundPos; // 崖がないかどうか毎フレームLinecastを放って得る床のポジ
        public Vector2 cliffEdgePos; // 崖際のポジ

        public int actionCounter; // Ambientアクション（移動等）を何回実行したか
        public int frameCounter; // Ambientアクション（移動等）を何フレーム実行したか
    }


    public struct CharacterState
    {
        // ***ステートマシン化でたくさんのフラグが消える予定です。あとで精査しましょう。
        // ***途中経過。全然全くたくさんは消えないですね。判定回数は激しく減りましたやったね(*´﹃｀*)♪修正が激しく楽

        // 🍙🍙🍙 ステートを追加したら、BaseStateのPurifyメソッドに登録してくださぁさい(^o^)

        public bool isIdling; // Idle状態
        public bool isSlopeSlipping; // 急斜面降下
        public bool isGrounded; // 接地判定
        public bool isFalling; // 落下中
        public bool isNearGround; // 着地準備
        public bool isLanding; // 着地中
        public bool isStandUpping; // 着地後の立上り
        public bool isCoyoteEligible; // コヨーテチャンス有無
        public bool isDodging; // ドッジ無敵中
        public bool isDodgeWindDown; // ドッジ終了処理
        public bool isJumpFloating; // ジャンプ浮遊中
        public bool isJumpRising; // ジャンプボタン押しっぱ上昇中
        public bool isDashOffering; // ダッシュ中
        public bool isTurning; // ターン中
        public bool isSumoOffering; // Sumo（押し合い問答）中
        public bool isAttackStartup; // 攻撃初動
        public bool isAttacking; // 攻撃中
        public bool isAttackComboReception; // コンボ受付中
        public bool isAttackFollowThrough; // 攻撃フォロースルー
        public bool isAttackWindDown; // 攻撃終了処理
        public bool isSmashStartup; // スマッシュ初動（溜め処理）
        public bool isSmashMisfire; // チャージスマッシュ不発
        public bool isSpecialStartup; // 必殺初動
        public bool isSpecialAttacking; // 必殺攻撃中
        public bool isAttackMoving; // 攻撃中の移動（踏込動作等）
        public bool isSpecialReserveRequest;
        public bool isGuarding; // ガード中
        public bool isGuardWindDown; // ガード後隙
        public bool isHitStopping;
        public bool isKnockbacking; // ノックバック中
        public bool isLeanBacking; // のけぞり中

        public bool isRefreshing; // リフレッシュモード

        public bool isRangedWPSetup; // ガン準備中
        public bool isRangedWPScoping; // ガン狙い中
        public bool isRangedWPShooting; // ガン射撃中
        public bool isRangedWPRecoiling; // ガン装填中
        public bool isRangedWPAbsorbing; // ガン溜め中
        public bool isRangedWPWindDown; // ガン仕舞い中

        public bool isStunning; // スタン中
        public bool isDizzy; // ぴより中
        public bool isAngerMax; // 怒り中

        public bool isDamaging; // 被ダメ中
        public bool isBlownAway; // ふっ飛ばされている
        public bool isKnockUpping; // 上空にふっ飛ばされている
        public bool isKnockFalling; // その後落下が始まった
        public bool isKnockDown; // ふっ飛ばされてダウン
        public bool isGetUp; // ダウンからの起き上がり
        public bool isBrakeTransition; // ブレイク状態へ遷移


        // エネミーステート
        public bool isPhaseTransition; // フェーズチェンジ（HP減少などで）
        public bool foundTarget; // ターゲット発見

        // frameCtx　に移行予定 ▶　無事移行されました(∩´∀｀)∩

    }


    public struct CharacterReservation
    {
        public ReservedAction reservedAction;
        public float reservedHInput;
        public float reservedVInput;
    }


    
}