using UnityEngine;
using System.Collections.Generic;
using MonorisEngine.Core;
using MonorisEngine.Defines;

namespace MonorisEngine.Logic
{
    public class AilmentConditionEvaluator : IAilmentEvaluator
    {

        public bool Evaluate(
            ref CharacterContext ctx, AilmentConditionSet conditionSet, AilmentIdCounterSet idCounterSet)
        {
            var counterDict = idCounterSet.actionToCounterDict;

            return conditionSet.conditionType switch
            {
                AilmentConditionType.Unconditional => true,
                AilmentConditionType.ElapsedFrames => EvaluateElapsedFrames(conditionSet, counterDict),
                AilmentConditionType.ActionCount => EvaluateActionCount(conditionSet, counterDict),
                AilmentConditionType.ActionContinuousFrames =>
                    EvaluateActionContinuousFrames(conditionSet, counterDict),
                AilmentConditionType.ActionTotalFrames => EvaluateActionTotalFrames(conditionSet, counterDict),
                AilmentConditionType.DistanceMove => EvaluateDistanceMove(conditionSet, idCounterSet),
                AilmentConditionType.TakeDamage => ctx.Systems.Ailment.IsTakeDamageFrame,
                AilmentConditionType.StatusThreshold => EvaluateStatusThreshold(ref ctx, conditionSet),
                AilmentConditionType.GaugeThreshold => EvaluateGaugeThreshold(ref ctx, conditionSet),
                AilmentConditionType.IsGrounded => ctx.state.isGrounded,
                AilmentConditionType.IsAirborne => !ctx.state.isGrounded,
                _ => false
            };
        }



        // 時間経過で終了パターン
        bool EvaluateElapsedFrames(
            AilmentConditionSet condition, Dictionary<ActionType, ActionCounterSet> counterDict)
        {
            if (!counterDict.TryGetValue(ActionType.None, out var counter)) return false;

            return counter.actionContinuousFrames >= condition.integerNumber;
        }

        bool EvaluateActionCount(
            AilmentConditionSet condition, Dictionary<ActionType, ActionCounterSet> counterDict)
        {
            if (!counterDict.TryGetValue(condition.triggerAction, out var counter)) return false;
            if (counter.actionCount >= condition.integerNumber) return true;

            return false;
        }

        bool EvaluateActionContinuousFrames(
           AilmentConditionSet condition, Dictionary<ActionType, ActionCounterSet> counterDict)
        {
            if (!counterDict.TryGetValue(condition.triggerAction, out var counter)) return false;
            if (counter.actionContinuousFrames >= condition.integerNumber) return true;

            return false;
        }

        bool EvaluateActionTotalFrames(
           AilmentConditionSet condition, Dictionary<ActionType, ActionCounterSet> counterDict)
        {
            if (!counterDict.TryGetValue(condition.triggerAction, out var counter)) return false;
            if (counter.totalActionFrames >= condition.integerNumber) return true;

            return false;
        }

        bool EvaluateDistanceMove(AilmentConditionSet condition, AilmentIdCounterSet counterSet)
        {
            if (counterSet.moveDistance >= condition.floatNumber) return true;

            return false;
        }

        bool EvaluateStatusThreshold(ref CharacterContext ctx, AilmentConditionSet set)
        {
            float threshold = set.statusThresholdSet.threshold;

            switch(set.statusThresholdSet.status)
            {
                case StatusType.None:
                    return false;

                case StatusType.STR:
                    if (set.compareMode == CompareMode.Equal) return ctx.MyStats.baseParam.STR == threshold;
                    if (set.compareMode == CompareMode.Over) return ctx.MyStats.baseParam.STR > threshold;
                    if (set.compareMode == CompareMode.Under) return ctx.MyStats.baseParam.STR < threshold;
                    return false;

                case StatusType.DEX:
                    if (set.compareMode == CompareMode.Equal) return ctx.MyStats.baseParam.DEX == threshold;
                    if (set.compareMode == CompareMode.Over) return ctx.MyStats.baseParam.DEX > threshold;
                    if (set.compareMode == CompareMode.Under) return ctx.MyStats.baseParam.DEX < threshold;
                    return false;

                case StatusType.INT:
                    if (set.compareMode == CompareMode.Equal) return ctx.MyStats.baseParam.INT == threshold;
                    if (set.compareMode == CompareMode.Over) return ctx.MyStats.baseParam.INT > threshold;
                    if (set.compareMode == CompareMode.Under) return ctx.MyStats.baseParam.INT < threshold;
                    return false;

                case StatusType.VIT:
                    if (set.compareMode == CompareMode.Equal) return ctx.MyStats.baseParam.VIT == threshold;
                    if (set.compareMode == CompareMode.Over) return ctx.MyStats.baseParam.VIT > threshold;
                    if (set.compareMode == CompareMode.Under) return ctx.MyStats.baseParam.VIT < threshold;
                    return false;

                case StatusType.LUK:
                    if (set.compareMode == CompareMode.Equal) return ctx.MyStats.baseParam.LUK == threshold;
                    if (set.compareMode == CompareMode.Over) return ctx.MyStats.baseParam.LUK > threshold;
                    if (set.compareMode == CompareMode.Under) return ctx.MyStats.baseParam.LUK < threshold;
                    return false;

            }

            return false;
        }

        bool EvaluateGaugeThreshold(ref CharacterContext ctx, AilmentConditionSet set)
        {
            var param = ctx.MyStats.baseParam;
            float threshold = set.gaugeThresholdSet.thresholdPercentage;
            float percentage;

            switch (set.gaugeThresholdSet.gauge)
            {
                case GaugeType.None:
                    return false;

                case GaugeType.HP:
                    percentage = ctx.stateOfLive.currentHealth / Mathf.Max(1f, param.maxHP);
                    if (set.compareMode == CompareMode.Equal) return false;
                    if (set.compareMode == CompareMode.Over) return threshold < percentage; 
                    if (set.compareMode == CompareMode.Under) return threshold > percentage; 
                    return false;

                case GaugeType.Stamina:
                    percentage = ctx.stateOfLive.currentStamina / Mathf.Max(1f, param.maxStamina);
                    if (set.compareMode == CompareMode.Equal) return false;
                    if (set.compareMode == CompareMode.Over) return threshold < percentage;
                    if (set.compareMode == CompareMode.Under) return threshold > percentage;
                    return false;

                case GaugeType.Special:
                    percentage = ctx.stateOfLive.currentSpecialGauge / Mathf.Max(1f, param.maxSpecialGauge);
                    if (set.compareMode == CompareMode.Equal) return false;
                    if (set.compareMode == CompareMode.Over) return threshold < percentage;
                    if (set.compareMode == CompareMode.Under) return threshold > percentage;
                    return false;

                case GaugeType.Guard:
                    percentage = ctx.stateOfLive.currentGuardGauge / Mathf.Max(1f, param.maxGuardGauge);
                    if (set.compareMode == CompareMode.Equal) return false;
                    if (set.compareMode == CompareMode.Over) return threshold < percentage;
                    if (set.compareMode == CompareMode.Under) return threshold > percentage;
                    return false;

                case GaugeType.Break:
                    float maxBreakGauge = param.maxHP * param.brokenEnterHPMult;
                    percentage = ctx.stateOfLive.currentBreakGauge / Mathf.Max(1f, maxBreakGauge);
                    if (set.compareMode == CompareMode.Equal) return false;
                    if (set.compareMode == CompareMode.Over) return threshold < percentage;
                    if (set.compareMode == CompareMode.Under) return threshold > percentage;
                    return false;

                case GaugeType.Anger:
                    percentage = ctx.stateOfLive.currentAngerGauge / Mathf.Max(1f, param.maxAngerGauge);
                    if (set.compareMode == CompareMode.Equal) return false;
                    if (set.compareMode == CompareMode.Over) return threshold < percentage;
                    if (set.compareMode == CompareMode.Under) return threshold > percentage;
                    return false;
            }

            return false;
        }

            // End Of Class
        }

    // End Of Name Space
}