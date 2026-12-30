using UnityEngine;using MonorisEngine.Core;using MonorisEngine.Defines;



namespace MonorisEngine.States.Base.Grounded
{
    public class GroundedState : BaseState
    {


        public GroundedState(IController controller, ref CharacterContext ctx) : base(controller, ref ctx)
        {

        }



        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);

            // 接地してなければAirboneステートへ。
            if (!ctx.state.isGrounded)
            {
                Broadcast(ref ctx, StateType.Airborne);
                return;
            }


            ctx.actionCtx.canAct = true;
            ctx.actionCtx.isJumpOffering = false;
            ctx.actionCtx.canJumpInAir = true;
            ctx.actionCtx.canDodgedInAir = true;
            ctx.state.isCoyoteEligible = true;
            ctx.actionCtx.currentJumpCount = 0;

            // 空中コンボ復活
            ctx.aerial.canAerial = true;
            ctx.aerial.canAerialHi = true;
            ctx.aerial.canAerialLw = true;
            ctx.aerial.hasAerialResetByHi = false;

        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);
            if (this is GroundedState && ctx.charaCtx.isLv2Executed) return;
            if (this is GroundedState) ctx.charaCtx.isLv2Executed = true;

            // ステートの変更があればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;


            // 接地してなければAirboneステートへ。
            if (!ctx.state.isGrounded)
            {
                Broadcast(ref ctx, StateType.Airborne);
                return;
            }

            SetControlState_FreeAll(ref ctx); // 自然ステート(*´ｪ`*)

            // ベース速度計算
            if (ctx.actionCtx.canMove) ctx.Systems.Moving.CalculateBaseMove(ref ctx);


            DecideAndBroadcastChildState(ref ctx);

        }




        /// <summary>
        /// 子ステートのどれを実行するのか決定(*´ω｀*)
        /// </summary>
        void DecideAndBroadcastChildState(ref CharacterContext ctx)
        {
            // ノックアップからのダウン　▶　ドテッ。
            if (ctx.state.isKnockFalling)
            {
                // ×　ドテッ　○　ボイ～ン
                if (ctx.battleCtx.applyGroundBounce)
                {
                    ctx.battleCtx.applyGroundBounce = false;
                    ctx.Systems.Moving.PushVelocityRequest(ref ctx, ctx.battleCtx.bounceUpwardForce, VelocityMode.SetVerticalOnly);
                    PurifyAndSetState(ref ctx, StateType.KnockUpping);
                    Broadcast(ref ctx, StateType.KnockUpping);
                    return;
                }

                PurifyAndSetState(ref ctx, StateType.KnockDown);
                Broadcast(ref ctx, StateType.KnockDown);
                return;
            }

            if (ctx.state.isKnockDown)
            {
                Broadcast(ref ctx, StateType.KnockDown);
                return;
            }

            // 急斜面降下
            if (ctx.state.isSlopeSlipping)
            {
                Broadcast(ref ctx, StateType.SlopeSlipping);
                return;
            }

            // 一度Landingステートに入ればisLandingがTrueになる。着地が終了するまでやらせる。
            if (ctx.state.isLanding)
            {
                if (ctx.physics.landingVelocityY <= -ctx.MyStats.LandingPref.fearlessVelocity)
                {
                    Broadcast(ref ctx, StateType.Landing);
                    return;
                }
                else
                {
                    ctx.state.isLanding = false;
                    ctx.actionCtx.canMove = true;
                    ctx.actionCtx.canAct = true;
                }
                
            }

            // 一度StandingUpステートに入ればisStandUppingがTrueになる。立ち上がるまでやらせる。
            if (ctx.state.isStandUpping)
            {
                Broadcast(ref ctx, StateType.StandingUp);
                return;
            }


            // 空中から着地へ移行（Airborne (Falling) ▶ NearGround ▶ Grounded）
            if (ctx.state.isNearGround || ctx.physics.landingVelocityY < -20f)
            {
                ctx.state.isNearGround = false;
                Broadcast(ref ctx, StateType.Landing);
                return;
            }

            //// 着地モーション中
            //if (ctx.state.isLanding)
            //{
            //    Broadcast(ref ctx, StateType.Landing);
            //    return;
            //}

            //// 立上りモーション中
            //if (ctx.state.isStandUpping)
            //{
            //    Broadcast(ref ctx, StateType.StandingUp);
            //    return;
            //}

            // スティック入力あり（X軸）
            if (ctx.charaCtx.isTiltMoveStick)
            {
                // ダッシュ中
                if (ctx.state.isDashOffering)
                {
                    if (ctx.state.isTurning) // ターン中
                        Broadcast(ref ctx, StateType.DashTurning); // ダッシュターン
                    else
                        Broadcast(ref ctx, StateType.Dashing); // ダッシュ
                }
                // 通常移動
                else
                {
                    if (ctx.state.isTurning) // ターン中
                        Broadcast(ref ctx, StateType.Turning); // ターン
                    else
                        Broadcast(ref ctx, StateType.Moving); // 歩行
                }
            }
            // スティック入力なし（X軸）
            else if (Mathf.Abs(ctx.physics.currentVelocity.x) <  0.01f)
            {
                Broadcast(ref ctx, StateType.Idle);
            }
            else
            {
                Broadcast(ref ctx, StateType.Frictioning);
            }
        }

    }

}
