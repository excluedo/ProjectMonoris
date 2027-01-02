using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;

namespace MonorisEngine.States.Base.Actions.Ranged
{

    public class RangedWPWindDown : ActionState
    {

        int rangedWindDownFrames;

        public RangedWPWindDown(IController controller, ref CharacterContext ctx) : base(controller, ref ctx)
        {

        }


        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            PurifyAndSetState(ref ctx, StateType.RangedWPWindDown); // ステートのロック
            SetControlState_LockAll_CatchReserve(ref ctx);

            // 仕舞いフレーム数をセット
            rangedWindDownFrames =
                Mathf.RoundToInt(ctx.MyStats.baseParam.scopeWindDownFrames * ctx.RWPData.scopeWindDownTimeMult);

            // 銃を非表示にして HandPivot の回転をリセット
            ctx.equipCtx.rangedWPBeer.SetActive(false);
            if (ctx.MyHandPivot != null)
            {
                ctx.MyHandPivot.localRotation = Quaternion.identity;
            }

            Play(ref ctx);
        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);
            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;

            // 終了判定
            if (--rangedWindDownFrames <= 0)
            {
                PurifyAllState(ref ctx);
                ExecuteLatestReservation(ref ctx); // リザーブがあれば実行
                return;
            }

            Play(ref ctx);

        }




        void Play(ref CharacterContext ctx)
        {
            // ＊＊銃器を仕舞うモーションなど

        }

        // End Of Class
    }

    // End Of Name Space
}
