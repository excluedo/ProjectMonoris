using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;


namespace MonorisEngine.Logic.EnemyAI.Decision.Idling
{
    public class IdlingLogic : IAI_Idling
    {
        EnemyAISetting pref;

        int currentPhase;

        // コンストラクタ
        public IdlingLogic(ref CharacterContext ctx)
        {
            if (ctx.MyAIBehavior.enemyPhases.Length > 0)
                pref = ctx.MyAIBehavior.enemyPhases[0].aiSetting;
        }


        public void AmbientRoutine(ref CharacterContext ctx)
        {


        }


    }

}
