using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;

namespace MonorisEngine.States.Base.Actions.Guard
{

    public class Guarding : ActionState
    {
        int justGuardWindowFrames;

        public Guarding(IController controller, ref CharacterContext ctx) : base(controller, ref ctx)
        {

        }


        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            // Enterと同時に、他のステートフラグを折る。
            PurifyAndSetState(ref ctx, StateType.Guarding);

            // ガード中移動可ならば MoveOnly 不可ならば LockAll
            if (ctx.MyStats.guardData.canGuardingMove)
                SetControlState_MoveOnly_NonReserve(ref ctx);
            else
                SetControlState_LockAll_NonReserve(ref ctx);

            // ガードの初期化
            ctx.Systems.Guard.GuardInitialization(ref ctx);
            ctx.Systems.Broadcaster.BroadcastActionEnter(ref ctx, ActionType.Guard); // アクションスタート通知

            Play(ref ctx);
        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);

            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;



            // ガードボタンを離すと後隙へ移行
            if (ctx.charaCtx.isGuardRelease || !ctx.charaCtx.isGuardPress)
            {
                ctx.Systems.Guard.FinalizeGuard(ref ctx);
                PurifyAndSetState(ref ctx, StateType.GuardWindDown);
                Broadcast(ref ctx, StateType.GuardWindDown);
                return;
            }

            // ジャンプ・ドッジでキャンセル
            if (ctx.charaCtx.isJumpDown || ctx.charaCtx.isDodgeDown)
            {
                ctx.Systems.BufferInput.CatchBufferInput(ref ctx);
                if (CheckCanActionReserve(ref ctx))
                {
                    ctx.Systems.Guard.FinalizeGuard(ref ctx);
                    ExecuteLatestReservation(ref ctx);
                    return;
                }
            }

            // アタックボタン入力でパリィ
            if (ctx.charaCtx.isAttackDown)
            {
                var parry = ctx.MyAttackSet.parry.parry;
                if (parry != null)
                {
                    ctx.currentAttackData = parry;
                    ctx.Systems.Guard.FinalizeGuard(ref ctx);
                    PurifyAndSetState(ref ctx, StateType.Attacking);
                    Broadcast(ref ctx, StateType.Attacking);
                    return;
                }
            }

            // スマッシュボタン入力でヘビィパリィ
            if (ctx.charaCtx.isSmashDown)
            {
                var heavyParry = ctx.MyAttackSet.parry.heavyParry;
                if (heavyParry != null)
                {
                    ctx.currentAttackData = heavyParry;
                    ctx.Systems.Guard.FinalizeGuard(ref ctx);
                    PurifyAndSetState(ref ctx, StateType.Attacking);
                    Broadcast(ref ctx, StateType.Attacking);
                    return;
                }
            }


            Play(ref ctx);


        }



        void Play(ref CharacterContext ctx)
        {

            ctx.Systems.Guard.TickGuard(ref ctx);

            // ガードモーションガードエフェクト

        }


        // End Of Class
    }

    // End Of Name Space
}