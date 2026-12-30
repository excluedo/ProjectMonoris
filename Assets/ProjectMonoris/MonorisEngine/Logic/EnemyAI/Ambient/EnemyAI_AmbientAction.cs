using UnityEngine;using MonorisEngine.Core;using MonorisEngine.Defines;


namespace MonorisEngine.Logic.EnemyAI.Ambient
{
    public class EnemyAI_AmbientAction : IAI_Ambient
    {
        public EnemyAISetting setting;
        public AmbientMoveRoutine routine;
        public TransitionTriggerSet[] triggers;
        AmbientMoveType moveType;

        // interface
        readonly IAmbient_Idle ambientIdle;
        readonly IAmbient_Linear ambientLinear;
        readonly IAmbient_Patrol ambientPatrol;
        readonly IAmbient_Random ambientRandom;
        readonly IAmbient_ReturnHome ambientReturn;
        readonly IAmbient_Sentry ambientSentry;
        readonly IAmbient_Sleep ambientSleep;

        int currentRoutine;
        //float threshold;
        bool isInitialized; // 初期化用


        // コンストラクタ
        public EnemyAI_AmbientAction(ref CharacterContext ctx)
        {
            ctx.enemyAI.frameCounter = 0;
            ctx.enemyAI.actionCounter = 0;
            currentRoutine = 0;

            //threshold = 0;
            //time = 0; health = 0; stamina = 0; distToTarget = 0; distToHome = 0;
            //angryLevel = 0; waitCount = 0; random = 0; findCliff = 0; StopCliff = 0;
            //reverse = 0;

            isInitialized = false;

            if (ctx.MyAIBehavior.enemyPhases.Length > 0)
                setting = ctx.MyAIBehavior.enemyPhases[0].aiSetting;


            // interface
            ambientIdle = new AI_Ambient_Idle();
            ambientLinear = new AI_Ambient_Linear(ref ctx);
            ambientPatrol = new AI_Ambient_Patrol(ref ctx);
            ambientRandom = new AI_Ambient_Random(ref ctx);
            ambientReturn = new AI_Ambient_ReturnHome(ref ctx);
            ambientSentry = new AI_Ambient_Sentry(ref ctx);
            ambientSleep = new AI_Ambient_Sleep(ref ctx);
        }



        // プロパティ
        public IAmbient_Idle Idle => ambientIdle;
        public IAmbient_Linear Linear => ambientLinear;
        public IAmbient_Patrol Patrol => ambientPatrol;
        public IAmbient_Random Random => ambientRandom;
        public IAmbient_ReturnHome Return => ambientReturn;
        public IAmbient_Sentry Sentry => ambientSentry;
        public IAmbient_Sleep Sleep => ambientSleep;

        public AmbientMoveRoutine Routine => routine;



        public void AmbientRoutine(ref CharacterContext ctx)
        {
            // 初期化
            if (!isInitialized)
            {
                SetupCurrentRoutine(ref ctx);
                isInitialized = true;
            }


            // 崖際のズザー状態
            if (ctx.enemyAI.isBrakingOnNearCliff)
            {
                ctx.AISystems.BrakeOnCliff.BrakeOnNearCliff(ref ctx);
                return;
            }


            // ムーブ実行
            switch (moveType)
            {
                case AmbientMoveType.Linear:
                    ctx.enemyAI.currentAmbientType = AmbientMoveType.Linear;
                    ambientLinear.LinearMoveRoutine(ref ctx);
                    break;
                case AmbientMoveType.Random:
                    ctx.enemyAI.currentAmbientType = AmbientMoveType.Random;
                    break;
                case AmbientMoveType.Patrol:
                    ctx.enemyAI.currentAmbientType = AmbientMoveType.Patrol;
                    break;
                case AmbientMoveType.Sentry:
                    ctx.enemyAI.currentAmbientType = AmbientMoveType.Sentry;
                    break;
                case AmbientMoveType.Idle:
                    ctx.enemyAI.currentAmbientType = AmbientMoveType.Idle;
                    break;
                case AmbientMoveType.Sleep:
                    ctx.enemyAI.currentAmbientType = AmbientMoveType.Sleep;
                    break;
                case AmbientMoveType.ReturnHome:
                    ctx.enemyAI.currentAmbientType = AmbientMoveType.ReturnHome;
                    break;
                case AmbientMoveType.JumpToNextGround:
                    ctx.enemyAI.currentAmbientType = AmbientMoveType.JumpToNextGround;
                    break;
                case AmbientMoveType.Reverse:
                    ctx.enemyAI.currentAmbientType = AmbientMoveType.Reverse;
                    // 方向転換はEndOfCurrentRoutineで行います
                    break;

            }


            CharacterStatsSO stats = ctx.MyStats;

            // フレームをカウント
            ctx.enemyAI.frameCounter++;

            // 終了判断
            if (ctx.AISystems.ActionTransition.IsActionTransition(ref ctx, routine) == true)
                    EndOfCurrentRoutine(ref ctx);
                
        }



        //bool IsTriggerActivated(ref AssamTea ctx, TransitionTriggerSet set)
        //{
        //    // 条件ランダムの場合の遷移判断
        //    bool canTransition = false;
        //    if (set.trigger == TransitionTrigger.Random)
        //    {
        //        if (counter > set.threshold)
        //        {
        //            // 20％の確率で遷移
        //            if (UnityEngine.Random.value < 0.2f)
        //            {
        //                canTransition = true;
        //            }
        //        }
        //    }

        //    if (set.trigger == TransitionTrigger.StopCliff)
        //    {
        //        if (set.threshold == 1 && ctx.enemyAI.isNearCliff)
        //            ctx.enemyAI.isBrakingOnNearCliff = true;
        //    }

        //    return set.trigger switch
        //    {
        //        TransitionTrigger.Time => counter >= set.threshold,
        //        TransitionTrigger.Health => ctx.Systems.Health.GetCurrentHealth 
        //                                            <= ctx.MyStats.baseParam.maxHP * set.threshold,
        //        TransitionTrigger.Stamina => ctx.stateOfLive.currentStamina 
        //                                            >= ctx.MyStats.baseParam.maxStamina * set.threshold,
        //        TransitionTrigger.DistanceToTarget => ctx.enemyAI.sqrDistanceToTarget >= set.threshold * set.threshold,
        //        TransitionTrigger.DistanceToHome => ctx.enemyAI.sqrDistanceToHome >= set.threshold * set.threshold,
        //        TransitionTrigger.AngryLevel => ctx.MyStats.baseParam.endurance
        //                                            <= ctx.stateOfLive.angerGauge * set.threshold,
        //        TransitionTrigger.WaitCount => moveCounter >= set.threshold,
        //        TransitionTrigger.Random => canTransition,
        //        TransitionTrigger.FindCliff => ctx.enemyAI.isNearCliff,
        //        TransitionTrigger.StopCliff => ctx.enemyAI.isBrakingOnNearCliff,
                
        //        _ => false
        //    };
        //}



        void SetupCurrentRoutine(ref CharacterContext ctx)
        {
            routine = setting.ambientMoveRoutines[currentRoutine];
            moveType = routine.moveType;
            triggers = routine.triggers;

            ctx.enemyAI.frameCounter = 0;
            ctx.enemyAI.actionCounter = 0;
        }


        // 今のルーティンを終わらせて次のルーティンに移る
        void EndOfCurrentRoutine(ref CharacterContext ctx)
        {
            // モジュロ演算（Lengthを超えたら0に戻る）
            currentRoutine = (currentRoutine + 1) % setting.ambientMoveRoutines.Length;

            // 次のルーティンをセット
            SetupCurrentRoutine(ref ctx);
        }


    }


}



