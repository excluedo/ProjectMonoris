using UnityEngine;using System.Collections.Generic;using MonorisEngine.Directors;
using MonorisEngine.Core;
using MonorisEngine.States;
using MonorisEngine.States.Base.EnemyState;
using MonorisEngine.States.Base;
using MonorisEngine.States.Base.Damaging;
using MonorisEngine.States.Base.Transition;
using MonorisEngine.States.Base.Grounded;
using MonorisEngine.States.Base.Grounded.IdleState;
using MonorisEngine.States.Base.Grounded.MoveStates;
using MonorisEngine.States.Base.Airborne;
using MonorisEngine.States.Base.Airborne.AirStates;
using MonorisEngine.States.Base.Actions;
using MonorisEngine.States.Base.Actions.Attack;
using MonorisEngine.States.Base.Actions.Ranged;
using MonorisEngine.States.Base.Actions.Guard;
using MonorisEngine.States.Base.Actions.Dodge;
using MonorisEngine.States.Base.Actions.Jump;
using MonorisEngine.States.Base.Actions.Refresh;


namespace MonorisEngine.Controllers
{

    public class StateRegistry : IState
    {
        StateType currentStateType;
        AssamState currentState;
        AssamState baseState;
        StateType currentLv2State;
        StateType currentLv3State;


        private readonly Dictionary<StateType, AssamState> typeToLv2AssamState;
        private readonly Dictionary<StateType, AssamState> typeToLv3AssamState;



        // コンストラクタ
        public StateRegistry(ref CharacterContext ctx)
        {
            var controller = ctx.Systems.Controller;

            baseState = new BaseState(controller, ref ctx);

            typeToLv2AssamState = new Dictionary<StateType, AssamState>
            {
                { StateType.Grounded, new GroundedState(controller, ref ctx) },
                { StateType.Airborne, new AirborneState(controller, ref ctx) },
                { StateType.ActionState, new ActionState(controller, ref ctx) },
            };

            typeToLv3AssamState = new Dictionary<StateType, AssamState>
            { 
                // 自然遷移ステート（地上）
                { StateType.Idle, new Idle(controller, ref ctx) },
                { StateType.SlopeSlipping, new SlopeSlipping(controller, ref ctx) },
                { StateType.Moving, new Moving(controller, ref ctx)},
                { StateType.Frictioning, new Frictioning(controller, ref ctx)},
                { StateType.Turning, new Turning(controller, ref ctx)},
                { StateType.Dashing, new Dashing(controller, ref ctx)},
                { StateType.DashTurning, new DashTurning(controller, ref ctx)},
               
                 // 自然遷移ステート（空中）
                { StateType.NearGround, new NearGround(controller, ref ctx)},
                { StateType.Landing, new Landing(controller, ref ctx)},
                { StateType.StandingUp, new StandingUp(controller, ref ctx)},
                { StateType.Rising, new Rising(controller, ref ctx)},
                { StateType.Falling, new Falling(controller, ref ctx)},
               
                // アクションステート
                { StateType.JumpRising, new Jump_Rising(controller, ref ctx)},
                { StateType.Dodging, new Dodging(controller, ref ctx)},
                { StateType.DodgeWindDown, new Dodge_WindDown(controller, ref ctx)},
                { StateType.Guarding, new Guarding(controller, ref ctx)},
                { StateType.GuardWindDown, new GuardWindDown(controller, ref ctx)},
                { StateType.AttackStartup, new Attack_Startup(controller, ref ctx)},
                { StateType.Attacking, new Attacking(controller, ref ctx)},
                { StateType.AttackComboReception, new Attack_ComboReception(controller, ref ctx)},
                { StateType.AttackFollowThrough, new Attack_FollowThrough(controller, ref ctx)},
                { StateType.AttackWindDown, new Attack_WindDown(controller, ref ctx)},
                { StateType.SmashStartup, new Smash_Startup(controller, ref ctx)},
                { StateType.SmashMisfire, new Smash_Misfire(controller, ref ctx)},
                { StateType.SpecialStartup, new Special_Startup(controller, ref ctx)},

                { StateType.Refreshing, new Refreshing(controller, ref ctx)},
                { StateType.RefreshWindDown, new RefreshWindDown(controller, ref ctx)},

                // ガンアクション
                { StateType.RangedWPSetup, new RangedWPSetup(controller, ref ctx)},
                { StateType.RangedWPScoping, new RangedWPScoping(controller, ref ctx)},
                { StateType.RangedWPWindDown, new RangedWPWindDown(controller, ref ctx)},
                { StateType.RangedWPRecoil, new RangedWPRecoil(controller, ref ctx)},


                // 被弾ステート
                { StateType.HitStopping, new HitStopping(controller, ref ctx)},
                { StateType.Knockbacking, new Knockbacking(controller, ref ctx)},
                { StateType.LeanBacking, new LeanBacking(controller, ref ctx)},
                { StateType.KnockUpping, new KnockUpping(controller, ref ctx)},
                { StateType.KnockFalling, new KnockFalling(controller, ref ctx)},
                { StateType.KnockDown, new KnockDown(controller, ref ctx)},
                { StateType.Stunning, new Stunning(controller, ref ctx)},
                { StateType.AilmentWindDown, new AilmentWindDown(controller, ref ctx)},


                // 状態遷移ステート
                { StateType.AngerMax, new AngerMax(controller, ref ctx)},
                { StateType.BrakeTransition, new BrakeTransition(controller, ref ctx)},


                // エネミー専用ステート
                 { StateType.PhaseTransition, new PhaseTransition(controller, ref ctx)},
                 { StateType.FoundTarget, new FoundTarget(controller, ref ctx)},

            };


            ctx.Systems.Broadcaster.OnStateChanged += StateChangeRequest; // おめでとうございます！サブスク登録完了です!!
            ctx.Systems.Broadcaster.OnHappyDelete += OnHappyDelete; // おめでとうございます！サブスク登録完了です!!
            ctx.Systems.Controller = controller;

        }


        // プロパティ
        public StateType GetCurrentStateType => currentStateType;
        public AssamState GetCurrentState => currentState;
        public AssamState GetBaseState => baseState;

        void StateChangeRequest(ref CharacterContext ctx, StateType type)
        {

            if (typeToLv2AssamState.TryGetValue(type, out var state))
            {
                if (currentLv2State != type || ctx.charaCtx.isStateTransitionAnyAlse)
                {
                    Debug.Log($"{ctx.myName} : ⚠️ L2STATE CHANGE: {currentLv2State} " +
                        $"➔ {state} at Frame:{GameDirector.Instance.currentTotalFrame}");
                    currentLv2State = type;
                    ctx.currentState = type;
                    StateChanger(ref ctx, state);
                }
                else
                {
                    StateExecuter(ref ctx, state);
                }

                return;
            }


            if (typeToLv3AssamState.TryGetValue(type, out state))
            {
                if (currentLv3State != type || ctx.charaCtx.isStateTransitionAnyAlse)
                {
                    Debug.Log($"{ctx.myName} : ⚠️ L3STATE CHANGE: {currentLv3State} " +
                        $"➔ {state} at Frame:{GameDirector.Instance.currentTotalFrame}");
                    currentLv3State = type;
                    ctx.currentState = type;
                    StateChanger(ref ctx, state);
                }
                else
                {
                    StateExecuter(ref ctx, state);
                }

                return;
            }

            if (state == null) Debug.Log($"{ctx.myName} : 🍙警告：{type} がLv2/Lv3どちらの辞書にも登録されておりません！！");
        }

        void StateChanger(ref CharacterContext ctx, AssamState state)
        {
            // ステート遷移フラグ。次のフレームにはBaseState（→移行。PourGoldenDrop）にてFalseになる。
            ctx.charaCtx.hasStateTransitioned = true; // ステート移行があれば各ステートはExecuteをストップ（Return）する。
            ctx.charaCtx.isStateTransitionAnyAlse = false; // 一度だけ同一ステートのEnterに入れる鍵
            currentState = state;

            ctx.Systems.Controller.EnterRequestState(ref ctx, state);
        }

        void StateExecuter(ref CharacterContext ctx, AssamState state)
        {
            ctx.Systems.Controller.ExecuteRequestState(ref ctx, state);
        }



        void OnHappyDelete(ref CharacterContext ctx)
        {
            ctx.Systems.Broadcaster.OnStateChanged -= StateChangeRequest;
            ctx.Systems.Broadcaster.OnHappyDelete -= OnHappyDelete;
        }


        // End Of Class
    }

    // End Of Name Space
}
