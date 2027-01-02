using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.States.Base;

namespace MonorisEngine.States.Base.Grounded.IdleState
{

    public class KnockDown : BaseState
    {

        int knockDownCounter;

        public KnockDown(IController controller, ref CharacterContext ctx)
          : base(controller, ref ctx)
        {

        }


        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            PurifyAndSetState(ref ctx, StateType.KnockDown); // ステートのロック
            SetControlState_LockAll_NonReserve(ref ctx); // 行動不能
            SetCharacterInvincible(ref ctx, true);  // ノックダウン中は無敵

            // ノックダウンモーションへ変更
            ctx.MySprite.color = Color.yellow; // ここはあとで消す

            knockDownCounter = ctx.stateOfLive.vitality switch
            {
                Vitality.Healthy => 12,
                Vitality.Wounded => 24,
                Vitality.Broken => 48,
                Vitality.NearDeath => 72,
                _ => 6
            };


            // 落下時にノックバックX速度をパージする
            ctx.physics.currentVelocity.x = 0;

           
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
            // ノックダウンモーション




            // ノックダウン中は重力にバイアス
            var pref = ctx.MyStats.gravityPref;
            ctx.Systems.Gravity.PushGravityRequest(ref ctx, pref.fallingGravity * pref.knockDawningGravityMult);


            knockDownCounter--;

            // ノックダウン終了
            if (knockDownCounter <= 0)
            {
                ctx.actionCtx.canAct = true; // アクションできるよ
                ctx.actionCtx.canMove = true; // 移動できるよ
                SetCharacterInvincible(ref ctx, false); // 無激解除
                ctx.MySprite.color = Color.white; // ここはあとで消す
                PurifyAndSetState(ref ctx, StateType.StandingUp);
                Broadcast(ref ctx, StateType.StandingUp);
                return;
            }

        }

        // End Of Class
    }

    // End Of Name Space
}


