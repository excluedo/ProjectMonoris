using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.States.Base;

namespace MonorisEngine.States.Base.Damaging
{

    public class LeanBacking : BaseState
    {

        public LeanBacking(IController controller, ref CharacterContext ctx)
          : base(controller, ref ctx)
        {

        }


        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            PurifyAndSetState(ref ctx, StateType.LeanBacking); // ステートのロック
            SetControlState_LockAll_CatchReserve(ref ctx);

            Play(ref ctx);
        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);
            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;

            // のけぞり中のオリジナル摩擦
            ctx.physics.currentVelocity.x *= 0.85f;

            Play(ref ctx);

        }




        void Play(ref CharacterContext ctx)
        {
            // のけぞりモーション


            ctx.battleCtx.leanBackCounter--;

            // リーンバック終了
            if (ctx.battleCtx.leanBackCounter < 0)
            {
                ctx.state.isLeanBacking = false;
                PurifyAllState(ref ctx);
                ExecuteLatestReservation(ref ctx); // リザーブがあれば実行
                return;
            }

        }

        // End Of Class
    }

    // End Of Name Space
}



