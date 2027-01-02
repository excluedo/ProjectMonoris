using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;


namespace MonorisEngine.Logic.EnemyAI
{

    public class EnemyAI_IsActionTransitionLogic : IAI_ActionTransition
    {

        // コンストラクタ
        public EnemyAI_IsActionTransitionLogic()
        {

        }



        public bool IsActionTransition(ref CharacterContext ctx, AmbientMoveRoutine routine)
        {
            // 終了判断
            foreach (var triggerSet in routine.triggers)
            {
                if (IsTriggerActivated(ref ctx, triggerSet))
                {
                    // Trueでアクション終了
                    return (IsEndOfCurrentRoutine(ref ctx, routine, triggerSet));
                }
            }

            // アクション続行
            return false;
        }

        //public bool IsActionTransition(ref AssamTea ctx, FoundedActionRoutine routine)
        //{
        //    // 終了判断
        //    foreach (var triggerSet in routine.Triggers)
        //    {
        //        if (IsTriggerActivated(ref ctx, triggerSet))
        //        {
        //            // Trueでアクション終了
        //            return (IsEndOfCurrentRoutine(ref ctx, routine, triggerSet));
        //        }
        //    }

        //    // アクション続行
        //    return false;
        //}


        bool IsTriggerActivated(ref CharacterContext ctx, TransitionTriggerSet set)
        {
            // 条件ランダムの場合の遷移判断
            bool canTransition = false;
            if (set.trigger == TransitionTrigger.Random)
            {
                if (ctx.enemyAI.frameCounter > set.threshold)
                {
                    // 20％の確率で遷移
                    if (UnityEngine.Random.value < 0.2f)
                    {
                        canTransition = true;
                    }
                }
            }

            if (set.trigger == TransitionTrigger.StopCliff)
            {
                if (set.threshold == 1 && ctx.enemyAI.isNearCliff)
                    ctx.enemyAI.isBrakingOnNearCliff = true;
            }

            return set.trigger switch
            {
                TransitionTrigger.Time => ctx.enemyAI.frameCounter >= set.threshold,
                TransitionTrigger.Health => ctx.stateOfLive.currentHealth
                                                    <= ctx.MyStats.baseParam.maxHP * set.threshold,
                TransitionTrigger.Stamina => ctx.stateOfLive.currentStamina
                                                    >= ctx.MyStats.baseParam.maxStamina * set.threshold,
                TransitionTrigger.DistanceToTarget => ctx.enemyAI.sqrDistanceToTarget >= set.threshold * set.threshold,
                TransitionTrigger.DistanceToHome => ctx.enemyAI.sqrDistanceToHome >= set.threshold * set.threshold,
                TransitionTrigger.AngryLevel => ctx.MyStats.baseParam.endurance
                                                    <= ctx.stateOfLive.currentAngerGauge * set.threshold,
                TransitionTrigger.WaitCount => ctx.enemyAI.actionCounter >= set.threshold,
                TransitionTrigger.Random => canTransition,
                TransitionTrigger.FindCliff => ctx.enemyAI.isNearCliff,
                TransitionTrigger.StopCliff => ctx.enemyAI.isBrakingOnNearCliff,

                _ => false
            };
        }



        bool IsEndOfCurrentRoutine(ref CharacterContext ctx, AmbientMoveRoutine routine, TransitionTriggerSet set)
        {

            // Reverseなら最後に方向転換
            if (routine.moveType == AmbientMoveType.Reverse)
            {
                // X速度があるうちにターンしちゃうと、Turningステートを誘発（さらにターン！）してしまうから速度チェック
                if (Mathf.Abs(ctx.physics.currentVelocity.x) > 0.01f) return false;
                else ctx.Systems.Moving.ReverseDirection(ref ctx);

            }

            // 崖を見つけた瞬間のフレームでもブレーキを即時実行！優秀！（次のフレームからはクラス冒頭で実行）
            if (ctx.enemyAI.isNearCliff)
            {
                ctx.AISystems.BrakeOnCliff.BrakeOnNearCliff(ref ctx);
            }

            // Trigger:WaitCount　の場合、規定数回アクションを終わらせないと次のアクションへ遷移しない
            if (set.trigger == TransitionTrigger.WaitCount)
            {
                ctx.enemyAI.actionCounter++;
                if (set.threshold > ctx.enemyAI.actionCounter)
                    return false;
            }

            return true;

        }


        // End Of Class
    }
    // End Of Name Space
}