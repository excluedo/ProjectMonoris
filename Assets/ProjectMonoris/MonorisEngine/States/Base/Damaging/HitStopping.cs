using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.States.Base;

namespace MonorisEngine.States.Base.Damaging
{

    public class HitStopping : BaseState
    {

        Vector2 originalScale;

        public HitStopping(IController controller, ref CharacterContext ctx)
          : base(controller, ref ctx)
        {
            
        }


        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            PurifyAndSetState(ref ctx, StateType.HitStopping); // ステートのロック
            SetControlState_LockAll_CatchReserve(ref ctx);

            // ダメージモーションへ
            // ↓例
            originalScale = ctx.physics.localScale;
            ctx.physics.localScale.x *= 0.8f;
            ctx.physics.localScale.y *= 1.1f;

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
            ctx.battleCtx.hitStopCounter--;

            if (ctx.battleCtx.hitStopCounter < 0)
            {
                ctx.state.isHitStopping = false;
                ctx.physics.localScale = originalScale;

                if (ctx.battleCtx.knockbackCounter > 0)
                {
                    PurifyAndBroadcast(ref ctx, StateType.Knockbacking);
                    return;
                }

                PurifyAllState(ref ctx);
                ExecuteLatestReservation(ref ctx); // リザーブがあれば実行
                return;
            }

        }

        // End Of Class
    }

    // End Of Name Space
}


