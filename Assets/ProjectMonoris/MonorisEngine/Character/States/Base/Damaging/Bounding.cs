using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;

namespace MonorisEngine.States.Base.Damaging
{
    public class Bounding : BaseState
    {

        public Bounding(IController controller, ref CharacterContext ctx) : base(controller, ref ctx)
        {

        }


        public override void Enter(ref CharacterContext ctx)
        {
            //base.Enter(ref ctx);
            //PurifyAndSetState(ref ctx, StateType.Bounding); // ステートのロック
            //SetControlState_LockAll(ref ctx); // 行動不能

            //ctx.state.isGrounded = false; // ここうまくいくかな？？
            //ctx.charaCtx.justGroundingFrame = false;

            //// バウンド演出
            //float boundForceY = ctx.physics.currentVelocity.y * 2f;
            //ctx.Systems.Moving.PushVelocityRequest(ref ctx, boundForceY, VelocityMode.SetVerticalOnly);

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

            //// 浮いた後もっかい地面に着けば終了
            //if (ctx.charaCtx.justGroundingFrame)
            //{
            //    if (ctx.state.isHitStopping == false)
            //    {
            //        PurifyAndSetState(ref ctx, StateType.Landing);
            //        return;
            //    }
            //}

        }


        // End Of Class
    }

    // End Of Name Space
}



