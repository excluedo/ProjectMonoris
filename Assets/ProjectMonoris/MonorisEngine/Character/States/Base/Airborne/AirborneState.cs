using UnityEngine;using MonorisEngine.Core;

namespace MonorisEngine.States.Base.Airborne
{
    public class AirborneState : BaseState
    {

        public AirborneState(IController controller, ref CharacterContext ctx)
            : base(controller, ref ctx)
        {
            
        }


        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);

            // 接地してればGroundedステートへ。
            if (ctx.state.isGrounded)
            {
                Broadcast(ref ctx, StateType.Grounded);
                return;
            }

            SetControlState_FreeAll(ref ctx); // 自然ステート(*´ｪ`*)

            // 接地していなければジャンプカウントは１になる
            if (ctx.actionCtx.currentJumpCount == 0)
                ctx.actionCtx.currentJumpCount = 1;

        }


        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);
            if (this is AirborneState && ctx.charaCtx.isLv2Executed) return;
            if (this is AirborneState) ctx.charaCtx.isLv2Executed = true;

            // ステートの切り替わりがあればReturn（お約束）
            if (ctx.charaCtx.hasStateTransitioned) return;

            // 接地してればGroundedステートへ。
            if (ctx.state.isGrounded)
            {
                Broadcast(ref ctx, StateType.Grounded);
                return;
            }

            // 空中のX移動は一括してここでやっておく。
            if (ctx.actionCtx.canMove) ctx.Systems.Moving.CalculateBaseMove(ref ctx);


            // 条件分岐の上、子ステートのどれを実行するのか決定
            DecideAndBroadcastChildState(ref ctx);

        }


        /// <summary>
        /// 子ステートのどれを実行するのか決定。同じステートを呼び続けても看板娘（StateRegistry）が無視するから
        /// Enterが連打で呼び出されるなんてことはないよ～ん(*´ω｀*)
        /// </summary>
        void DecideAndBroadcastChildState(ref CharacterContext ctx)
        {
            if (ctx.state.isKnockUpping)
            {
                Broadcast(ref ctx, StateType.KnockUpping);
                return;
            }

            if (ctx.state.isKnockFalling)
            {
                Broadcast(ref ctx, StateType.KnockFalling);
                return;
            }

            if (ctx.state.isNearGround)
            {
                Broadcast(ref ctx, StateType.NearGround);
                return;
            }

            // 上昇中ならライジング
            if (ctx.physics.currentVelocity.y >= 0)
            {
                Broadcast(ref ctx, StateType.Rising);
                return;
            }

            //　下降中ならフォーリング
            Broadcast(ref ctx, StateType.Falling);
        }

    }

}
