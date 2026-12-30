using UnityEngine;using MonorisEngine.Core;using MonorisEngine.Defines;


namespace MonorisEngine.States.Base.Actions.Dodge
{
    // ドッジは1フレーム目から無敵（Invincible）!!
    public class Dodging : ActionState
    {

        int jumpCancellableFrameCounter;
        int dodgeCancellableFrameCounter;


        public Dodging(IController controller, ref CharacterContext ctx)
            : base(controller, ref ctx)
        {

        }



        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            // Enterと同時に、他のステートフラグを折る。
            PurifyAndSetState(ref ctx, StateType.Dodging);
            SetControlState_LockAll_CatchReserve(ref ctx);


            // ドッジモーションスタート


            var dodgePref = ctx.MyStats.dodgePref;

            // ジャンプキャンセル可フレーム
            jumpCancellableFrameCounter = dodgePref.canJumpCancelFrame;

            // ドッジキャンセル可フレーム
            dodgeCancellableFrameCounter = dodgePref.dodgeCancellableFrame;

            // ドッジの準備
            ctx.Systems.Dodge.DodgeInitialization(ref ctx);
            ctx.Systems.Broadcaster.BroadcastActionEnter(ref ctx, ActionType.Dodge);

            Play(ref ctx);
        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);

            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;

            bool isAttackInterrupt = ctx.charaCtx.isAttackDown
                || ctx.reservation.reservedAction == ReservedAction.Attack; // アタックキャンセルフラグ
            bool isSmashInterrupt = ctx.charaCtx.isSmashDown
              || ctx.reservation.reservedAction == ReservedAction.Smash; // スマッシュキャンセルフラグ

            // ドッジキャンセル可能フレーム
            if (--dodgeCancellableFrameCounter <= 0)
            {
                if (isAttackInterrupt || isSmashInterrupt)
                {
                    ctx.Systems.Dodge.FinalizeDodge(ref ctx); // ドッジ終了

                    if (isAttackInterrupt)
                    {
                        // アタックデータを取得（ダッシュ攻撃可能ならダッシュアタック、そうでないなら通常アタック）
                        ctx.Systems.AttackHandler.GetAttackData(ref ctx);
                    }
                    else if (isSmashInterrupt)
                    {
                        // スマッシュのアタックデータを取得（ダッシュ攻撃可能ならダッシュアタック、そうでないなら通常アタック）
                        ctx.Systems.AttackHandler.GetSmashData(ref ctx);
                    }

                    if (!ctx.Systems.Dodge.canDashAttack)
                    {
                        // ダッシュ攻擊じゃなく通常攻擊なら、ドッジ方向と逆方向入力で即座に反転アタックできるようにする
                        ctx.Systems.AttackHandler.TryTurnToInputDirection(ref ctx);
                    }

                    // 攻擊開始
                    PurifyAndBroadcast(ref ctx, StateType.Attacking);
                    return;
                }

                // スコープキャンセル
                if (ctx.charaCtx.isGearRelease || ctx.reservation.reservedAction == ReservedAction.Scope)
                {
                    if (ctx.Systems.Scope.TryScope(ref ctx))
                    {
                        ctx.Systems.Dodge.FinalizeDodge(ref ctx);
                        PurifyAndBroadcast(ref ctx, StateType.RangedWPScoping);
                        return;
                    }
                }
            }

            // ジャンプキャンセル可能フレーム
            if (--jumpCancellableFrameCounter <= 0 && ctx.charaCtx.isJumpDown)
            {
                ctx.Systems.Dodge.FinalizeDodge(ref ctx);
                PurifyAndBroadcast(ref ctx, StateType.JumpRising);
                return;
            }

            //Debug.Log($"{ctx.myName}: ctx.dodge.currentFrame = {ctx.dodge.currentFrame}");

            // ドッジ終了
            if (ctx.actionCtx.isDodgeOffering == false)
            {
                if (ExecuteLatestReservation(ref ctx)) return;

                if (ctx.state.isDashOffering)
                {
                    PurifyAndBroadcast(ref ctx, StateType.Dashing);
                    return;
                }

                if (!ctx.state.isGrounded)
                {
                    // 空中でドッジが終了した場合、終了モーションを再生せずドッジ終了
                    PurifyAllState(ref ctx);
                }
                else
                {
                    // 地上でドッジが終了した場合、終了モーションへと遷移
                    PurifyAndBroadcast(ref ctx, StateType.DodgeWindDown);
                }

                return;
            }

            Play(ref ctx);

        }



        void Play(ref CharacterContext ctx)
        {
            // ドッジ実行！
            ctx.Systems.Dodge.TickDodge(ref ctx);
        }


        // End Of Class
    }

    // End Of Name Space
}
