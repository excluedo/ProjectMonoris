using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;

namespace MonorisEngine.States.Base.Actions.Guard
{

    public class GuardWindDown : ActionState
    {
        int guardWindDownFrames;

        public GuardWindDown(IController controller, ref CharacterContext ctx) : base(controller, ref ctx)
        {

        }


        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            // Enterと同時に、他のステートフラグを折る。
            PurifyAndSetState(ref ctx, StateType.GuardWindDown);
            ctx.state.isGuardWindDown = true;
            SetControlState_LockAll_CatchReserve(ref ctx);

            guardWindDownFrames = ctx.MyStats.guardData.guardWindDownFrames;

            Play(ref ctx);
        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);

            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;



            Play(ref ctx);

        }



        void Play(ref CharacterContext ctx)
        {
            // ドッジキャンセル
            if (ctx.MyStats.guardData.canCancelWindDownByDodge && ctx.charaCtx.isDodgePress)
            {
                PurifyAndSetState(ref ctx, StateType.Dodging);
                Broadcast(ref ctx, StateType.Dodging);
                return;
            }

            // ジャンプキャンセル
            if (ctx.MyStats.guardData.canCancelWindDownByJump && ctx.charaCtx.isJumpPress)
            {
                PurifyAndBroadcast(ref ctx, StateType.JumpRising);
                return;
            }

            guardWindDownFrames--;

            // 後隙終了で自然ステートへ
            if (guardWindDownFrames <= 0)
            {
                PurifyAllState(ref ctx);
                ExecuteLatestReservation(ref ctx); // リザーブがあれば実行
                return;
            }
        }
    




        // End Of Class
    }

    // End Of Name Space
}