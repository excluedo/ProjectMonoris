using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;


namespace MonorisEngine.Logic.EnemyAI.Searching
{
    //
    // サーチはステートとして完成させて、このクラスは不要かもしれない！？
    //

    public class EnemyAI_SearchingLogic : IAI_Searching
    {
        EnemyAISetting pref;

        int currentPhase;

        // コンストラクタ
        public EnemyAI_SearchingLogic(ref CharacterContext ctx)
        {
            if (ctx.MyAIBehavior.enemyPhases.Length > 0)
                pref = ctx.MyAIBehavior.enemyPhases[0].aiSetting;
        }


        public void AmbientRoutine(ref CharacterContext ctx)
        {


        }


    }

}
