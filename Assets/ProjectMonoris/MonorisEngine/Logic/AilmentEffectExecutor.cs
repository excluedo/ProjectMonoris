using UnityEngine;
using System.Collections.Generic;
using MonorisEngine.Core;
using MonorisEngine.Defines;

namespace MonorisEngine.Logic
{

    public class AilmentEffectExecutor : IAilmentExecutor
    {
        public void Execute(ref CharacterContext ctx, AilmentEffectSet setting)
        {

            switch (setting.effectType)
            {
                case AilmentEffectType.None:
                    break;

                case AilmentEffectType.RemoveSelf:
                    break;

                case AilmentEffectType.GaugeShift:
                    break;

                case AilmentEffectType.StatusShift:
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
        }

            // End Of Class
        }

    // End Of Name Space
}