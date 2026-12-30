using UnityEngine;using MonorisEngine.Core;using MonorisEngine.Defines;

namespace MonorisEngine.States.Base.Actions.Refresh
{

    public class Refreshing : ActionState
    {

        public Refreshing(IController controller, ref CharacterContext ctx) : base(controller, ref ctx)
        {

        }


        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            PurifyAndSetState(ref ctx, StateType.Refreshing); // ステートのロック
            SetControlState_LockAll_NonReserve(ref ctx);

            ctx.Systems.Refresh.RefreshInitialization(ref ctx);
            ctx.Systems.Broadcaster.BroadcastActionEnter(ref ctx, ActionType.Refresh); // 開始通知

            Play(ref ctx);
        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);
            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;

            if (ctx.charaCtx.isFlareRelease || !ctx.charaCtx.isFlarePress)
            {
                PurifyAndBroadcast(ref ctx, StateType.RefreshWindDown);
                return;
            }

            Play(ref ctx);

        }




        void Play(ref CharacterContext ctx)
        {
            // ✨ ここにループ中の演出フックを足してもOK！

            // 回復の計算・Healthへの指示はすべてロジックに丸投げ
            ctx.Systems.Refresh.TickRefreshing(ref ctx);
        }

        // End Of Class
    }

    // End Of Name Space
}

