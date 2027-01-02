using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;


namespace MonorisEngine.Logic.EnemyAI.Ambient
{
    public class AI_Ambient_Linear : IAmbient_Linear
    {

        public EnemyAISetting pref;
        public AmbientMoveRoutine routine;

        // コンストラクタ
        public AI_Ambient_Linear(ref CharacterContext ctx)
        {

            if (ctx.MyAIBehavior.enemyPhases.Length > 0)
            {
                pref = ctx.MyAIBehavior.enemyPhases[0].aiSetting;
                routine = pref.ambientMoveRoutines[0];
            }
        }


        public void LinearMoveRoutine(ref CharacterContext ctx)
        {
            int direction = ctx.charaCtx.characterDirection;
            direction = direction >= 0 ? 1 : -1;

            float tilt = (0.8f * pref.enemyRank.energishMult) + 0.2f;

            ctx.charaCtx.moveInput = new Vector2(tilt * direction, 0);

        }
    }

}
