using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;
using MonorisEngine.Logic.EnemyAI.Decision.Founded;


namespace MonorisEngine.Logic.EnemyAI.Decision
{
    public class FoundedDecision : IAI_Founded
    {
        EnemyAISetting setting;
        FoundedActionRoutine routine;
        TransitionTriggerSet[] triggers;
        FoundedActionType actionType;

        // interface
        protected IFounded_AdoringFollow adoringFollow;
        protected IFounded_AlertOthers alertOthers;
        protected IFounded_Chase chase;
        protected IFounded_CircleOrbit circleOrbit;
        protected IFounded_DashChase dashChase;
        protected IFounded_EscapeToHighGround escapeToHightGround;
        protected IFounded_Flee flee;
        protected IFounded_Intimidate intimidate;
        protected IFounded_KeepDinstance keepDistance;
        protected IFounded_MikiriStance mikiriStance;
        protected IFounded_PlayDead playDead;
        protected IFounded_RocketRam rocketRam;
        protected IFounded_TrapPlacement trapPlacement;


        int currentRoutine;
        bool hasInitialized;

        // コンストラクタ
        public FoundedDecision(ref CharacterContext ctx)
        {
            if (ctx.MyAIBehavior.enemyPhases.Length > 0)
                setting = ctx.MyAIBehavior.enemyPhases[0].aiSetting;

            hasInitialized = false;

            // interface
            adoringFollow = new AdoringFollow();
            alertOthers = new AlertOthers();
            chase = new Chase();
            circleOrbit = new CircleOrbit();
            dashChase = new DashChase();
            escapeToHightGround = new EscapeToHighGround();
            flee = new Flee();
            intimidate = new Intimidate();
            keepDistance = new KeepDistance();
            //mikiriStance = new AI_Founded_MikiriStance();
            playDead = new PlayDead();
            rocketRam = new RocketRam();
            trapPlacement = new TrapPlacement();
        }

        // プロパティ
        public IFounded_AdoringFollow AdoringFollow => adoringFollow;
        public IFounded_AlertOthers AlertOthers => alertOthers;
        public IFounded_Chase Chase => chase;
        public IFounded_CircleOrbit CircleOrbit => circleOrbit;
        public IFounded_DashChase DashChase => dashChase;
        public IFounded_EscapeToHighGround EscapeToHighGround => escapeToHightGround;
        public IFounded_Flee Flee => flee;
        public IFounded_Intimidate Intimidate => intimidate;
        public IFounded_KeepDinstance KeepDistance => keepDistance;
        public IFounded_MikiriStance MikiriStance => mikiriStance;
        public IFounded_PlayDead PlayDead => playDead;
        public IFounded_RocketRam RocketRam => rocketRam;
        public IFounded_TrapPlacement TrapPlacement => trapPlacement;


        public void FoundedActionRoutine(ref CharacterContext ctx)
        {
            if (!hasInitialized)
            {
                SetupCurrentRoutine(ref ctx);
                hasInitialized = true;
            }





            // アクション終了判断



        }


        void SetupCurrentRoutine(ref CharacterContext ctx)
        {
            routine = setting.foundedActionRoutines[currentRoutine];
            actionType = routine.ActionType;
            triggers = routine.Triggers;

            ctx.enemyAI.frameCounter = 0;
            ctx.enemyAI.actionCounter = 0;
        }

    }

}
