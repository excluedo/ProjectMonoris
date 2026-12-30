using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.States.Base;

namespace MonorisEngine.States.Base.EnemyState
{

    public class PhaseTransition : BaseState
    {

        int currentFrame;


        public PhaseTransition(IController controller, ref CharacterContext ctx)
          : base(controller, ref ctx)
        {

        }


        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            PurifyAndSetState(ref ctx, StateType.PhaseTransition); // ステートのロック
            SetControlState_LockAll_NonReserve(ref ctx);

            var aiBehavior = ctx.MyAIBehavior;

            // 総合フレームの初期化
            currentFrame = aiBehavior.enemyPhases[ctx.enemyAI.currentEnemyPhase].PhaseTransitionTime;

            // ブレイクゲージの初期化
            ctx.Systems.Health.ResetBreakGauge(ref ctx);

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
