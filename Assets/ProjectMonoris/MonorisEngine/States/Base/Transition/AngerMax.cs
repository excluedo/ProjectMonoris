using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.States.Base;

namespace MonorisEngine.States.Base.Transition
{

    public class AngerMax : BaseState
    {

        int currentFrame;


        public AngerMax(IController controller, ref CharacterContext ctx)
          : base(controller, ref ctx)
        {

        }


        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            PurifyAndSetState(ref ctx, StateType.PhaseTransition); // ステートのロック
            SetControlState_LockAll_NonReserve(ref ctx);

            // 怒りゲージを限界数値にセット
            ctx.stateOfLive.currentAngerGauge = ctx.MyStats.baseParam.endurance;

            ctx.stateOfLive.isAngerMax = true;

            //var stats = ctx.MyStats;

            // 総合フレームの初期化
            //currentFrame = stats.enemyPhases[stats.currentEnemyPhase].PhaseTransitionTime;

        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);
            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;


            //
            // フェーズ移行モーション
            //


            if (currentFrame >= 0)
                currentFrame--;

            // フェーズ終了
            else
            {
                PurifyAllState(ref ctx);
                return;
            }

        }

    }

}
