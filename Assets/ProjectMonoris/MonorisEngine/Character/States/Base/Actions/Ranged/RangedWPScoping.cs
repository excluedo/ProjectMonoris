using UnityEngine;using MonorisEngine.Core;using MonorisEngine.Defines;

namespace MonorisEngine.States.Base.Actions.Ranged
{

    public class RangedWPScoping : ActionState
    {

        bool isScopingJumpOffering;

        public RangedWPScoping(IController controller, ref CharacterContext ctx) : base(controller, ref ctx)
        {

        }


        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            PurifyAndSetState(ref ctx, StateType.RangedWPScoping); // ステートのロック
            SetControlState_MoveOnly_NonReserve(ref ctx);

            Debug.Log("scoping enter.");

            ctx.Systems.Scope.ScopeInitialization(ref ctx);
            ctx.Systems.Shooting.ShootingInitialization(ref ctx);
            ctx.actionCtx.horizontalMovePercentage = 
                Mathf.Clamp01(ctx.RWPData.scopingMoveSpeedMult); // 移動速度バイアス（構え中の減速）

            // 空中で構えた瞬間はY速度をピタッと止める
            if (!ctx.state.isGrounded)
            {
                ctx.Systems.Moving.PushVelocityRequest(ref ctx, 0f, VelocityMode.SetVerticalOnly);
            }

            ctx.Systems.Broadcaster.BroadcastActionEnter(ref ctx, ActionType.Scope); // 開始通知

            Play(ref ctx);
        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);
            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;


            // ギアボタンを離すとスコープ終了
            if (ctx.charaCtx.isGearRelease || !ctx.charaCtx.isGearPress)
            {
                FinalizeScopingDodge(ref ctx); // スコープドッジ中だったら終了処理を実行
                ctx.actionCtx.horizontalMovePercentage = 1f;
                PurifyAndBroadcast(ref ctx, StateType.RangedWPWindDown);
                return;
            }

            // ジャンプ入力で構えジャンプ（ステートは RangedWPScoping のまま！）
            if (ctx.charaCtx.isJumpDown && ctx.Systems.Jump.TryJump(ref ctx))
            {
                FinalizeScopingDodge(ref ctx); // ドッジ中ならドッジ終了
                ctx.actionCtx.verticalMovePercentage = 1f; // 上昇を潰さないように１に戻す
                isScopingJumpOffering = true;
                ctx.Systems.Jump.JumpInitialization(ref ctx);
            }

            // ドッジ入力でスコープドッジ
            if (ctx.charaCtx.isDodgeDown && !ctx.actionCtx.isScopingDodgeOffering)
            {
                if (ctx.Systems.Dodge.TryScopingDodge(ref ctx))
                { 
                    ctx.Systems.Dodge.ScopingDodgeInitialization(ref ctx);
                }
            }

            // アタック入力で即キャン攻擊
            if (ctx.charaCtx.isAttackDown)
            {
                FinalizeScopingState(ref ctx);
                PurifyAndBroadcast(ref ctx, StateType.AttackStartup);
                return;
            }

            // スマッシュ入力で即キャンスマッシュ
            if (ctx.charaCtx.isSmashDown)
            {
                FinalizeScopingState(ref ctx);
                PurifyAndBroadcast(ref ctx, StateType.SmashStartup);
                return;
            }

            Play(ref ctx);

        }


        void Play(ref CharacterContext ctx)
        {
            // レンポン構え中　ドーッジ！
            if (ctx.actionCtx.isScopingDodgeOffering)
            {
                ctx.Systems.Dodge.TickScopingDodge(ref ctx);
            }
            else
            {
                if (ctx.actionCtx.isJumpOffering && !ctx.actionCtx.isJumpMomentum)
                {
                    // ジャンプ初動中のリザーブがあれば実行
                    if (ctx.Systems.Jump.HasJumpMomentumReserve(ref ctx))
                    {
                        if (CheckCanActionReserve(ref ctx)) // リザーブが実行可能か調べる
                        {
                            ctx.Systems.Jump.FinalizeJump(ref ctx);
                            ExecuteLatestReservation(ref ctx);
                            return;
                        }
                    }
                }

                // ジャンプ上昇中の小ジャンプ制御（ボタンを離したら減速）
                if (ctx.actionCtx.isJumpOffering)
                {
                    ctx.Systems.Jump.TickJump(ref ctx);
                }

                if (!ctx.state.isGrounded)
                {
                    // 上昇中は普段通り（1f）、頂点～下降中はホバリング倍率でゆっくり降下！
                    bool isRising = ctx.actionCtx.isJumpOffering || ctx.physics.currentVelocity.y > 0f;
                    ctx.actionCtx.verticalMovePercentage = isRising
                        ? 1f
                        : isScopingJumpOffering
                        ? Mathf.Clamp01(ctx.RWPData.scopingHoverMult)
                        : 1f;
                }
                else
                {
                    // 構えたまま着地したら垂直倍率とジャンプ・空中ドッジ回数をリセット
                    ctx.actionCtx.verticalMovePercentage = 1f;
                    isScopingJumpOffering = false;
                    if (!ctx.actionCtx.isJumpOffering)
                    {
                        ctx.actionCtx.currentJumpCount = 0;
                        ctx.actionCtx.canJumpInAir = true;
                        ctx.actionCtx.canDodgedInAir = true;
                    }
                }
            }

            // レンポンぐるぐる～っ！
            ctx.Systems.Scope.TickScope(ref ctx);

            // 弾丸発射ずどんずどーん！
            ctx.Systems.Shooting.TickShooting(ref ctx);
        }


        void FinalizeScopingState(ref CharacterContext ctx)
        {
            FinalizeScopingDodge(ref ctx);
            ctx.actionCtx.horizontalMovePercentage = 1f;
            ctx.actionCtx.verticalMovePercentage = 1f;

            // 銃を非表示にして HandPivot の回転をリセット
            ctx.equipCtx.rangedWPBeer.SetActive(false);
            if (ctx.MyHandPivot != null)
            {
                ctx.MyHandPivot.localRotation = Quaternion.identity;
            }

            ctx.Systems.Broadcaster.BroadcastActionFinalize(ref ctx, ActionType.Scope); // 終了通知
        }

        void FinalizeScopingDodge(ref CharacterContext ctx)
        {
            if (ctx.actionCtx.isScopingDodgeOffering)
                ctx.Systems.Dodge.FinalizeScopingDodge(ref ctx);
        }



        // End Of Class
    }

    // End Of Name Space
}