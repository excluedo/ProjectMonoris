using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;


public delegate void StateChangeHandler(ref CharacterContext ctx, StateType type);
public delegate void ActionEnterHandler(ref CharacterContext ctx, ActionType action);
public delegate void ActionFinalizedHandler(ref CharacterContext ctx, ActionType action);
public delegate void DamagedHandler(ref CharacterContext ctx, ref DamagedNotification notify);

// 状態異常系
public delegate void AilmentInflictedHandler(ref CharacterContext ctx, int id);
public delegate void AilmentClearedHandler(ref CharacterContext ctx, int id);

// ステータスシフト系
public delegate void GaugeShiftHandler(ref CharacterContext ctx, GaugeShiftNotify notify, int key);
public delegate void StatusShiftHandler(ref CharacterContext ctx, StatusShiftNotify notify, int key);
public delegate void AilmentResistMultHandler(
    ref CharacterContext ctx, StatusShiftNotify notify, int ailmentId, int key);
public delegate void StatusShiftFinalizeHandler(ref CharacterContext ctx, int key);
public delegate void AilmentResistMultFinalizedHandler(ref CharacterContext ctx, int ailmentId, int key);

// 後付け状態変化系
public delegate void DamageTakenHandler(ref CharacterContext ctx, StatusModifierShiftNotify notify, int key);
public delegate void DamageDealtHandler(ref CharacterContext ctx, StatusModifierShiftNotify notify, int key);
public delegate void GravityModifierHandler(ref CharacterContext ctx,StatusModifierShiftNotify notify, int key);
public delegate void MoveSpeedModifierHandler(ref CharacterContext ctx,StatusModifierShiftNotify notify, int key);
public delegate void DesableActionHandler(ActionType action, int key);
public delegate void DelayApplyHandler(DelayAppliedActionType type, float perFrame, int key);

// HappyDelete🐇✨️
public delegate void HappyDeleteHandler(ref CharacterContext ctx);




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
        public event  AilmentResistMultHandler OnAilmentResistMultShift;
        public event StatusShiftFinalizeHandler OnStatusShiftFinalized;
        public event AilmentResistMultFinalizedHandler OnAilmentResistMultFinalized;
        public event DamageTakenHandler  OnDamageTaken;
        public event DamageDealtHandler OnDamageDealt;
        public event GravityModifierHandler OnGravityModifier;
        public event MoveSpeedModifierHandler OnMoveSpeedModifier;
        public event DesableActionHandler OnDisableAction;
        public event DelayApplyHandler OnDelayApply;

        public event HappyDeleteHandler OnHappyDelete;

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

        public void BroadcastGaugeShift(ref CharacterContext ctx, GaugeShiftNotify notify, int key)
        {
            OnGaugeShift?.Invoke(ref ctx, notify, key);
        }

        public void BroadcastStatusShift(ref CharacterContext ctx, StatusShiftNotify notify, int key)
        {
            OnStatusShift?.Invoke(ref ctx, notify, key);
        }

        public void BroadcastAilmentResistMult(
            ref CharacterContext ctx, StatusShiftNotify notify, int ailmentId, int key)
        {
            OnAilmentResistMultShift?.Invoke(ref ctx, notify, ailmentId, key);
        }

        public void BroadcastStatusShiftFinalize(ref CharacterContext ctx, int key)
        {
            OnStatusShiftFinalized?.Invoke(ref ctx, key);
        }

        public void BroadcastAilmentResistMultFinalized(ref CharacterContext ctx, int ailmentId, int key)
        {
            OnAilmentResistMultFinalized?.Invoke(ref ctx, ailmentId, key);
        }

        public void BroadcastDamageTakenNotify(ref CharacterContext ctx, StatusModifierShiftNotify notify, int key)
        {
            OnDamageTaken?.Invoke(ref ctx, notify, key);
        }

        public void BroadcastDamageDealtNotify(ref CharacterContext ctx, StatusModifierShiftNotify notify, int key)
        {
            OnDamageDealt?.Invoke(ref ctx, notify, key);
        }

        public void BroadcastGravityModifierNotify(
            ref CharacterContext ctx, StatusModifierShiftNotify notify, int key)
        {
            OnGravityModifier?.Invoke(ref ctx, notify, key);
        }

        public void BroadcastMoveSpeedModifierNotify(
            ref CharacterContext ctx, StatusModifierShiftNotify notify, int key)
        {
            OnMoveSpeedModifier?.Invoke(ref ctx, notify, key);
        }

        public void BroadcastDisableAction(ActionType type, int key)
        {
            OnDisableAction?.Invoke(type, key);
        }

        public void BroadcastDelayApply(DelayAppliedActionType type, float perFrame, int key)
        {
            OnDelayApply?.Invoke(type, perFrame, key);
        }
        
        



        public void BroadcastHappyDelete(ref CharacterContext ctx)
        {
            OnHappyDelete?.Invoke(ref ctx);
        }


        // End Of Class
    }

    // End Of Name Space
}
