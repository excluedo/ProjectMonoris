using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Timeline;
using UnityEngine.Playables;
using MonorisEngine.MonoBeer;
using MonorisEngine.Defines;
using MonorisEngine.Logic;
using MonorisEngine.States;


namespace MonorisEngine.Core
{

    public interface ICharacterMonoBeer
    {
        public void Setup(int facingDir);
        public ref CharacterContext GetContext { get; }
        public IController GetController { get; }
        public CharacterDataSO GetMyCharaData { get; }
        public CharacterStatsSO GetMyStats { get; }
        public AIBehaviorSO GetMyAIBehavior { get; }
        public Transform GetMyTransform { get; }
        public BoxCollider2D GetMyCollider { get; }
        public BoxCollider2D GetMyHitBox { get; }
        public Rigidbody2D GetMyRigidBody { get; }
        public SpriteRenderer GetMySpriteRenderer { get; }
        public Color GetMyOriginalColor { get; }
        public Transform GetMyAttackPoint { get; }
        public Transform GetMyHandPivot { get; }
        public AttackSet GetMyAttackSet { get; }
        public Vector2 GetMyPosition { get; }
        public void PlayControllerTickMethod(float dt);
        public void ChangeMyLocalScale(Vector3 yourScale);
        public void ChangeDirection();
        public Vector3 GetMyLocalScale();
        public void ChangeMyPosition(Vector3 yourPosition);
        public void SetMyMass(float yourMass);
        public float GetMyMass();
        public void ChangeMyLayer(LayerMask layer);
        public void ChangeMyPosition(Vector2 velocity);
        public void ChangeMyWorldPosition(Vector2 position);
        public void ShadingPrefab(GameObject _prefab, Vector2 position, int facingDir);
        public void CreateExclamationMark(Vector2 position, int facingDir);
        public ref CharacterContext ServeCharacterContext();
        public void HappyDelete();
        public void SetControlMode(bool isPlayerControl);
        public void SetAIControlEnabled(bool isAiCurrentlyEnabled);
    }


    public interface IRangedWeaponMonoBeer
    {
        public BulletDataSO BulletData { get; }
        public Transform MuzzlePos { get; }
        public RangedWeaponDataSO WPData { get; }
        public void SetActive(bool isActive);
    }


    public interface IBulletMonoBeer
    {
        public IBulletController GetBulletController { get; }
        public ref BulletContext GetBulletContext { get; }
        public GameObject GetMyObject { get; }
        public void Setup();
        public void PlayControllerTickMethod(float dt);
        public void ChangeMySprite(Sprite sprite);
        public void ChangeMyRotation(float angleDeg);
        public void ChangeMyLocalScale(Vector2 newScale);
        public void ChangeMyPosition(Vector2 changePos);
        public void ChangeMyWorldPosition(Vector2 position);
        public void ShadingPrefab(GameObject _prefab, Vector2 position, int facingDir);
        public void SetActive();
        public void SetInactive();
        public void HappyDelete();
    }


    public interface IController
    {
        public ICharacterMonoBeer GetMonoBeer { get; }
        public bool isAIControl { get; set; }
        public void ResetAIControllerInput(ref CharacterContext ctx);
        public void EnterRequestState(ref CharacterContext ctx, AssamState state);
        public void ExecuteRequestState(ref CharacterContext ctx, AssamState state);
        public void Tick(ref CharacterContext ctx);
        public void PlaySpecialEnter(ref CharacterContext ctx);
        public void ExecuteSpecialRequest(CharacterContext ctx, SpecialAttackType type, AttackSet set);
        public void CreateExclamationMark(ref CharacterContext ctx, Vector2 position, int facingDir);
        public void ShadingPrefab(ref CharacterContext ctx, GameObject _prefab, Vector2 position, int facingDir);
        public void StopDyson(ref CharacterContext ctx);

    }


    public interface IStatusAuthority
    {
        
    }

    public interface IParameter
    {
        public void ResetAllStatusAndGauge(ref CharacterContext ctx);
        public void ResetStatus(StatusType type);
        public void ResetMaxGauge(GaugeType type);
        public int GetStatus(StatusType type);
        public float GetGauge(GaugeType type);
        public void SetStatus(StatusType type, int value);
        public void SetGauge(GaugeType type, float value);
        public float GetMaxGaugeValue(GaugeType type);
        public void SetMaxGaugeValue(GaugeType type, float value);
        public float GetAilmentResistMult(int ailmentId);
        public void SetAilmentResistMult(int ailmentId, float value);

    }

    public interface IStatusShifter
    {
        // public void StatusShift(ref CharacterContext ctx, StatusShiftNotify notify, int key);
        // public void GaugeShift(ref CharacterContext ctx, GaugeShiftNotify notify, int key);
        // public void AilmentResistMultShift(
        //     ref CharacterContext ctx, StatusShiftNotify notify, int ailmentId, int key);
        // public void DamageTakenShift(ref CharacterContext ctx, StatusModifierShiftNotify notify, int key);
        // public void DamageDealtShift(ref CharacterContext ctx, StatusModifierShiftNotify notify, int key);
        // public void GravityModifierShift(ref CharacterContext ctx, StatusModifierShiftNotify notify, int key);
        // public void MoveSpeedModifierShift(ref CharacterContext ctx, StatusModifierShiftNotify notify, int key);
        // public void StatusShiftFinalize(ref CharacterContext ctx, int key);
    }

    public interface IBroadcaster
    {
        event StateChangeHandler OnStateChanged;
        event ActionEnterHandler OnActionEnter;
        event ActionFinalizedHandler OnActionFinalized;
        event DamagedHandler OnDamaged;
        event AilmentInflictedHandler OnAilmentInflicted;
        event AilmentClearedHandler OnAilmentCleared;
        event GaugeShiftHandler OnGaugeShift;
        event StatusShiftHandler OnStatusShift;
        public event  AilmentResistMultHandler OnAilmentResistMultShift;
        event StatusShiftFinalizeHandler OnStatusShiftFinalized;
        event AilmentResistMultFinalizedHandler OnAilmentResistMultFinalized;
        event DamageTakenHandler  OnDamageTaken;
        event DamageDealtHandler OnDamageDealt;
        event GravityModifierHandler OnGravityModifier;
        event MoveSpeedModifierHandler OnMoveSpeedModifier;
        event DesableActionHandler OnDisableAction;
        event DelayApplyHandler OnDelayApply;


        event HappyDeleteHandler OnHappyDelete;

        public void BroadcastStateChange(ref CharacterContext ctx, StateType state);
        public void BroadcastActionEnter(ref CharacterContext ctx, ActionType action);
        public void BroadcastActionFinalize(ref CharacterContext ctx, ActionType action);
        public void BroadcastDamageNotification(ref CharacterContext ctx, ref DamagedNotification notify);
        public void BroadcastAilmentInflicted(ref CharacterContext ctx, int id);
        public void BroadcastAilmentCleared(ref CharacterContext ctx, int id);
        public void BroadcastGaugeShift(ref CharacterContext ctx, GaugeShiftNotify notify, int key);
        public void BroadcastStatusShift(ref CharacterContext ctx, StatusShiftNotify notify, int key);
        public void BroadcastAilmentResistMult(
            ref CharacterContext ctx, StatusShiftNotify notify, int ailmentId, int key);
        public void BroadcastStatusShiftFinalize(ref CharacterContext ctx, int key);
        public void BroadcastAilmentResistMultFinalized(ref CharacterContext ctx, int ailmentId, int key);
        public void BroadcastDamageTakenNotify(ref CharacterContext ctx, StatusModifierShiftNotify notify, int key);
        public void BroadcastDamageDealtNotify(ref CharacterContext ctx, StatusModifierShiftNotify notify, int key);
        public void BroadcastGravityModifierNotify(
            ref CharacterContext ctx, StatusModifierShiftNotify notify, int key);
        public void BroadcastMoveSpeedModifierNotify(
            ref CharacterContext ctx, StatusModifierShiftNotify notify, int key);
        public void BroadcastDisableAction(ActionType type, int key);
        public void BroadcastDelayApply(DelayAppliedActionType type, float perFrame, int key);
        
        public void BroadcastHappyDelete(ref CharacterContext ctx);
    }



    public interface IEquipmentModule
    {
        public void Setup(ref CharacterContext ctx);
    }


    public interface IRangedWeaponController
    {

    }


    public interface IBulletController
    {
        public void Tick(ref BulletContext bulletCtx);
        public void Initialization(ShooterInfo shooterInfo, ShootingGunInfo gunInfo, RangedWeaponDataSO bulletData);


    }


    public interface IBulletCalculator
    {
        public void InitializeBulletCalculator(BulletDataSO bulletData);
        public Vector2 CalculateStraightVelocity(ref BulletContext ctx);
        public Vector2 CalculateHomingVelocity(ref BulletContext ctx);
        public Vector2 CalculateGravityVelocity(ref BulletContext ctx);
        public Vector2 CalculateLaserInstantVelocity(ref BulletContext ctx);
        public Vector2 CalculateSineWaveVelocity(ref BulletContext ctx);
    }


    public interface ICameraSystem
    {
        public Camera GetCamera { get; }
        public void SetTarget(Transform target);
        public void CameraTick(float dt);
    }


    public interface IAilment
    {
        public bool IsTakeDamageFrame { get; }
        public void AilmentInitialization(ref CharacterContext ctx, int ailmentId);
        public void TickAilment(ref CharacterContext ctx);
    }

    public interface IAilmentEvaluator
    {
        public bool Evaluate(
                   ref CharacterContext ctx, AilmentConditionSet conditionSet, AilmentIdCounterSet idCounterSet);
    }

    public interface IAilmentExecutor
    {
        public int Execute(ref CharacterContext ctx, AilmentEffectSet setting, int id, int modifierKey);
    }


    public interface IState
    {
        public StateType GetCurrentStateType { get; }
        public AssamState GetCurrentState { get; }
        public AssamState GetBaseState { get; }
    }



    public interface IDash
    {
        public void DashPreSetting();
        public CharacterContext Tick(CharacterContext ctx);
        public CharacterContext SetDashFlag(CharacterContext ctx, bool b);
    }


    public interface IDodge
    {
        public bool canDashAttack { get; }
        public bool hasAppliedVerticalPower { get; set; }
        public bool TryDodge(ref CharacterContext ctx);
        public bool TryScopingDodge(ref CharacterContext ctx);
        public void DodgeInitialization(ref CharacterContext ctx);
        public void ScopingDodgeInitialization(ref CharacterContext ctx);
        public void TickDodge(ref CharacterContext ctx);
        public void TickScopingDodge(ref CharacterContext ctx);
        public void FinalizeDodge(ref CharacterContext ctx);
        public void FinalizeScopingDodge(ref CharacterContext ctx);
        public void CountDownDodgeCool();
        public bool IsDodgeCoolDownFinished();
        public void ResetDodgeCoolTimer(ref CharacterContext ctx);
        public void PurgeDodgeCoolDown();
    }


    public interface IJump
    {
        public bool TryJump(ref CharacterContext ctx);
        public void JumpInitialization(ref CharacterContext ctx);
        public bool TryDoubleJump(ref CharacterContext ctx);
        public void TickJump(ref CharacterContext ctx);
        public void ApplyRisingForce(ref CharacterContext ctx);
        public void ApplyJumpEndVerticalMulti(ref CharacterContext ctx);
        public bool HasJumpMomentumReserve(ref CharacterContext ctx);
        public void FinalizeJump(ref CharacterContext ctx);
    }


    public interface IAttackLogic
    {
        public void ChangeMyTargetLayer(bool isPlayer, string gameObjectName);
        public bool TryAttack(ref CharacterContext ctx);
        public void AttackInitialization(ref CharacterContext ctx);
        public float CalculateAttackMovingX(ref CharacterContext ctx);
        public void HandleDuringHitActive(ref CharacterContext ctx);
        public float? ToNextStepIfExist(ref CharacterContext ctx);
        public void HandleShadingPrefab(ref CharacterContext ctx);
        public void FinalizeAttack(ref CharacterContext ctx);
    }


    public interface IGuardLogic
    {
        public bool TryGuard(ref CharacterContext ctx);
        public void GuardInitialization(ref CharacterContext ctx);
        public void TickGuard(ref CharacterContext ctx);
        public DamagedNotification ApplyGuarded(ref CharacterContext attackerCtx, ref CharacterContext defenderCtx);
        public DamagedNotification ApplyParry(ref CharacterContext attackerCtx, ref CharacterContext defenderCtx);
        public void FinalizeGuard(ref CharacterContext ctx);
    }


    public interface IRefresh
    {
        public bool TryRefresh(ref CharacterContext ctx);
        public void RefreshInitialization(ref CharacterContext ctx);
        public void FinalizeRefresh(ref CharacterContext ctx);
        public void TickRefreshing(ref CharacterContext ctx);
    }


    public interface IScopeLogic
    {
        public int CurrentAimAngle { get; }
        public bool TryScope(ref CharacterContext ctx);
        public bool IsTiltScopeStick(ref CharacterContext ctx);
        public void ScopeInitialization(ref CharacterContext ctx);
        public void TickScope(ref CharacterContext ctx);
    }

    public interface IShootingLogic
    {
        public void ShootingInitialization(ref CharacterContext ctx);
        public void TickShooting(ref CharacterContext ctx);
    }


    public interface IDamageResolver
    {
        public DamagedNotification CreateDamageNotification(ref CharacterContext attackerCtx, ref CharacterContext victimCtx);
        public HitReactionRequest CreateHitReaction(ref CharacterContext attackerCtx, ref CharacterContext victimCtx, int hitStop);
        public void ContinuousDysonVaccum();
        public void ClearDysonTargetList();
    }


    public interface IDrawGizmo
    {
        //public AssamTea Tick(AssamTea ctx);
        //public AssamTea HitReactionPosture(AssamTea ctx, HitReactionRequest request);
        public void DrawAttackGizmos(ref CharacterContext ctx);
    }




    public interface IHealth
    {
        public void Tick(ref CharacterContext ctx);
        public void ResetBreakGauge(ref CharacterContext ctx);
    }



    public interface ISpecialEnter
    {
        public void Tick(ref CharacterContext ctx);
    }



    public interface IAttackHandler
    {
        public void GetAttackData(ref CharacterContext ctx);
        public void GetSmashData(ref CharacterContext ctx);
        public void GetChargedSmashData(ref CharacterContext ctx);
        public bool GetNextComboData(ref CharacterContext ctx);
        public void PlayAttackOffer(ref CharacterContext ctx);
        public void ExecuteSpecialAttack(ref CharacterContext ctx, SpecialAttackType type, AttackSet set);
        public void AerialLimitReset(ref CharacterContext ctx);
        void TryTurnToInputDirection(ref CharacterContext ctx);
    }


    public interface IHitReaction
    {
        public void Tick(ref CharacterContext ctx);
    }


    public interface IBufferInput
    {
        public void ClearReservation(ref CharacterContext ctx);
        public void CatchBufferInput(ref CharacterContext ctx);
    }


    public interface IGravity
    {
        public bool ApplyGravityRequest(ref CharacterContext ctx);
        public void ApplyCollectGravity(ref CharacterContext ctx);
        public void PushGravityRequest(ref CharacterContext ctx, float g);
    }



    public interface IMoving
    {
        public void CheckCharacterDir(ref CharacterContext ctx);
        public void FaceInputDir(ref CharacterContext ctx);
        public void ReverseDirection(ref CharacterContext ctx);
        public void ConbineVelocityQueue(ref CharacterContext ctx);
        public void CalculateBaseMove(ref CharacterContext ctx);
        public void ApplyDodgeMovement(ref CharacterContext ctx, float horPow, float verPow);
        public void ApplyScopingDodgeMovement(ref CharacterContext ctx, float horPow, float verPow);
        public bool IsTiltMoveStick(ref CharacterContext ctx);
        public bool IsTurning(ref CharacterContext ctx);
        public void PushVelocityRequest(ref CharacterContext ctx, Vector2 v2);
        public void PushVelocityRequest(ref CharacterContext ctx, float vX, float vY);
        public void PushVelocityRequest(ref CharacterContext ctx, float force, VelocityMode mode);
        public void PushVelocityRequest(ref CharacterContext ctx, float vX, float vY, VelocityMode mode);
        public void PushVelocityRequest(ref CharacterContext ctx, Vector2 v2, VelocityMode mode);
        public void PushVelocityRequest(ref CharacterContext ctx, VelocityRequest request);
        public void EnableDyson(ref CharacterContext ctx, DysonSettings dyson);
        public void DrawVelocityGizmos(ref CharacterContext ctx);
    }



    public interface IOracleCaster
    {
        public void CastAndResolvePath(ref CharacterContext ctx);
        public void DrawFuturePath(ref CharacterContext ctx);
    }


    public interface IGroundAABB
    {
        public bool FloorChecker(ref CharacterContext ctx);
        public Collider2D GetClosestFloorCollider { get; }
        public float GetClosestFloorDistanceY { get; }
        public Collider2D GetOverlapGround(ref CharacterContext ctx);
    }



    public interface IBattleUI
    {
        public void tick(float dt);
        public void UpdateDPSContext(ref CharacterContext ctx);
        public void OnHitEnemy(float specialGaugeGain, int hitSum, float damageDealt);
        public void AddLogicalDamage(float baseDamage);
        public void AddChargedStock();
        public bool TryConsumeStock();
    }


    public interface IInput
    {
        public void OnEnable();
        public void OnDisable();
    }


    public interface IEnemyAI
    {
        public void DecideNextAction(ref CharacterContext ctx);
        public void DrawViewGismo(ref CharacterContext ctx);
        public AIPhaseData PhaseData { get; }
        public EnemyAISetting Setting { get; }

    }


    public interface IAI_ActionTransition
    {
        public bool IsActionTransition(ref CharacterContext ctx, AmbientMoveRoutine routine);
    }

    public interface IAI_GroundChecker
    {
        public void CheckGroundForward(ref CharacterContext ctx);
    }

    public interface IAI_BrakingOnCliff
    {
        public void BrakeOnNearCliff(ref CharacterContext ctx);
    }

    public interface IAI_Ambient
    {
        public AmbientMoveRoutine Routine { get; }
        public void AmbientRoutine(ref CharacterContext ctx);
    }


    public interface IAmbient_Linear
    {
        public void LinearMoveRoutine(ref CharacterContext ctx);
    }

    public interface IAmbient_Random
    {

    }

    public interface IAmbient_Patrol
    {

    }

    public interface IAmbient_Sentry
    {

    }

    public interface IAmbient_Idle
    {

    }

    public interface IAmbient_Sleep
    {

    }

    public interface IAmbient_ReturnHome
    {

    }


    public interface IAI_Founded
    {

    }


    public interface IFounded_AdoringFollow
    {

    }

    public interface IFounded_AlertOthers
    {

    }

    public interface IFounded_Chase
    {

    }

    public interface IFounded_CircleOrbit
    {

    }

    public interface IFounded_DashChase
    {

    }

    public interface IFounded_EscapeToHighGround
    {

    }

    public interface IFounded_Flee
    {

    }

    public interface IFounded_Intimidate
    {

    }

    public interface IFounded_KeepDinstance
    {

    }

    public interface IFounded_MikiriStance
    {

    }

    public interface IFounded_PlayDead
    {

    }

    public interface IFounded_RocketRam
    {

    }

    public interface IFounded_TrapPlacement
    {

    }


    public interface IAI_Combat
    {
        public AttackDataSO DecideCombatAction(ref CharacterContext ctx);
    }


    public interface IDecision_BlessedRankEvaluator
    {

    }

    public interface IDecision_BraveEvaluator
    {

    }

    public interface IDecision_CalmEvaluator
    {

    }

    public interface IDecision_DecisiveEraluator
    {

    }

    public interface IDecision_EnergishEvaluator
    {

    }

    public interface IDecision_IndependentEvaluator
    {

    }

    public interface IDecision_LogicistEvaluator
    {
        public AttackDataSO ApplyLogicistThinking(ref CharacterContext ctx);
    }

    public interface IDecision_OpportunistEvaluator
    {

    }

    public interface IDecision_PersistentEvaluator
    {

    }


    public interface IAI_Idling
    {

    }

    public interface IAI_Searching
    {

    }


    public interface ITimelineAnalyzer
    {
        public (List<AttackSettingSO>, int) ExtractSettingsFromTimeline(
            ref CharacterContext ctx, PlayableDirector director);
        public TimelineClip GetActiveClip(PlayableDirector director);
    }


    public interface IDebugDisplay
    {
        public void UpdateDebugDisplay(ref CharacterContext ctx);
        public void UpdateGizmosSelectedDebugDisplay(ref CharacterContext ctx);
    }

    public interface ITimelineGhost
    {
        public void DrawTimelineEditModeGizmos(CharacterMonoBeer character, PlayableDirector playableDirector);
    }


    // End Of Name Space
}
