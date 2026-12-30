using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;


namespace MonorisEngine.Logic.EnemyAI.Ambient
{
    public class AI_Ambient_Random : IAmbient_Random
    {

        public EnemyAISetting pref;
        public AmbientMoveRoutine routine;


        public AI_Ambient_Random(ref CharacterContext ctx)
        {
            if (ctx.MyAIBehavior.enemyPhases.Length > 0)
            {
                pref = ctx.MyAIBehavior.enemyPhases[0].aiSetting;

                if (pref.ambientMoveRoutines.Length > 0)
                    routine = pref.ambientMoveRoutines[0];
            }
        }
    }

}
