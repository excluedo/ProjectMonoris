using UnityEngine;using System.Collections.Generic;using Sirenix.OdinInspector;
using MonorisEngine.Core;

namespace MonorisEngine.Defines
{
    [CreateAssetMenu(fileName = "AilmentSetting", menuName = "MonorisEngine/Ailment Setting")]
    public class AilmentDataSO : ScriptableObject
    {
        public int id;
        public string ailmentName;
        public Sprite icon;
        [TextArea(2, 8)]
        public string summary;

        public List<AilmentEffectSetting> ailmentSettingList = new();
        public OverlapType overlapType = OverlapType.Ignore;

        // End Of Class
    }

    public enum OverlapType
    {
        Extend, Duplicate, Reset, Ignore
    }


    [System.Serializable]
    public struct AilmentEffectSetting
    {
        public List<AilmentEffectSet> effectSettingList; // 適用される効果のリスト
        public List<AilmentConditionSet> conditionSettingList; // こちらは条件のリスト
        public MatchMode conditionMatchMode; // 条件のリストが１つ満たされれば適用か、全部満たされなければ適用しないか決める

        public void Default()
        {
            effectSettingList?.Clear();
            conditionSettingList.Clear();
            conditionMatchMode = MatchMode.Any;
        }
    }

    [System.Serializable]
    public struct AilmentEffectSet
    {
        public AilmentEffectType effectType;
        public StatusShiftNotify statusShiftNotify;
        public GaugeShiftNotify gaugeShiftNotify;
        public bool isMultiple;
        public float floatNumber;
        public List<ActionType> actionTypeList;
        public int integerNumber;
        public StateType stateType;
        public void Default()
        {
            effectType = AilmentEffectType.None;
            isMultiple = true;
            floatNumber = 0f;
            actionTypeList?.Clear();
            integerNumber = 0;
            stateType = StateType.None;
        }
    }

    [System.Serializable]
    public struct AilmentConditionSet
    {
        public ActionType triggerAction;
        public AilmentConditionType conditionType;
        public int integerNumber;
        public float floatNumber;
        public CompareMode compareMode;
        public AilmentEffectiveTiming timing;
        public GaugeThresholdSet gaugeThresholdSet;
        public StatusThresholdSet statusThresholdSet;

        public void Default()
        {
            triggerAction = ActionType.None;
            conditionType = AilmentConditionType.Unconditional;
            integerNumber = 0;
            floatNumber = 0f;
            compareMode = CompareMode.Equal;
            timing = AilmentEffectiveTiming.InstantOnlyOnce;
            gaugeThresholdSet.Default();
            statusThresholdSet.Default();
        }
    }

    [System.Serializable]
    public struct GaugeThresholdSet
    {
        public GaugeType gauge;
        public float thresholdPercentage;

        public void Default()
        {
            gauge = GaugeType.None;
            thresholdPercentage = 0f;
        }
    }

    [System.Serializable]
    public struct StatusThresholdSet
    {
        public StatusType status;
        public int threshold;

        public void Default()
        {
            status = StatusType.None;
            threshold = 0;
        }
    }

    public enum MatchMode
    {
        All, Any
    }

    public enum CompareMode
    {
        Over,  // (>) より大きい
        Equal, // (=) 同じ
        Under // (<) より小さい
    }


    public enum AilmentEffectType
    {
        None, // 未設定
        RemoveSelf, // 状態異常終了
        GaugeShift, // 各種ゲージ変動
        StatusShift, // ステータス変動
        DamageTaken, // 被ダメ増加
        DamageDealt, // 与ダメ増加
        AilmentGaugeShift, // 状態異常ゲージ変動
        DisableAction, // 特定アクションの禁止
        GravityShift, // 重力変動
        InstantDeath, // 即死
        AttackStartupDelay, // 攻擊発生フレーム遅延
        MoveSpeedShift, // 移動速度変動
        Slow, // 無処理フレームの挿入・移動速度低下
        ForceStateTransition, // 専用ステートへ強制遷移
    }

    public enum AilmentEffectiveTrigger
    {
        // ＊＊ActionType に変更しました。
        //None,
        //Move,
        //Attack,
        //Smash,
        //ChargeMax,
        //ChargedAttack,
        //Special,
        //Guard,
        //Scope,
        //Shoot,
        //Dodge,
        //Dash,
        //Refresh,
        //Landing,
        //AnyAction,
    }

    

    public enum AilmentConditionType
    {
        Unconditional, // 無条件
        ElapsedFrames, // 時間経過で
        ActionCount, // 対象アクションを N 回行った
        ActionContinuousFrames, // 対象アクションを連続で N フレーム続けた
        ActionTotalFrames, // 対象アクションを累計で N フレーム行った
        DistanceMove, // 一定距離移動した
        TakeDamage, // 被弾した
        //TakeAttributeDamage, // 属性攻撃を受けた
        StatusThreshold, // ステータスが一定値より上／同じ／下
        GaugeThreshold, // HPやスタミナが一定値より上／同じ／下
        IsGrounded, // 接地中
        IsAirborne, // 空中
    }

    public enum AilmentEffectiveTiming
    {
        InstantOnlyOnce, // 条件を満たした瞬間に１回だけ
        PerFrame, // 条件を満たしている間 N フレームごとにずっと
        OnTriggerAction, // 対象アクションが起きた瞬間ごとに毎回
    }


    // End Of Name Space
}