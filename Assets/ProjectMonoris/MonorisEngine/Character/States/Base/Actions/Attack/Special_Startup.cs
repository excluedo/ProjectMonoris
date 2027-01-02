using UnityEngine;
using MonorisEngine.Core;


namespace MonorisEngine.States.Base.Actions.Attack
{

    public class Special_Startup : ActionState
    {
        public Special_Startup(IController controller, ref CharacterContext ctx)
            : base(controller, ref ctx)
        {

        }


        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            SetControlState_LockAll_NonReserve(ref ctx);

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

        }

    }

}
