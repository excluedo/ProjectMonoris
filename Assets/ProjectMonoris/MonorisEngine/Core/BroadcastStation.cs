using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;


public delegate void StateChangeHandler(ref CharacterContext ctx, StateType type);
public delegate void ActionEnterHandler(ref CharacterContext ctx, ActionType action);
public delegate void ActionFinalizedHandler(ref CharacterContext ctx, ActionType action);
public delegate void DamagedHandler(ref CharacterContext ctx, ref DamagedNotification notify);
public delegate void AilmentInflictedHandler(ref CharacterContext ctx, int id);
public delegate void AilmentClearedHandler(ref CharacterContext ctx, int id);

public delegate void GaugeShiftHandler(ref CharacterContext ctx, ref GaugeShiftNotify notify);
public delegate void StatusShiftHandler(ref CharacterContext ctx, ref StatusShiftNotify notify);

public delegate void DestroyHandler(ref CharacterContext ctx);

namespace MonorisEngine.Core
{
    public class BroadcastStation : IBroadcaster
    {
        public event StateChangeHandler OnStateChanged;
        public event ActionEnterHandler OnActionEnter;
        public event ActionFinalizedHandler OnActionFinalized;
        public event DamagedHandler OnDamaged;
        public event AilmentInflictedHandler OnAilmentInflicted;
        public event AilmentClearedHandler OnAilmentCleared;
        public event GaugeShiftHandler OnGaugeShift;
        public event StatusShiftHandler OnStatusShift;



        public event DestroyHandler OnHappyDelete;

        public void BroadcastStateChange(ref CharacterContext ctx, StateType state)
        {
            OnStateChanged?.Invoke(ref ctx, state);
        }

        public void BroadcastActionEnter(ref CharacterContext ctx, ActionType action)
        {
            OnActionEnter?.Invoke(ref ctx, action);
        }

        public void BroadcastActionFinalize(ref CharacterContext ctx, ActionType action)
        {
            OnActionFinalized?.Invoke(ref ctx, action);
        }

        public void BroadcastDamageNotification(ref CharacterContext ctx, ref DamagedNotification notify)
        {
            OnDamaged?.Invoke(ref ctx, ref notify);
        }

        public void BroadcastAilmentInflicted(ref CharacterContext ctx, int id)
        {
            OnAilmentInflicted?.Invoke(ref ctx, id);
        }

        public void BroadcastAilmentCleared(ref CharacterContext ctx, int id)
        {
            OnAilmentCleared?.Invoke(ref ctx, id);
        }

        public void BroadcastGaugeShift(ref CharacterContext ctx, ref GaugeShiftNotify notify)
        {
            OnGaugeShift?.Invoke(ref ctx, notify);
        }

        public void BroadcastStatusShift(ref CharacterContext ctx, ref StatusShiftNotify notify)
        {
            OnStatusShift?.Invoke(ref ctx, notify);
        }



        public void BroadcastDestroyed(ref CharacterContext ctx)
        {
            OnHappyDelete?.Invoke(ref ctx);
        }


        // End Of Class
    }

    // End Of Name Space
}
