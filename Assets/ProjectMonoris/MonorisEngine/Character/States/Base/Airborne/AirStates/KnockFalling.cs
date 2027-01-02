using UnityEngine;using MonorisEngine.Directors;using MonorisEngine.Core;


namespace MonorisEngine.States.Base.Airborne.AirStates
{

    public class KnockFalling : BaseState
    {

        public KnockFalling(IController controller, ref CharacterContext ctx)
          : base(controller, ref ctx)
        {
            
        }


        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            PurifyAndSetState(ref ctx, StateType.KnockFalling); // ステートのロック

            if (ctx.LayerSetting.myLayer == GameDirector.Instance.playerLayer)
            {
                // プレイヤーなら、アクション実行でこのステートは抜けられる
                SetControlState_ActionOnly(ref ctx);
            }
            else
            {
                // エネミーならば　「ドテッ☆」　するまで許してあげない♡
                SetControlState_LockAll_NonReserve(ref ctx); // ふひひ
            }

            // ノックフォーリングモーションへ遷移

            Play(ref ctx);
        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);
            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;

            // 攻擊でまた打ち上げられたらノックアップへ遷移
            if (ctx.physics.currentVelocity.y > 0)
            {
                PurifyAndSetState(ref ctx, StateType.KnockUpping);
                Broadcast(ref ctx, StateType.KnockUpping);
                return;
            }

            // ノックバック中のオリジナル空気抵抗（Fliction）
            ctx.physics.currentVelocity.x *= 0.95f;

            Play(ref ctx);

        }




        void Play(ref CharacterContext ctx)
        {
            // 落下重力を変更（ふわっ。）により空中コンボを叩き込み放題なのです!!🌟🤩ふひひ
            var pref = ctx.MyStats.gravityPref;
            ctx.Systems.Gravity.PushGravityRequest(ref ctx, pref.fallingGravity * pref.knockDawningGravityMult);


            // ノックフォーリングモーション


            // ノックフォーリング終了
            // 空中から地面に到達時、GroundedStateにてKnockFallingフラグが折られ、KnockDownステートへと遷移されます。

        }

        // End Of Class
    }

    // End Of Name Space
}


