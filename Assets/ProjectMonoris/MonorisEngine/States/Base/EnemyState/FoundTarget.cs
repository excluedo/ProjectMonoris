using UnityEngine;using MonorisEngine.Core;using MonorisEngine.States.Base;

namespace MonorisEngine.States.Base.EnemyState
{

    public class FoundTarget : BaseState
    {

        int totalFrames;


        public FoundTarget(IController controller, ref CharacterContext ctx)
          : base(controller, ref ctx)
        {

        }


        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);

            // ノックバック中など、「見つけたぁ♡」 どころじゃない感じであれば実行しない
            if (ctx.state.isKnockbacking
                || ctx.state.isKnockUpping
                || ctx.state.isKnockFalling
                || ctx.state.isKnockDown
                || ctx.state.isStandUpping
                || ctx.state.isAngerMax
                || ctx.state.isBlownAway
                )
            {
                ctx.state.foundTarget = false;
                return;
            }


            PurifyAndSetState(ref ctx, StateType.FoundTarget); // ステートのロック
            SetControlState_LockAll_NonReserve(ref ctx);


            var aiBehavior = ctx.MyAIBehavior;

            // 総合フレームの初期化
            totalFrames = aiBehavior.enemyPhases[ctx.enemyAI.currentEnemyPhase].aiSetting.foundShockDur;

            // [！]　プレハブ作成
            var phys = ctx.physics;
            var dir = ctx.charaCtx.characterDirection;
            ctx.Systems.myBeer.CreateExclamationMark(
                new Vector2(phys.position.x + (phys.localScale.x / 2.0f * dir) + 0.1f, ctx.physics.myAABB.max.y + 0.1f), dir);

        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);
            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;




            if (totalFrames >= 0)
                totalFrames--;

            // フェーズ終了
            else
            {
                PurifyAllState(ref ctx);
                return;
            }

        }

    }

}
