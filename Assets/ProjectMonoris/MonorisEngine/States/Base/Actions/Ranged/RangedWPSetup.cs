using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;

namespace MonorisEngine.States.Base.Actions.Ranged
{

    public class RangedWPSetup : ActionState
    {
        int scopeSetupFrames;

        public RangedWPSetup(IController controller, ref CharacterContext ctx) : base(controller, ref ctx)
        {

        }


        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            PurifyAndSetState(ref ctx, StateType.RangedWPSetup); // ステートのロック
            SetControlState_LockAll_NonReserve(ref ctx);

            // 射撃兵装の準備にかかるフレーム数
            scopeSetupFrames = 
                Mathf.FloorToInt(ctx.MyStats.baseParam.scopeSeupFrames * ctx.RWPData.scopeSetupTimeMult);

            Play(ref ctx);
        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);
            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;

            // 構え終わったらスコーピングステートへ遷移
            if (--scopeSetupFrames <= 0)
            {
                PurifyAndBroadcast(ref ctx, StateType.RangedWPScoping);
                return;
            }

            Play(ref ctx);

        }




        void Play(ref CharacterContext ctx)
        {

            // 取り出しや構えモーションなど

        }

        // End Of Class
    }

    // End Of Name Space
}
