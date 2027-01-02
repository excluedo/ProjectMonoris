using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;


namespace MonorisEngine.Logic.EnemyAI
{
    public class EnemyAI_BrakingOnCliff : IAI_BrakingOnCliff
    {

        EnemyAISetting pref;


        // コンストラクタ
        public EnemyAI_BrakingOnCliff(ref CharacterContext ctx)
        {
            if (ctx.MyAIBehavior.enemyPhases.Length > 0)
               pref = ctx.MyAIBehavior.enemyPhases[0].aiSetting;
        }


        public void BrakeOnNearCliff(ref CharacterContext ctx)
        {
            if (ctx.enemyAI.isOnCliff) return; // 崖端についたら終わり

            // まず入力をやめる
            ctx.charaCtx.moveInput = Vector2.zero;

            Vector2 cliffPos = ctx.enemyAI.cliffEdgePos; // 崖のワールド座標
            Vector2 velocity = ctx.physics.currentVelocity; // 速度
            Vector2 toTarget = cliffPos - (Vector2)ctx.physics.position; // 自分から崖までのベクトル

            // ダッシュ中だったら崖から半身乗り出して止まる
            float offsetMult = ctx.state.isDashOffering ? 0.0f : 0.5f;
            cliffPos.x -= ctx.physics.localScale.x * offsetMult;
            

            float dot = Vector2.Dot(velocity.normalized, toTarget.normalized); // 速度とベクトルの内積

            dot = Mathf.Clamp01(dot); // いちおマイナスの値にならないように


            // 近づいている
            if (dot > 0.001f) // 0除算や微小ブレ回避
            {
                // 内積結果分だけ速度を引く
                ctx.Systems.Moving.PushVelocityRequest(
                    ref ctx, pref.cliffFoundBrakeMult * dot * -velocity, VelocityMode.Add);
            }
            // 通り過ぎた
            else
            {
                ctx.enemyAI.isNearCliff = false;
                ctx.enemyAI.isOnCliff = true;
                ctx.enemyAI.isBrakingOnNearCliff = false;
                ctx.Systems.Moving.PushVelocityRequest(ref ctx, 0, 0, VelocityMode.Set);

                // 崖際にピタッと沿う
                ctx.Systems.myBeer.ChangeMyPosition(cliffPos - (Vector2)ctx.physics.position);
            }
        }

        // End Of Class
    }
    // End Of NameSpace
}
