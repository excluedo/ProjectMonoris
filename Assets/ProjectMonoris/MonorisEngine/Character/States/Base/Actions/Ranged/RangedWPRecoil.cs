using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;

namespace MonorisEngine.States.Base.Actions.Ranged
{

    public class RangedWPRecoil : ActionState
    {



        public RangedWPRecoil(IController controller, ref CharacterContext ctx) : base(controller, ref ctx)
        {

        }


        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            PurifyAndSetState(ref ctx, StateType.RangedWPRecoil); // ステートのロック
            SetControlState_MoveOnly_NonReserve(ref ctx);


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

        // End Of Class
    }

    // End Of Name Space
}