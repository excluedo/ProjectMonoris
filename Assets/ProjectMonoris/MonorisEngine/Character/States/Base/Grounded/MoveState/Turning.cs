using UnityEngine;
using MonorisEngine.Core;


namespace MonorisEngine.States.Base.Grounded.MoveStates
{
    public class Turning : GroundedState
    {

        public Turning(IController controller, ref CharacterContext ctx)
            : base(controller, ref ctx)
        {

        }



        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);

            SetControlState_FreeAll(ref ctx);

            if (!ctx.state.isSumoOffering) // Sumoで押し合っている間は向き変更させない
                ctx.Systems.Moving.ReverseDirection(ref ctx);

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


            // ＊＊＊ターンモーション

        }

    }

}
