using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;


namespace MonorisEngine.Physics
{

    public class HandleGravity : IGravity
    {
        readonly CharacterStatsSO _stats;


        // コンストラクタ
        public HandleGravity()
        {
            //_stats = stats;
        }


        /// <summary>
        /// GravityRequestQueueの中から、絶対値の最も大きな値を採用する。
        /// </summary>
        /// <returns>Queueの中身が何もなければ false</returns>
        public bool ApplyGravityRequest(ref CharacterContext ctx)
        {

            float finalGravity = 0;

            if (ctx.physics.gravityRequestQueue.Count != 0)
            {
                //hasRequest = true;

                while (ctx.physics.gravityRequestQueue.Count > 0)
                {
                    float request = ctx.physics.gravityRequestQueue.Dequeue();

                    if (Mathf.Abs(finalGravity) < Mathf.Abs(request)) finalGravity = request;
                }

            }
            else
            {
                return false;
            }

            ctx.physics.currentGravity = finalGravity;
          
            return true;

        }


        // 通常重力適用。
        public void ApplyCollectGravity(ref CharacterContext ctx)
        {
            var pref = ctx.MyStats.gravityPref;

            // Y軸速度の値によって重力を変更する。
            if (ctx.state.isGrounded)
            {
                //// Idleステートなら坂道で滑っていかないように重力と速度を消す
                //if (ctx.state.isIdling && !ctx.frameCtx.isTiltStick && !ctx.actionCtx.isJumpOffering)
                //{
                //    ctx.physics.currentGravity = 0;
                //    ctx.physics.currentVelocity = Vector2.zero;
                //    return;
                //}

                ctx.physics.currentGravity = pref.OriginalGravity;
            }

            // 上昇中重力
            else if (ctx.physics.currentVelocity.y > 0) ctx.physics.currentGravity = pref.risingGravity;
            // 下降中重力
            else ctx.physics.currentGravity = pref.fallingGravity;

        }



        public void PushGravityRequest(ref CharacterContext ctx, float g)
        {
            ctx.physics.gravityRequestQueue.Enqueue(g);
        }

    }


}



