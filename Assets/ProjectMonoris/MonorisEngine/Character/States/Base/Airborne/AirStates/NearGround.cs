using UnityEngine;
using MonorisEngine.Core;


namespace MonorisEngine.States.Base.Airborne.AirStates
{
    public class NearGround : AirborneState
    {
        public NearGround(IController controller, ref CharacterContext ctx)
            : base(controller, ref ctx)
        {

        }


        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            // 着地移行モーション

            // ＊＊＊着地間際から着地モーション終了＆立ち上がり途中までの間はアクションさせない
            PurifyAndSetState(ref ctx, StateType.NearGround);
            SetControlState_MoveOnly_NonReserve(ref ctx);

        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);

            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;

            if (ctx.state.isGrounded)
            {
                PurifyAndSetState(ref ctx, StateType.Landing);
                return;
            }
        }

    }

}
