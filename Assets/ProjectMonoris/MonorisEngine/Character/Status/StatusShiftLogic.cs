using UnityEngine;
using System.Collections.Generic;
using MonorisEngine.Core;
using MonorisEngine.Defines;

namespace MonorisEngine.Logic
{

    public class StatusShiftLogic : IStatusShifter
    {
        List<StatusShiftCommandBackup> backupList;
        Dictionary<int, StatusShiftCommandBackup> key_ToBackup_Dict; // シフト情報をバックアップする辞書
        
        public StatusShiftLogic(ref CharacterContext ctx)
        {
            key_ToBackup_Dict = new();
            backupList = new List<StatusShiftCommandBackup>();
            
            ctx.Systems.Broadcaster.OnStatusShift += StatusShift;
            ctx.Systems.Broadcaster.OnGaugeShift += GaugeShift;
            ctx.Systems.Broadcaster.OnAilmentResistMultShift += AilmentResistMultShift;
            ctx.Systems.Broadcaster.OnStatusShiftFinalized += StatusShiftFinalize;
            ctx.Systems.Broadcaster.OnDamageTaken += DamageTakenShift;
            ctx.Systems.Broadcaster.OnDamageDealt += DamageDealtShift;
            ctx.Systems.Broadcaster.OnGravityModifier += GravityModifierShift;
            ctx.Systems.Broadcaster.OnMoveSpeedModifier += MoveSpeedModifierShift;
            ctx.Systems.Broadcaster.OnHappyDelete += OnHappyDelete;
        }


        /// <summary>
        /// 各ステータス値を増減させる
        /// </summary>
        /// <param name="key">ModifierKeyIssuer.statusShiftModifierKey を利用。０で未指定（永続）</param>
        void StatusShift(ref CharacterContext ctx, StatusShiftNotify notify, int key)
        {
            var status = ctx.Systems.Parameter;

            int baseValue = status.GetStatus(notify.type);

            int shiftValue = notify.shiftType switch
            {
                StatusShiftType.Add => Mathf.RoundToInt(baseValue + notify.value),
                StatusShiftType.SetMultiple => Mathf.RoundToInt(baseValue * notify.value),
                _ => baseValue
            };

            status.SetStatus(notify.type, shiftValue);

            BackupNotify(notify, key);
           
        }


        /// <summary>
        /// 各ステータスゲージ（HP・スタミナ等）を増減させる
        /// </summary>
        /// <param name="key">ModifierKeyIssuer.statusShiftModifierKey を利用。
        /// ０で保存しない（１フレームだけの効果、又は永続）</param>
        void GaugeShift(ref CharacterContext ctx, GaugeShiftNotify notify, int key)
        {
            var status = ctx.Systems.Parameter;
            var param = ctx.MyStats.baseParam;
            
            float baseValue = status.GetGauge(notify.type); // 現在値
            bool isSetFixedValue = false;

            // 変動値を確定
            float shiftValue;
            switch (notify.shiftType)
            {
                case GaugeShiftType.Add:
                    shiftValue = notify.value;
                    break;
                case GaugeShiftType.AddCurrentMultiple:
                    shiftValue = baseValue * notify.value;
                    break;
                case GaugeShiftType.AddMaxMultiple:
                    shiftValue = status.GetMaxGaugeValue(notify.type) * notify.value;
                    break;
                case GaugeShiftType.SetCurrentMultiple:
                    shiftValue = status.GetGauge(notify.type) * notify.value;
                    isSetFixedValue = true;
                    break;
                case GaugeShiftType.SetMaxMultiple:
                    shiftValue = status.GetMaxGaugeValue(notify.type) * notify.value;
                    isSetFixedValue =  true;
                    break;
                default:
                    shiftValue = baseValue;
                    break;
            }

            // ゲージの増減の場合
            if (!notify.isShiftMaxValue)
            {
                if (isSetFixedValue)
                {
                    status.SetGauge(notify.type, Mathf.Min(status.GetMaxGaugeValue(notify.type), shiftValue));
                }
                else
                {
                    float result = 1f;
                    switch (notify.shiftMode)
                    {
                        case ShiftMode.Shift: 
                            result = baseValue + shiftValue;
                            break;
                        case ShiftMode.ShiftAndNotGain:
                            result = Mathf.Min(status.GetGauge(notify.type), baseValue + shiftValue);
                            break;
                        case ShiftMode.ShiftAndNotReduce:
                            result = Mathf.Max(status.GetGauge(notify.type), baseValue + shiftValue);
                            break;
                        default:
                            break;
                    }
                    
                    if (!notify.canHappyDelete) result = Mathf.Max(1f, result);
                    status.SetGauge(notify.type, result);
                }
                
            }
            // Maxゲージを増減する場合
            else
            {
                if (isSetFixedValue)
                {
                    status.SetMaxGaugeValue(notify.type, shiftValue);
                }
                else
                {
                    float maxValue = status.GetMaxGaugeValue(notify.type);
                    switch (notify.shiftMode)
                    {
                        case ShiftMode.Shift: 
                        case ShiftMode.ShiftAndNotGain:
                        case ShiftMode.ShiftAndNotReduce:
                            float result = maxValue + shiftValue;
                            status.SetMaxGaugeValue(notify.type, Mathf.Max(1f, result));
                            break;
                        default:
                            break;
                    }
                }
            }
            
            BackupNotify(notify, key); // 解除通知とともにリビルドできるよう保存しておく✨️
            
        }

        
        void AilmentResistMultShift(
            ref CharacterContext ctx, StatusShiftNotify notify, int ailmentId, int key)
        {
            var status = ctx.Systems.Parameter;

            float baseValue = status.GetAilmentResistMult(ailmentId);

            float shiftValue = notify.shiftType switch
            {
                StatusShiftType.Add => Mathf.Clamp(0f, 100f, baseValue + notify.value),
                StatusShiftType.SetMultiple => Mathf.Clamp(0f, 100f, baseValue * notify.value),
                _ => baseValue
            };

            status.SetAilmentResistMult(ailmentId, shiftValue);

            BackupNotify(notify, ailmentId, key);
        }


        void DamageTakenShift(ref CharacterContext ctx, StatusModifierShiftNotify notify, int key)
        {
            
        }

        void DamageDealtShift(ref CharacterContext ctx, StatusModifierShiftNotify notify, int key)
        {
            
        }

        void GravityModifierShift(ref CharacterContext ctx, StatusModifierShiftNotify notify, int key)
        {
            
        }

        void MoveSpeedModifierShift(ref CharacterContext ctx, StatusModifierShiftNotify notify, int key)
        {
            
        }


        /// <summary>
        /// BroadcastStation から呼ばれるステータスシフト終了通知を受けて該当バックアップを削除。
        /// その上でステータスシフトをリビルドします。
        /// </summary>
        /// <param name="key">ModifierKeyIssuer.GetStatusShiftModifierKey() で取得していたキーを入れてね。</param>
        void StatusShiftFinalize(ref CharacterContext ctx, int key)
        {
            if (!key_ToBackup_Dict.TryGetValue(key, out var backup)) return;

            backup.Default();
            key_ToBackup_Dict.Remove(key);
            RebuildStatusShift(ref ctx);
        }

        
        void RebuildStatusShift(ref CharacterContext ctx)
        {
            ctx.Parameter.ResetAllStatusAndGauge(ref ctx);
            
            foreach (var backup in key_ToBackup_Dict.Values)
            {
                if (backup.isActive)
                {
                    if (backup.ailmentId != 0)
                    {
                        AilmentResistMultShift(ref ctx, backup.statusShiftNotify, backup.ailmentId, 0);
                    }
                    else if (backup.StatusShiftNotifyIsActive())
                    {
                        StatusShift(ref ctx, backup.statusShiftNotify, 0);
                    }
                    else if (backup.GaugeShiftNotifyIsActive())
                    {
                        GaugeShift(ref ctx, backup.gaugeShiftNotify, 0);
                    }
                }
            }
        }
        
        
        void BackupNotify(StatusShiftNotify notify, int key)
        {
            // key が０ならば保存しない
            if (key == 0) return;
            
            var backup = RentBackup();
            BuildBackup(backup, notify);
            key_ToBackup_Dict.Add(key, backup); // 辞書に登録✨️
        }
        
        void BackupNotify(GaugeShiftNotify notify, int key)
        {
            // key が０ならば保存しない
            if (key == 0) return;
            
            var backup = RentBackup();
            BuildBackup(backup, notify);
            key_ToBackup_Dict.Add(key, backup); // 辞書に登録✨️
        }

        void BackupNotify(StatusShiftNotify notify, int ailmentId, int key)
        {
            // key が０ならば保存しない
            if (key == 0) return;
            
            var backup = RentBackup();
            backup.ailmentId = ailmentId;
            BuildBackup(backup, notify);
            key_ToBackup_Dict.Add(key, backup);
        }

        StatusShiftCommandBackup RentBackup()
        {
            foreach (var _backup in backupList)
            {
                // 未使用のバックアップがあれば再利用（GC対策）
                if (!_backup.isActive)
                {
                    return _backup;
                }
            }

            // 未使用のバックアップがなければ新たに作る
            var backup = new StatusShiftCommandBackup();
            backupList.Add(backup); // 今後も再利用するためリストに登録✨️（GC対策）
            return backup;
        }
        
        
        void BuildBackup(StatusShiftCommandBackup backup, StatusShiftNotify notify)
        {
            backup.Default();
            backup.isActive = true;
            backup.SetNotify(notify);
        }

        void BuildBackup(StatusShiftCommandBackup backup, GaugeShiftNotify notify)
        {
            backup.Default();
            backup.isActive = true;
            backup.SetNotify(notify);
        }


        void OnHappyDelete(ref CharacterContext ctx)
        {
            ctx.Systems.Broadcaster.OnStatusShift -= StatusShift;
            ctx.Systems.Broadcaster.OnGaugeShift -= GaugeShift;
            ctx.Systems.Broadcaster.OnAilmentResistMultShift -= AilmentResistMultShift;
            ctx.Systems.Broadcaster.OnStatusShiftFinalized -= StatusShiftFinalize;
            ctx.Systems.Broadcaster.OnDamageTaken -= DamageTakenShift;
            ctx.Systems.Broadcaster.OnDamageDealt -= DamageDealtShift;
            ctx.Systems.Broadcaster.OnGravityModifier -= GravityModifierShift;
            ctx.Systems.Broadcaster.OnMoveSpeedModifier -= MoveSpeedModifierShift;
            ctx.Systems.Broadcaster.OnHappyDelete -= OnHappyDelete;
        }
        
        // End Of Class
    }
    
    
    public class StatusShiftCommandBackup
    {
        public bool isActive;
        public int ailmentId;
        
        public StatusShiftNotify statusShiftNotify {get; private set;}
        public GaugeShiftNotify gaugeShiftNotify {get; private set;}
        public StatusModifierShiftNotify statusModifierShiftNotify {get; private set;}
        

        public void SetNotify(StatusShiftNotify notify)
        {
            statusShiftNotify = notify;
        }
        
        public void SetNotify(GaugeShiftNotify notify)
        {
            gaugeShiftNotify = notify;
        }

        public void SetNotify(StatusModifierShiftNotify notify)
        {
            statusModifierShiftNotify = notify;
        }

        public bool StatusShiftNotifyIsActive()
        {
            return statusShiftNotify.isActive;
        }

        public bool GaugeShiftNotifyIsActive()
        {
            return gaugeShiftNotify.isActive;
        }

        public void Default()
        {
            isActive = false;
            ailmentId = 0;
            statusShiftNotify.Default();
            gaugeShiftNotify.Default();
        }
        
        // End Of Class
    }
    
    
    // End Of Name Space
}
