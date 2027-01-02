using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;

namespace MonorisEngine.States.Base.Damaging
{
    public class AilmentWindDown : BaseState
    {
        int frameCounter;

        public AilmentWindDown(IController controller, ref CharacterContext ctx) : base(controller, ref ctx)
        {

        }


        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            PurifyAndSetState(ref ctx, StateType.AilmentWindDown); // ステートのロック
            SetControlState_LockAll_CatchReserve(ref ctx); // 行動不能

            frameCounter = ctx.MyStats.baseParam.ailmentWindDownFrames;

            // 復帰モーション
            ctx.MySprite.color = Color.cyan;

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
            frameCounter--;

            if (frameCounter < 0)
            {
                // 状態異常からの復帰で自然ステートに戻る
                if (ctx.state.isHitStopping == false)
                {
                    ctx.MySprite.color = ctx.MyOriginalColor;
                    PurifyAllState(ref ctx);
                    ExecuteLatestReservation(ref ctx); // リザーブがあれば実行
                    return;
                }
            }

        }


        // End Of Class
    }

    // End Of Name Space
}

