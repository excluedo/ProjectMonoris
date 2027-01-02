using UnityEngine;
using System.Collections.Generic;
using MonorisEngine.Core;
using MonorisEngine.Defines;

namespace MonorisEngine.Logic
{

    // 💡ステータス異常の解除もこのロジックで行います（RemoveSelf）
    public class AilmentEffectExecutor : IAilmentExecutor
    {
        
        
        public int Execute(ref CharacterContext ctx, AilmentEffectSet setting, int ailmentId, int modifierKey)
        {
            int modifierKeyValue = 0;

            switch (setting.effectType)
            {
                case AilmentEffectType.None:
                    break;

                case AilmentEffectType.RemoveSelf:
                    ctx.Systems.Broadcaster.BroadcastStatusShiftFinalize(ref ctx, modifierKey);
                    ctx.Systems.Broadcaster.BroadcastAilmentCleared(ref ctx, ailmentId);
                    break;

                case AilmentEffectType.GaugeShift:
                    setting.gaugeShiftNotify.isActive = true;
                    
                    // 最大値を変化させる場合、解除のためのモディファイアキーを作成する
                    if (setting.gaugeShiftNotify.isShiftMaxValue)
                    {
                        modifierKeyValue = ModifierKeyIssuer.GetStatusShiftModifierKey();
                    }
                    ctx.Systems.Broadcaster.BroadcastGaugeShift(
                        ref ctx, setting.gaugeShiftNotify, modifierKeyValue);
                    break;

                case AilmentEffectType.StatusShift:
                    setting.statusShiftNotify.isActive = true;
                    modifierKeyValue = ModifierKeyIssuer.GetStatusShiftModifierKey(); // ステータス変化解除時のキー
                    ctx.Systems.Broadcaster.BroadcastStatusShift(
                        ref ctx, setting.statusShiftNotify, modifierKeyValue);
                    break;

                case AilmentEffectType.DamageTaken:
                    break;

                case AilmentEffectType.DamageDealt:
                    break;

                case AilmentEffectType.AilmentGaugeShift:
                    break;

                case AilmentEffectType.DisableAction:
                    break;

                case AilmentEffectType.GravityShift:
                    break;

                case AilmentEffectType.InstantDeath:
                    break;

                case AilmentEffectType.AttackStartupDelay:
                    break;

                case AilmentEffectType.MoveSpeedShift:
                    break;

                case AilmentEffectType.Slow:
                    break;

                case AilmentEffectType.ForceStateTransition:
                    break;
                
                default:
                    break;
            }
            
            return modifierKeyValue;
        }

            // End Of Class
        }

    // End Of Name Space
}