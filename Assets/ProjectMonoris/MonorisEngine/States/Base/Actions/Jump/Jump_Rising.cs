using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;


namespace MonorisEngine.States.Base.Actions.Jump
{
    public class Jump_Rising : ActionState
    {
        public Jump_Rising(IController controller, ref CharacterContext ctx)
            : base(controller, ref ctx)
        {

        }



        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            // Enterと同時に、他のステートフラグを折る。
            PurifyAndSetState(ref ctx, StateType.JumpRising);
            SetControlState_MoveOnly_CatchReserve(ref ctx);

            // ジャンプの初期化
            ctx.Systems.Jump.JumpInitialization(ref ctx);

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

            ctx.Systems.Jump.TickJump(ref ctx);


            // ジャンプ初動終了ならアクション解禁
            if (ctx.actionCtx.isJumpMomentum == false)
            {
                ctx.actionCtx.canAct = true;
            }

            // ジャンプ初動中のリザーブがあれば実行
            if (ctx.actionCtx.isJumpOffering && !ctx.actionCtx.isJumpMomentum)
            {
                if (ctx.Systems.Jump.HasJumpMomentumReserve(ref ctx))
                {
                    if (CheckCanActionReserve(ref ctx)) // リザーブが実行可能か調べる
                    {
                        ctx.Systems.Jump.FinalizeJump(ref ctx);
                        ExecuteLatestReservation(ref ctx);
                        return;
                    }
                }
            }

            // ジャンプ終了なら次のステートへ
            if (ctx.actionCtx.isJumpOffering == false)
            {
                PurifyAllState(ref ctx); // 全ステートフラグを折ってBaseStateに次のステートを決めてもらう
                return;
            }

        }

    }

}
