using UnityEngine;using MonorisEngine.Core;using MonorisEngine.Defines;


namespace MonorisEngine.Logic
{

    public class DodgeLogic : IDodge
    {
        int currentFrame;
        int totalDodgeFrames;
        int dodgeCoolDownCounter;
        int dodgeDirection;
        float currentHorizontalDodgePower;
        float currentVerticalDodgePower;

        public bool hasAppliedVerticalPower { get; set; }
        public bool canDashAttack { get; private set; }

        // コンストラクタ
        public DodgeLogic()
        {
            
        }


        public bool TryDodge(ref CharacterContext ctx)
        {
            return TryScopingDodge(ref ctx);
        }


        public bool TryScopingDodge(ref CharacterContext ctx)
        {
            if (dodgeCoolDownCounter > 0) return false;
            if (!ctx.state.isGrounded && !ctx.actionCtx.canDodgedInAir) return false;
            return true;
        }


        public void DodgeInitialization(ref CharacterContext ctx)
        {
            // ドッジ開始！
            ctx.actionCtx.isDodgeOffering = true;
            Init(ref ctx);
        }

        public void ScopingDodgeInitialization(ref CharacterContext ctx)
        {
            // スコープドッジ開始！
            ctx.actionCtx.isScopingDodgeOffering = true;
            Init(ref ctx);
        }

        void Init(ref CharacterContext ctx)
        {
            var dodgePref = ctx.actionCtx.isScopingDodgeOffering ? ctx.MyStats.scopingDodgePref : ctx.MyStats.dodgePref;

            // クールタイム・無敵・すり抜け
            ctx.Systems.Dodge.ResetDodgeCoolTimer(ref ctx);
            ctx.battleCtx.isInvincible = true;
            ctx.battleCtx.canPassThroughEnemies = true;

            // 構え中の通常歩きがドッジ速度と喧嘩しないよう一時ロック
            ctx.actionCtx.canMove = false;

            currentFrame = 0;
            totalDodgeFrames = dodgePref.totalDodgeFrames;

            // 空中ドッジ権と空中コンボ権の制御
            if (!ctx.state.isGrounded)
            {
                ctx.actionCtx.canDodgedInAir = false;
                ctx.Systems.AttackHandler.AerialLimitReset(ref ctx);
            }

            ctx.actionCtx.verticalMovePercentage = 0f;
            canDashAttack = true;
            hasAppliedVerticalPower = false;

            float inputX = 0f;

            if (ctx.actionCtx.isDodgeOffering && ctx.reservation.reservedAction == ReservedAction.Dodge)
            {
                inputX = ctx.reservation.reservedHInput;
            }
            else
            {
                // 方向とパワーの設定（リザーブは使わないので現在の入力かキャラ向きから決定）
                inputX = ctx.charaCtx.moveInput.x;
            }

            dodgeDirection = Mathf.Abs(inputX) > 0.2f ? (inputX > 0 ? 1 : -1) : ctx.charaCtx.characterDirection;
            currentHorizontalDodgePower = dodgePref.dodgePower * dodgeDirection;

            if (dodgePref.dodgeVerticalPower != 0f)
            {
                currentVerticalDodgePower = dodgePref.dodgeVerticalPower;
                ctx.actionCtx.verticalMovePercentage = 1f;
            }
        }



        public void TickDodge(ref CharacterContext ctx)
        {
            TickScopingDodge(ref ctx);
        }


        public void TickScopingDodge(ref CharacterContext ctx)
        {
            var dodgePref = ctx.actionCtx.isScopingDodgeOffering ? ctx.MyStats.scopingDodgePref : ctx.MyStats.dodgePref;

            // 無敵終了フレーム到達で無敵を解除
            if (currentFrame >= dodgePref.invincibilityEndFrame)
            {
                ctx.battleCtx.isInvincible = false;
            }

            // 全体フレーム終了でドッジを閉じる
            if (totalDodgeFrames <= 0)
            {
                if (ctx.actionCtx.isDodgeOffering) FinalizeDodge(ref ctx);
                else if (ctx.actionCtx.isScopingDodgeOffering) FinalizeScopingDodge(ref ctx);
                return;
            }

            // ダッシュアタックフラグを更新
            if (currentFrame > dodgePref.canDashAttackFrames)
            {
                canDashAttack = false;
            }

            // スコープドッジはダッシュへ派生させない　＆　ドッジボタンを離している間はブレーキ
            if (ctx.actionCtx.isScopingDodgeOffering || !ctx.charaCtx.isDodgePress)
            {
                if (currentFrame >= dodgePref.dodgeFrictionStartFrame)
                {
                    if (ctx.actionCtx.isDodgeOffering) ApplyDodgeFriction(ref ctx); // ドッジの摩擦
                    if (ctx.actionCtx.isScopingDodgeOffering) ApplyScopingDodgeFriction(ref ctx); // スコープドッジの摩擦
                }

                if (currentFrame >= dodgePref.dodgeBrakeStartFrame)
                {
                    if (ctx.actionCtx.isDodgeOffering) ApplyDodgeBrake(ref ctx); // ドッジのブレーキ
                    if (ctx.actionCtx.isScopingDodgeOffering) ApplyScopingDodgeBrake(ref ctx); // スコープドッジのブレーキ
                }
            }

            totalDodgeFrames--;
            currentFrame++;

            ctx.Systems.Moving.ApplyScopingDodgeMovement(
                ref ctx, currentHorizontalDodgePower, currentVerticalDodgePower
                );
        }

        public  void FinalizeDodge(ref CharacterContext ctx)
        {
            if (ctx.charaCtx.isDodgePress && ctx.actionCtx.isDodgeOffering)
            {
                // ドッジ終了時にドッジボタンが押されていればダッシュフラグを立てる
                ctx.state.isDashOffering = true;
            }

            FinalizeScopingDodge(ref ctx);
        }

        public void FinalizeScopingDodge(ref CharacterContext ctx)
        {
            if (ctx.state.isDashOffering == false)
            {
                // ドッジの勢いをパージ
                if (ctx.actionCtx.isDodgeOffering) ApplyDodgeEndBrake(ref ctx); // ドッジ終了ブレーキ
                if (ctx.actionCtx.isScopingDodgeOffering) ApplyScopingDodgeEndBrake(ref ctx); // スコープドッジ終了ブレーキ

                ctx.Systems.Moving.ApplyScopingDodgeMovement(
                    ref ctx, currentHorizontalDodgePower, currentVerticalDodgePower
                    );
            }

            ctx.actionCtx.isDodgeOffering = false;
            ctx.actionCtx.isScopingDodgeOffering = false;
            ctx.battleCtx.isInvincible = false;
            ctx.battleCtx.canPassThroughEnemies = false;
            ctx.actionCtx.verticalMovePercentage = 1f;

            // スコープドッジ後に通常歩きを再許可（通常ドッジでも問題は無いので条件分岐は省く）
            ctx.actionCtx.canMove = true;

            ctx.Systems.Broadcaster.BroadcastActionFinalize(ref ctx, ActionType.Dodge); // 終了通知
        }


        public void CountDownDodgeCool()
        {
            if (dodgeCoolDownCounter > 0)
            {
                dodgeCoolDownCounter--;
            }
        }

        public bool IsDodgeCoolDownFinished()
        {
            return dodgeCoolDownCounter <= 0;
        }

        public void ResetDodgeCoolTimer(ref CharacterContext ctx)
        {
            dodgeCoolDownCounter = ctx.MyStats.dodgePref.dodgeCooldownFrames;
        }

        public void PurgeDodgeCoolDown()
        {
            dodgeCoolDownCounter = 0;
        }


        /// <summary>
        /// 現在のドッジ速度にドッジ摩擦をかける。計算式は引き算。
        /// </summary>
        void ApplyDodgeFriction(ref CharacterContext ctx)
        {
            float fliction = ctx.MyStats.dodgePref.dodgeFrictionalForce;
            fliction *= dodgeDirection;
            currentHorizontalDodgePower -= fliction;
        }

        void ApplyScopingDodgeFriction(ref CharacterContext ctx)
        {
            float fliction = ctx.MyStats.scopingDodgePref.dodgeFrictionalForce;
            fliction *= dodgeDirection;
            currentHorizontalDodgePower -= fliction;
        }

        /// <summary>
        /// 現在のドッジ速度にドッジブレーキをかける。計算式は掛け算。
        /// </summary>
        void ApplyDodgeBrake(ref CharacterContext ctx)
        {
            currentHorizontalDodgePower *= ctx.MyStats.dodgePref.dodgeBrakingForce;
        }

        void ApplyScopingDodgeBrake(ref CharacterContext ctx)
        {
            currentHorizontalDodgePower *= ctx.MyStats.scopingDodgePref.dodgeBrakingForce;
        }


        /// <summary>
        /// ドッジの最後に勢いをパージ。計算式は掛け算。
        /// </summary>
        /// <param name="ctx"></param>
        /// <param name="horizontalForce">X方向のドッジフォース</param>
        /// <returns>horizontalForce * brakeDodgeEnd</returns>
        void ApplyDodgeEndBrake(ref CharacterContext ctx)
        {
            currentHorizontalDodgePower *= ctx.MyStats.dodgePref.brakeDodgeEnd;
        }

        void ApplyScopingDodgeEndBrake(ref CharacterContext ctx)
        {
            currentHorizontalDodgePower *= ctx.MyStats.scopingDodgePref.brakeDodgeEnd;
        }


        // End Of Class
    }

    // End Of Name Space
}