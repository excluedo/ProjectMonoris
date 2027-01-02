using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;


namespace MonorisEngine.States.Base.Actions.Attack
{
    public class Attack_Startup : ActionState
    {
        public Attack_Startup(IController controller, ref CharacterContext ctx)
            : base(controller, ref ctx)
        {

        }


        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            // Enterと同時に、他のステートフラグを折る。
            PurifyAndSetState(ref ctx, StateType.AttackStartup);


            // リザーブがあればリザーブの、なければ現在の入力方向を向かせる
            ctx.Systems.AttackHandler.TryTurnToInputDirection(ref ctx); 

            // アタックデータ未取得ならば取得
            if (ctx.currentAttackData == null)
            {
                ctx.Systems.AttackHandler.GetAttackData(ref ctx);
            }

            // 大剣から直剣への武器の切り替え
            // エフェクト

            ctx.actionCtx.currentAction = ReservedAction.Attack;
            PurifyAndSetState(ref ctx, StateType.Attacking);
            Broadcast(ref ctx, StateType.Attacking);
        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);

            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;


            


        }

    }

}
