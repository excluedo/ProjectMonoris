using UnityEngine;
using MonorisEngine.Directors;
using MonorisEngine.Controllers;
using MonorisEngine.Defines;
using MonorisEngine.Physics;
using MonorisEngine.Logic;
using MonorisEngine.Logic.EnemyAI;
using MonorisEngine.Logic.EnemyAI.Ambient;
using MonorisEngine.Logic.EnemyAI.Decision;
using MonorisEngine.Logic.EnemyAI.Decision.Evaluator;
using MonorisEngine.Logic.EnemyAI.Decision.Founded;
using MonorisEngine.TimelineExtensions;

namespace MonorisEngine.Core
{

    public class ContextHelper
    {

        // End Of Class
    }


    /// <summary>
    /// アクションが実行できるかどうかを判定するヘルパークラス
    /// </summary>
    public static class StateConditionHelper
    {
        //// どんなアクションも割り込めない 「強制ロック」 状態
        //public static bool IsSystemLocked(ref CharacterContext ctx)
        //{
        //    return ctx.state.isHitStopping
        //        || ctx.state.isKnockbacking
        //        || ctx.state.isLeanBacking
        //        || ctx.state.isStunning
        //        || ctx.state.isKnockUpping
        //        || ctx.state.isKnockFalling
        //        || ctx.state.isKnockDown
        //        || ctx.state.isBlownAway
        //        || ctx.state.isBrakeTransition
        //        || ctx.state.isPhaseTransition;
        //}

        //// アクションが出せる基本条件
        //public static bool CanStartStandardAction(ref CharacterContext ctx)
        //{
        //    if (IsSystemLocked(ref ctx)) return false;
        //    if (ctx.state.isSlopeSlipping) return false;
        //    return true;
        //}


        // End Of Class
    }


    /// <summary>
    /// CTXの初期設定を行い、全クラスを作成しCTXに詰めるヘルパークラス
    /// </summary>
    public static class CreateSystems
    {
        public static void InitializeCharacterContext(ref CharacterContext ctx, MyBeerData data, bool isAI)
        {
            ctx.battleCtx.skillCoolMap = new();
            ctx.physics.velocityRequestQueue = new();
            ctx.physics.gravityRequestQueue = new();

            ctx.attack.secPerFrame = 1 / GameDirector.Instance.framePerSec;
            ctx.physics.groundCastFilter = new ContactFilter2D();
            ctx.physics.groundCastFilter.SetLayerMask(GameDirector.Instance.groundLayer);
            // レイヤーセッティング
            ctx.LayerSetting.myLayer = data.myLayer;
            ctx.LayerSetting.myInvincibleLayer = data.myInvincibleLayer;
            ctx.LayerSetting.myPlacementLayer = data.myPlacementLayer;
            ctx.LayerSetting.enemyLayer = data.enemyLayer;
            ctx.LayerSetting.enemyPlacementLayer = data.enemyPlacementLayer;
            // 移動速度をリセット
            ctx.actionCtx.verticalMovePercentage = 1f;
            ctx.actionCtx.horizontalMovePercentage = 1f;

            ctx.charaCtx.characterDirection = data.direction;
            ctx.physics.localScale = new Vector3(ctx.charaCtx.characterDirection, 1, 1);

            ctx.physics.filter = new ContactFilter2D(); // ←　ナニコレ？？？
        }

        public static void CreateCharacterSystems(ref CharacterContext ctx)
        {
            ctx.Systems.Controller = new Controllers.CharacterController(ref ctx);
            ctx.Systems.Broadcaster = new BroadcastStation();
            ctx.Systems.ShootingInfo = new ShootingInfo();
            ctx.Systems.TimelineAnalizer = new AnalyzeAndBuildLogic();
            ctx.Systems.State = new StateRegistry(ref ctx);
            ctx.Systems.Health = new CharacterHealth(ref ctx);
            ctx.Systems.Ailment = new AilmentLogic(ref ctx);
            ctx.Systems.HitReaction = new HandleHitReaction(ref ctx);
            ctx.Systems.BufferInput = new TryBufferInput();
            ctx.Systems.AttackHandler = new HandleAttackLogic(ctx.PlayableDirector);
            ctx.Systems.SpecialEnter = new SpecialAttackStartLogic();
            ctx.Systems.Jump = new JumpLogic();
            ctx.Systems.Dodge = new DodgeLogic();
            ctx.Systems.Moving = new HandleMoving();
            ctx.Systems.Gravity = new HandleGravity();
            ctx.Systems.GizmoDrawer = new GizmoDrawer();
            ctx.Systems.Attack = new AttackLogic(ctx.LayerSetting.myLayer);
            ctx.Systems.Guard = new GuardLogic();
            ctx.Systems.Refresh = new RefreshLogic();
            ctx.Systems.Scope = new ScopeLogic();
            ctx.Systems.Shooting = new ShootingLogic();
            ctx.Systems.Damage = new DamageResolver();
            ctx.Systems.Caster = new FutureSightResolver();
            ctx.Systems.GroundAABB = new GroundAABBRuler();
        }

        public static void CreateAISystems(ref CharacterContext ctx)
        {
            if (!ctx.isAI) return; // ロボチガウ　ロボチガウ

            ctx.AISystems.EnemyAI = new EnemyAI(ref ctx);
            ctx.AISystems.ActionTransition = new EnemyAI_IsActionTransitionLogic();
            ctx.AISystems.GroundCheck = new EnemyAI_GroundChecker(ref ctx);
            ctx.AISystems.BrakeOnCliff = new EnemyAI_BrakingOnCliff(ref ctx);
            ctx.AISystems.Ambient = new EnemyAI_AmbientAction(ref ctx);
            ctx.AISystems.CombatDecision = new CombatDecision(ref ctx);
            ctx.AISystems.FoundedDecision = new FoundedDecision(ref ctx);

            ctx.AmbientSys.Idle = new AI_Ambient_Idle();
            ctx.AmbientSys.Linear = new AI_Ambient_Linear(ref ctx);
            ctx.AmbientSys.Patrol = new AI_Ambient_Patrol(ref ctx);
            ctx.AmbientSys.Random = new AI_Ambient_Random(ref ctx);
            ctx.AmbientSys.Return = new AI_Ambient_ReturnHome(ref ctx);
            ctx.AmbientSys.Sentry = new AI_Ambient_Sentry(ref ctx);
            ctx.AmbientSys.Sleep = new AI_Ambient_Sleep(ref ctx);

            ctx.FoundedSys.AdoringFollow = new AdoringFollow();
            ctx.FoundedSys.AlertOthers = new AlertOthers();
            ctx.FoundedSys.Chase = new Chase();
            ctx.FoundedSys.CircleOrbit = new CircleOrbit();
            ctx.FoundedSys.DashChase = new DashChase();
            ctx.FoundedSys.EscapeToHighGround = new EscapeToHighGround();
            ctx.FoundedSys.Flee = new Flee();
            ctx.FoundedSys.Intimidate = new Intimidate();
            ctx.FoundedSys.KeepDistance = new KeepDistance();
            ctx.FoundedSys.PlayDead = new PlayDead();
            ctx.FoundedSys.RocketRam = new RocketRam();
            ctx.FoundedSys.TrapPlacement = new TrapPlacement();

            ctx.EvaluatorSys.BlessedRank = new BlessedRankEvaluator();
            ctx.EvaluatorSys.Brave = new BraveEvaluator();
            ctx.EvaluatorSys.Calm = new CalmEvaluator();
            ctx.EvaluatorSys.Decisive = new DecisiveEvaluator();
            ctx.EvaluatorSys.Energish = new EnergishEvaluator();
            ctx.EvaluatorSys.Independent = new IndependentEvaluator();
            ctx.EvaluatorSys.Logicist = new LogicistEvaluator();
            ctx.EvaluatorSys.Opportunist = new OpportunistEvaluator();
            ctx.EvaluatorSys.Persistent = new PersistentEvaluator();

        }

        public static void CreateEquipmentSystems(Transform rootTransform, ref CharacterContext ctx)
        {
            // 射撃コントローラーを起動
            IEquipmentModule[] modules = rootTransform.GetComponentsInChildren<IEquipmentModule>(true);
            foreach (var module in modules)
            {
                module.Setup(ref ctx);
            }
        }

        // End Of Class
    }

    // End Of Name Space
}