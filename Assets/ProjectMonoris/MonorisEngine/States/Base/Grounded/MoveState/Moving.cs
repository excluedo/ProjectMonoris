using UnityEngine;
using MonorisEngine.Core;


namespace MonorisEngine.States.Base.Grounded.MoveStates
{
    public class Moving : GroundedState
    {

        public Moving(IController controller, ref CharacterContext ctx)
            : base(controller, ref ctx)
        {

        }



        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);

            SetControlState_FreeAll(ref ctx);

            Play(ref ctx);
        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);

            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;


            //if (Mathf.Abs(ctx.frameCtx.moveInput.x) < 0.2) // X方向の入力がなければ
            //{
            //    if (ctx.physics.currentVelocity.x > 0.1) Broadcast(ref ctx, StateType.Frictioning); // 速度があれば摩擦ブレーキ
            //    else { Broadcast(ref ctx, StateType.Idle); return; } // 止まっていればアイドルモーションへ
            //}

            //if (ctx.Systems.Moving.IsTurning(ref ctx)) // 方向キーと速度が逆ならターン中
            //    Broadcast(ref ctx, StateType.Turning);


            Play(ref ctx);


        }



        void Play(ref CharacterContext ctx)
        {
            //キャラの向き
            ctx.Systems.Moving.CheckCharacterDir(ref ctx);

        }

    }

}
