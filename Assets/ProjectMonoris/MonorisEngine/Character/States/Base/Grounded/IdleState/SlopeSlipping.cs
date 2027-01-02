using UnityEngine;
using MonorisEngine.Core;


namespace MonorisEngine.States.Base.Grounded.IdleState
{
    /// <summary>
    /// 急斜面の降下。ジャンプ・ドッジはできる。滑りきるまで移動は不可。
    /// </summary>
    public class SlopeSlipping : GroundedState
    {
        public SlopeSlipping(IController controller, ref CharacterContext ctx)
            : base(controller, ref ctx)
        {

        }



        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);

            PurifyAndSetState(ref ctx, StateType.SlopeSlipping);
            SetControlState_LockAll_NonReserve(ref ctx);

            Play(ref ctx);
        }




        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);

            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;

            // 地面につけば終了
            if (ctx.state.isGrounded)
            {
                PurifyAllState(ref ctx);
            }

            // スロープ重力を適用
            ctx.Systems.Gravity.PushGravityRequest(ref ctx, 100);

            Play(ref ctx);

        }



        void Play(ref CharacterContext ctx)
        {
            CheckAndUpdateDirection(ref ctx);

            // ＊＊＊　滑り降りモーション

        }

    }

}
