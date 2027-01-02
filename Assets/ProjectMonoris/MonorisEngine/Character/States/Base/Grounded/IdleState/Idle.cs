using UnityEngine;
using MonorisEngine.Core;


namespace MonorisEngine.States.Base.Grounded.IdleState
{
    public class Idle : GroundedState
    {
        public Idle(IController controller, ref CharacterContext ctx)
            : base(controller, ref ctx)
        {

        }



        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);

            PurifyAndSetState(ref ctx, StateType.Idle);
            SetControlState_FreeAll(ref ctx);

            Play(ref ctx);
        }




        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);

            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;

            if (Mathf.Abs(ctx.charaCtx.moveInput.x) > 0.2f)
                Broadcast(ref ctx, StateType.Moving);

            Play(ref ctx);

        }



        void Play(ref CharacterContext ctx)
        {
           
            // ＊＊＊　待機モーション

        }

    }

}
