using UnityEngine;using MonorisEngine.Core;

namespace MonorisEngine.States.Base.Grounded.MoveStates
{
        /// <summary>
        /// 
        /// 🍙🍙🍙　空中でもダッシュできるが滞空モーションは変化させないので、ダッシュフラグはBaseStateで管理する。
        /// 
        /// 　　　　　（DashAirRising DashAirFalling DashAirRising_Friction とかいう闇鍋を作らなくてよい。）
        /// 　　　　　
        /// 　　　　　　Dashingステートは地上のダッシュモーションを持たせるために使う。
        /// 　　　　　　
        /// 　　　　　　dashOfferingをTrueにするのは、Dodgeステートの役目！（Groundedであればこちらを呼んでもらおう。）
        /// 　　　　　　
        /// 　　　　　　速度の変化についてはHandleMovingが判定しているよ。
        /// 
        /// </summary>
        /// 
    public class Dashing : GroundedState
    {

        public Dashing(IController controller, ref CharacterContext ctx)
            : base(controller, ref ctx)
        {

        }



        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);

            SetControlState_FreeAll(ref ctx);

            // ダッシュ開始！（処理はBaseState）
            ctx.state.isDashOffering = true;
            ResetDashEndCounter(ref ctx);

            Play(ref ctx);
        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);

            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;

            // ダッシュ中は向きを入力に合わせる
            ctx.Systems.Moving.FaceInputDir(ref ctx);

            Play(ref ctx);


        }



        void Play(ref CharacterContext ctx)
        {

            // ＊＊＊だーっしゅ！！！


        }


        void ResetDashEndCounter(ref CharacterContext ctx)
        {
            ctx.actionCtx.dashEndCounter = ctx.MyStats.dashPref.dashEndCountFrame;
        }

    }

}
