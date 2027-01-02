using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.States.Base;

namespace MonorisEngine.States.Base.Transition
{

    public class BrakeTransition : BaseState
    {

        int frameCounter;


        public BrakeTransition(IController controller, ref CharacterContext ctx)
          : base(controller, ref ctx)
        {

        }


        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            PurifyAndSetState(ref ctx, StateType.BrakeTransition); // ステートのロック
            SetControlState_LockAll_NonReserve(ref ctx);

            // エフェクトがバーン！

            // ここはだいぶあとで変更予定
            frameCounter = 1;
        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);
            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;


            //
            // フェーズ移行モーション
            //


            if (frameCounter >= 0)
                frameCounter--;

            // フェーズ終了
            else
            {
                PurifyAllState(ref ctx);
                return;
            }

        }

    }

}

