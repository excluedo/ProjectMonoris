using UnityEngine;using MonorisEngine.Core;

namespace MonorisEngine.States.Base.Actions
{
    public class ActionState : BaseState
    {

        int ignoreInputFrames;

        public ActionState(IController controller, ref CharacterContext ctx)
            : base(controller, ref ctx)
        {

        }

        // 🍙🍙🍙　アクション実行前にここで初期化
        public override void Enter(ref CharacterContext ctx)
        {
            // ここには来ないかもしれないね
            //**** ｷﾀﾜ━━━━(ﾟ∀ﾟ)━━━━ｯ!! ****//

            base.Enter(ref ctx);
            

        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);
            if (this is ActionState && ctx.charaCtx.isLv2Executed) return;
            if (this is ActionState) ctx.charaCtx.isLv2Executed = true;

            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;


            Play(ref ctx);

            // フラグにより次のアクションを決める工程
            StateType type = DesideNextActionState(ref ctx);

            // 最後にアクションの呼び出し。
            Broadcast(ref ctx, type);

        }


        void Play(ref CharacterContext ctx)
        {

            // 攻撃モーション中でなければ移動計算しておく。
            // チャージ中はフレーム事にMultiして減速させるので計算しない。

            if (!ctx.battleCtx.isCharging || !ctx.battleCtx.isBeforeCharging) // チャージ中はSmash_Startupにて減速
            {
                if (!ctx.state.isAttacking || !ctx.actionCtx.isDodgeOffering)
                {
                    if (ctx.actionCtx.canMove)
                        ctx.Systems.Moving.CalculateBaseMove(ref ctx);
                }
            }

        }


        // フラグにより次のアクションを決める工程
        StateType DesideNextActionState(ref CharacterContext ctx)
        {
            // 何もアクションしてなければ環境へ還す
            StateType type = ctx.state.isGrounded ? StateType.Grounded : StateType.Airborne;

            if (ctx.state.isAttackStartup) type = StateType.AttackStartup;
            if (ctx.state.isAttacking) type = StateType.Attacking;
            if (ctx.state.isAttackComboReception) type = StateType.AttackComboReception;
            if (ctx.state.isAttackFollowThrough) type = StateType.AttackFollowThrough;
            if (ctx.state.isAttackWindDown) type = StateType.AttackWindDown;
            if (ctx.state.isSmashMisfire) type = StateType.SmashMisfire;
            if (ctx.state.isSmashStartup) type = StateType.SmashStartup;
            if (ctx.state.isSpecialStartup) type = StateType.SpecialStartup;
            if (ctx.state.isDodging) type = StateType.Dodging;
            if (ctx.state.isDodgeWindDown) type = StateType.DodgeWindDown;
            if (ctx.state.isJumpRising) type = StateType.JumpRising;

            // 射撃ステート
            if (ctx.state.isRangedWPSetup) type = StateType.RangedWPSetup;
            if (ctx.state.isRangedWPScoping) type = StateType.RangedWPScoping;
            if (ctx.state.isRangedWPShooting) type = StateType.RangedWPShooting;
            if (ctx.state.isRangedWPRecoiling) type = StateType.RangedWPRecoil;
            if (ctx.state.isRangedWPWindDown) type = StateType.RangedWPWindDown;


            return type;
        }

    }

}
