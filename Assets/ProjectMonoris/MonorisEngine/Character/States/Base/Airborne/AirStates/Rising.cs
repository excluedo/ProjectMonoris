using UnityEngine;using MonorisEngine.Core;

namespace MonorisEngine.States.Base.Airborne.AirStates
{
    public class Rising : AirborneState
    {
        public Rising(IController controller, ref CharacterContext ctx)
            : base(controller, ref ctx)
        {

        }



        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            SetControlState_FreeAll(ref ctx);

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
            // X軸移動はAirborneStateで済み //

            // 空中方向転換
            if (ctx.charaCtx.isCharDirIgnoreInputDir)
            {
                // 🍙🍙🍙　これだと向きが逆になるだけなので、後に内部の向きだけ変更してモーション再生に変えます。
                ctx.Systems.Moving.ReverseDirection(ref ctx);
            }

        }

    }

}
