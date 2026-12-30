using UnityEngine;using MonorisEngine.Core;using MonorisEngine.Defines;

namespace MonorisEngine.States.Base.Actions.Refresh
{

    public class RefreshWindDown : ActionState
    {

        public RefreshWindDown(IController controller, ref CharacterContext ctx) : base(controller, ref ctx)
        {

        }


        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            PurifyAndSetState(ref ctx, StateType.RefreshWindDown); // ステートのロック
            SetControlState_ActionOnly(ref ctx);

            // ✨ ここにリフレッシュ終了のモーション・VFX・SEを足す！いや足さない。疎結合にするもんね。

            ctx.Systems.Refresh.FinalizeRefresh(ref ctx);

            Play(ref ctx);
        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);
            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;

            if (ctx.charaCtx.isFlareRelease || !ctx.charaCtx.isFlarePress)
            {
                // ✨ ここにリフレッシュ終了のVFX・SE停止を足す！いや足さない。疎結合にするもんね。

                ctx.Systems.Refresh.FinalizeRefresh(ref ctx);
                PurifyAllState(ref ctx);
                return;
            }

            Play(ref ctx);

        }




        void Play(ref CharacterContext ctx)
        {
            // ✨ ここにループ中の演出フックを足してもOK！

            // ここでアクション入力の処理
        }

        // End Of Class
    }

    // End Of Name Space
}