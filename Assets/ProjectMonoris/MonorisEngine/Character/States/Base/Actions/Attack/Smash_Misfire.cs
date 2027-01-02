using UnityEngine;
using MonorisEngine.Core;


namespace MonorisEngine.States.Base.Actions.Attack
{
    public class Smash_Misfire : ActionState
    {

        public Smash_Misfire(IController controller, ref CharacterContext ctx)
            : base(controller, ref ctx)
        {

        }


        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            // Enterと同時に、他のステートフラグを折る。
            PurifyAndSetState(ref ctx, StateType.SmashMisfire);
            SetControlState_FreeAll(ref ctx);

            // 溜めすぎたスマッシュを解除してあげる親切心
            // 大剣のキラキラエフェクト終了

            // ここで終了しても良いかも？？
        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);

            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;

            // このステートは終了！
            PurifyAllState(ref ctx);
            BroadcastGroundedOrAirboneState(ref ctx);
        }

    }

}
