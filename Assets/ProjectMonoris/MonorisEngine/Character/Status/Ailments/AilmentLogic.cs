using UnityEngine;
using System;
using System.Linq;
using System.Collections.Generic;
using MonorisEngine.Directors;
using MonorisEngine.Core;
using MonorisEngine.Defines;


namespace MonorisEngine.Logic
{
    public class AilmentLogic : IAilment
    {
        readonly IAilmentEvaluator evaluator; // 条件評価クラス
        readonly IAilmentExecutor executor; // 執行クラス
        readonly List<AilmentIdCounterSet> ailmentSlotPool = new();
        readonly Dictionary<int, AilmentSetList> ailmentIdToSetListDict = new();
        bool isTakeDamageFrame;
        bool isGrounded;
        public bool IsTakeDamageFrame => isTakeDamageFrame;


        // コンストラクタ
        public AilmentLogic(ref CharacterContext ctx)
        {
            // サブスク登録
            ctx.Systems.Broadcaster.OnActionEnter += ApplyActionEnter;
            ctx.Systems.Broadcaster.OnActionFinalized += ApplyActionFinalize;
            ctx.Systems.Broadcaster.OnDamaged += OnDamaged;
            ctx.Systems.Broadcaster.OnHappyDelete += OnHappyDelete;

            // 全状態異常データを辞書に詰め込んじゃいます
            foreach (var ailment in GameDirector.Instance.ailmentCatalog.ailmentList)
            {
                AilmentSetList setList = new AilmentSetList
                {
                    ailmentSettingList = ailment.ailmentSettingList,
                    overlapType = ailment.overlapType,
                };

                ailmentIdToSetListDict.Add(ailment.id, setList);
            }

            evaluator = new AilmentConditionEvaluator();
            executor = new AilmentEffectExecutor();
        }


        public void AilmentInitialization(ref CharacterContext ctx, int ailmentId)
        {
            if (!ailmentIdToSetListDict.TryGetValue(ailmentId, out var setList))
            {
                Debug.LogWarning($"{ctx.myName}: AilmentLogic: 存在しない状態異常IDの為処理を中断します。");
                return;
            }

            bool isCreated = CheckIsAlreadyActive(ailmentId);
            if (isCreated) return;

            // 未使用のリストがあれば再利用
            foreach (var set in ailmentSlotPool)
            {
                if (set.isActive) continue; // 使用中のリストなら抜ける

                RecycleAilmentCounterSet(ref ctx, set, ailmentId);
                isCreated = true;
                break;
            }

            // 未使用リスト０なら新たに作成
            if (!isCreated)
            {
                AilmentIdCounterSet set = new();
                BuildNewAilmentCounterSet(ref ctx, set, ailmentId);
                ailmentSlotPool.Add(set);
            }

            isGrounded = ctx.state.isGrounded;
            if (isGrounded) ctx.Systems.Broadcaster.BroadcastActionEnter(ref ctx, ActionType.IsGrounded);
            else ctx.Systems.Broadcaster.BroadcastActionEnter(ref ctx, ActionType.IsAirborne);
        }

        bool CheckIsAlreadyActive (int ailmentId)
        {
            foreach (var counter in ailmentSlotPool)
            {
                if (counter.isActive && counter.ailmentId == ailmentId)
                {
                    if (ailmentIdToSetListDict.TryGetValue(ailmentId, out var set))
                    {
                        switch (set.overlapType)
                        {
                            case OverlapType.Extend:
                                counter.extendCount++; 
                                return true;

                            case OverlapType.Duplicate: 
                                return false;

                            case OverlapType.Reset: 
                                ResetActionCounters(counter.actionToCounterDict);
                                counter.extendCount = 0;
                                return true;

                            case OverlapType.Ignore: 
                                return true;
                        }
                    }
                }
            }

            return false;
        }

        void ResetActionCounters (Dictionary<ActionType, ActionCounterSet> actionDict)
        {
            foreach (var counter in actionDict.Values)
            {
                counter.Default();
            }

            // 経過時間計測用タイマーだけは isWorking にしておく
            if (actionDict.TryGetValue(ActionType.None, out var hoge))
            {
                hoge.isWorking = true;
            }
        }

        void BuildNewAilmentCounterSet (ref CharacterContext ctx, AilmentIdCounterSet set, int ailmentId)
        {
            set.isActive = true;
            set.ailmentId = ailmentId;
            set.moveDistance = 0f;
            set.previousPosition = ctx.physics.position;

            // 全アクションを辞書のキーに登録
            Dictionary<ActionType, ActionCounterSet> counterDict
                = Enum.GetValues(typeof(ActionType))
                .Cast<ActionType>()
                .ToDictionary(type => type, type => new ActionCounterSet());

            set.actionToCounterDict = counterDict;

            // ActionType の None は状態異常の時間計測用に使っちゃいます
            if (!counterDict.TryGetValue(ActionType.None, out var counter)) return;
            counter.isWorking = true;

        }

        void RecycleAilmentCounterSet(ref CharacterContext ctx, AilmentIdCounterSet set, int ailmentId)
        {
            set.Default();
            set.isActive = true;
            set.ailmentId = ailmentId;
            set.moveDistance = 0f;
            set.previousPosition = ctx.physics.position;

            // 経過時間計測用タイマーだけは isWorking にしておく
            if (set.actionToCounterDict.TryGetValue(ActionType.None, out var counter))
            {
                counter.isWorking = true;
            }
        }




        void ApplyActionFinalize(ref CharacterContext ctx, ActionType type)
        {
            foreach (var set in ailmentSlotPool)
            {
                if (!set.isActive) continue;

                if (set.actionToCounterDict.TryGetValue(type, out var counter))
                {
                    counter.isWorking = false;
                    counter.actionContinuousFrames = 0;
                }
            }
        }

        void ApplyActionEnter(ref CharacterContext ctx, ActionType type)
        {
            foreach (var set in ailmentSlotPool)
            {
                if (!set.isActive) continue;

                if (set.actionToCounterDict.TryGetValue(type, out var counter))
                {
                    counter.isWorking = true;
                    counter.actionCount++;
                }
            }
        }

        void OnDamaged(ref CharacterContext ctx, ref DamagedNotification notify)
        {
            // １フレーム限りのダメージ通知
            isTakeDamageFrame = true;
        }




        public void TickAilment(ref CharacterContext ctx)
        {
            // 接地空中カウンターの運用
            if (isGrounded != ctx.state.isGrounded)
            {
                isGrounded = !isGrounded;
                if (isGrounded)
                {
                    ctx.Systems.Broadcaster.BroadcastActionEnter(ref ctx, ActionType.IsGrounded);
                    ctx.Systems.Broadcaster.BroadcastActionFinalize(ref ctx, ActionType.IsAirborne);
                }
                else
                {
                    ctx.Systems.Broadcaster.BroadcastActionEnter(ref ctx, ActionType.IsAirborne);
                    ctx.Systems.Broadcaster.BroadcastActionFinalize(ref ctx, ActionType.IsGrounded);
                }
            }


            foreach (var set in ailmentSlotPool)
            {
                if (!set.isActive) continue; // 未使用のリストだったら次へ

                set.moveDistance += MathF.Abs(ctx.physics.position.x - set.previousPosition.x);
                set.previousPosition = ctx.physics.position;

                // 実行中アクションのカウンターを１フレーム進める
                foreach (var counter in set.actionToCounterDict.Values)
                {
                    if (counter.isWorking)
                    {
                        counter.actionContinuousFrames++;
                        counter.totalActionFrames++;
                    }
                }

                // ＊＊以下評価処理
                if (!ailmentIdToSetListDict.TryGetValue(set.ailmentId, out var setList))
                {
                    set.Default();
                    continue;
                }

                if (setList.ailmentSettingList.Count == 0) continue; // リストが空なら次へ

                foreach (var setting in setList.ailmentSettingList)
                {

                    if (setting.conditionSettingList.Count == 0) continue; // 条件未作成なら飛ばす

                    bool isTriggerFrame = false;
                    int clearCount = 0;

                    foreach (var condition in setting.conditionSettingList)
                    {
                        // 条件を評価
                        bool isClearCondition = evaluator.Evaluate(ref ctx, condition, set);

                        if (isClearCondition)
                        {
                            if (setting.conditionMatchMode == MatchMode.All)
                            {
                                clearCount++;
                            }
                            else if (setting.conditionMatchMode == MatchMode.Any)
                            {
                                isTriggerFrame = true;
                                break;
                            }
                        }
                        else if (setting.conditionMatchMode == MatchMode.All)
                        {
                            break;
                        }
                    }

                    if (setting.conditionMatchMode == MatchMode.All 
                        && clearCount >= setting.conditionSettingList.Count)
                    {
                        isTriggerFrame = true;
                    }

                    if (isTriggerFrame)
                    {
                        // ＊＊執行処理
                        foreach (var effectSetting in setting.effectSettingList)
                        {
                            int modifierKey 
                                = executor.Execute(ref ctx, effectSetting, set.ailmentId, set.ailmentModifierKey);
                            set.ailmentModifierKey = modifierKey;
                        }

                     
                    }

                }

            }




            isTakeDamageFrame = false;
        }


        void OnHappyDelete(ref CharacterContext ctx)
        {
            ctx.Systems.Broadcaster.OnActionEnter -= ApplyActionEnter;
            ctx.Systems.Broadcaster.OnActionFinalized -= ApplyActionFinalize;
            ctx.Systems.Broadcaster.OnDamaged -= OnDamaged;
            ctx.Systems.Broadcaster.OnHappyDelete -= OnHappyDelete;
        }

        // End Of Class
    }



    public class AilmentIdCounterSet
    {
        public bool isActive;
        public int ailmentId;
        public int ailmentModifierKey;
        public int extendCount;
        public float moveDistance;
        public Vector2 previousPosition;
        public Dictionary<ActionType, ActionCounterSet> actionToCounterDict;

        public void Default()
        {
            isActive = false;
            ailmentId = 0;
            ailmentModifierKey = 0;
            extendCount = 0;
            foreach (var counter in actionToCounterDict.Values)
            {
                counter.Default();
            }
        }
    }


    public class AilmentSetList
    {
        public List<AilmentEffectSetting> ailmentSettingList;
        public OverlapType overlapType;
    }

    public class ActionCounterSet
    {
        public bool isWorking;
        public int actionCount;
        public int actionContinuousFrames;
        public int totalActionFrames;

        public void Default()
        {
            isWorking = false;
            actionCount = 0;
            actionContinuousFrames = 0;
            totalActionFrames = 0;
        }
    }


    // End Of Name Space
}