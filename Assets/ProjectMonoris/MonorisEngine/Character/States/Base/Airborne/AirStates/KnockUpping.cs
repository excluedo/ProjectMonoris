using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;
using MonorisEngine.States.Base;


namespace MonorisEngine.States.Base.Airborne.AirStates
{

    public class KnockUpping : BaseState
    {

        public KnockUpping(IController controller, ref CharacterContext ctx)
          : base(controller, ref ctx)
        {
            
        }


        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            PurifyAndSetState(ref ctx, StateType.KnockUpping); // ステートのロック
            SetControlState_LockAll_NonReserve(ref ctx);

            //var reaction = ctx.battleCtx.damagedNotification.HitReaction;
            //Debug.Log($"{ctx.MyCollider.name} にノックバックフォースを与えます。=> {reaction.forceVector}");
            //ctx.Systems.Moving.PushVelocityRequest(ref ctx, reaction.forceVector, VelocityMode.Set);

            Play(ref ctx);

        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);
            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;

            // ノックアップ中のオリジナル空気抵抗（Fliction）
            ctx.physics.currentVelocity.x *= 0.95f;

            Play(ref ctx);
            
        }




        void Play(ref CharacterContext ctx)
        {

            
            var pref = ctx.MyStats.gravityPref;

            // ある程度浮かないと ノックアップ ではない！
            if (ctx.Systems.GroundAABB.GetClosestFloorDistanceY < 1.25f)
            {
                // ノックアップ終了
                if (ctx.physics.currentVelocity.y <= 0)
                {
                    PurifyAllState(ref ctx);
                    return;
                }

                return;
            }


            if (ctx.physics.currentVelocity.y <= pref.knockUpApexVelocityY)
            {
                // 頂点付近の重力を変更（ふわぁっ）により空中コンボを叩き込みやすくなる！！
                ctx.Systems.Gravity.PushGravityRequest(ref ctx, pref.risingGravity * pref.knockUpApexGravityMult);
            }
            else
            {
                // 上昇重力を変更（ふわっ。）により空中コンボを叩き込みやすくなる？？
                ctx.Systems.Gravity.PushGravityRequest(ref ctx, pref.risingGravity * pref.knockUppingGravityMult);
            }
            

            // ノックアップモーション
            if (ctx.physics.currentVelocity.y > 0)
            {
                // Velocityとアニメーションを連動？？
            }
            else
            {

            }

            //knockedMomentum--;


            // ノックアップ終了
            if (ctx.physics.currentVelocity.y <= 0)
            {
                PurifyAndSetState(ref ctx, StateType.KnockFalling);
                Broadcast(ref ctx, StateType.KnockFalling);
                return;
            }

        }

        // End Of Class
    }

    // End Of Name Space
}


