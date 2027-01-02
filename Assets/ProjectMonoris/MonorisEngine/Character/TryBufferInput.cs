using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;


namespace MonorisEngine.Logic
{

    public class TryBufferInput : IBufferInput
    {

        int reservationHoldingCounter;

        public TryBufferInput()
        {

        }


        public void ClearReservation(ref CharacterContext ctx)
        {
            reservationHoldingCounter = 0;
            ctx.reservation.reservedAction = ReservedAction.None;
            ctx.reservation.reservedHInput = 0;
            ctx.reservation.reservedVInput = 0;
        }



        public void CatchBufferInput(ref CharacterContext ctx)
        {
            // AIならご退場願います(_ _)
            if (ctx.isAI) return;


            // 一定時間（PlayerStats.reservationHoldingFrames）入力がなければ予約をキャンセル。
            // ヒットストップ中はもちろんカウントしませんよ？
            if (!ctx.state.isHitStopping && !ctx.battleCtx.isAttackerHitStop)
            {
                if (reservationHoldingCounter > 0)
                    reservationHoldingCounter--;
                else
                {
                    ctx.reservation.reservedAction = ReservedAction.None;
                    ctx.reservation.reservedHInput = 0.0f;
                    ctx.reservation.reservedVInput = 0.0f;
                }
            }

            ReservedAction reservedAct = ctx.charaCtx.isSmashDown ? ReservedAction.Smash
                : ctx.charaCtx.isAttackDown ? ReservedAction.Attack
                : ctx.charaCtx.isSpecialDown ? ReservedAction.Special
                : ctx.charaCtx.isDodgeDown ? ReservedAction.Dodge
                : ctx.charaCtx.isJumpDown ? ReservedAction.Jump
                : ctx.charaCtx.isGuardDown ? ReservedAction.Guard
                : ctx.charaCtx.isGearRelease ? ReservedAction.Scope 
                : ReservedAction.None;

            if (reservedAct == ReservedAction.None) return;

            ctx.reservation.reservedAction = reservedAct;
            BufferMoveInput(ref ctx);
            ResetReservationCounter(ref ctx);

            Debug.Log($"AttackDown!!! Get reserve!! {ctx.myName}: reserve - {ctx.reservation.reservedAction} " +
                 $": H - {ctx.reservation.reservedHInput} : V - {ctx.reservation.reservedVInput}");

        }


        void BufferMoveInput(ref CharacterContext ctx)
        {
            ctx.reservation.reservedHInput = ctx.charaCtx.moveInput.x;
            ctx.reservation.reservedVInput = ctx.charaCtx.moveInput.y;
        }


        void ResetReservationCounter(ref CharacterContext ctx)
        {
            reservationHoldingCounter = ctx.MyStats.battlePref.reservationHoldingFrames;
        }


        //CharacterFrameContext ReservationMoveInput(CharacterFrameContext ctx)
        //{
        //    ctx = ctx;

        //    reservedHorizontalInput = ctx.input.moveInput.x;
        //    reservedVerticalInput = ctx.input.moveInput.y;

        //    return ctx;
        //}
    }


}
