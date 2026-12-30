using UnityEngine;using MonorisEngine.Core;using MonorisEngine.Defines;

namespace MonorisEngine.Logic
{
    public class GuardLogic : IGuardLogic
    {
        int justGuardCounter;
        bool isJustGuard;

        // コンストラクタ
        public GuardLogic()
        {

        }


        public bool TryGuard(ref CharacterContext ctx)
        {
            if (ctx.state.isGrounded) // 地上ガード！
            {
                if (!ctx.actionCtx.isDodgeOffering && !ctx.actionCtx.isJumpOffering && !ctx.state.isAttacking)
                return true;
            }
            else if (ctx.MyStats.guardData.canGuardInAir) // 空中ガード可かどうか
            {
                if (!ctx.actionCtx.isDodgeOffering && !ctx.state.isAttacking)
                {
                    return true;
                }
            }

            return false;
        }


        public void GuardInitialization(ref CharacterContext ctx)
        {
            var _guardData = ctx.MyStats.guardData;
            if (_guardData == null)
            {
                Debug.Log($"{ctx.myName}: GuardData が存在しない為、ガードの初期化に失敗しました。");
                return;
            }

            ctx.stateOfLive.currentGuardGauge = _guardData.maxGuardGauge;
            justGuardCounter = _guardData.justGuardWindowFrames;
            isJustGuard = true;
        }


        public void TickGuard(ref CharacterContext ctx)
        {
            if (!ctx.charaCtx.isGuardPress) return; // ガードボタンが外れていないか、一応判定

            var _guardData = ctx.MyStats.guardData;

            // ジャストガードフレームのカウント
            if (isJustGuard)
            {
                if (justGuardCounter > 0) justGuardCounter--;
                else isJustGuard = false; // ジャスガフレーム終了
            }

            // 空中ガードの落下速度倍率を適用
            if (!ctx.state.isGrounded && _guardData.canGuardInAir)
            {
                ctx.actionCtx.verticalMovePercentage = _guardData.guardingHoverMult;
            }

            // ガード中の移動速度倍率を適用
            ctx.actionCtx.horizontalMovePercentage = _guardData.canGuardingMove ? _guardData.guardingMoveSpeedMult : 0f;
            
        }


        public DamagedNotification ApplyGuarded(ref CharacterContext attackerCtx, ref CharacterContext defenderCtx)
        {
            var _guardData = defenderCtx.MyStats.guardData;
            DamagedNotification notify = defenderCtx.battleCtx.damagedNotification;

            if (!_guardData.isRoundGuard)
            {
                float attackerPosX = attackerCtx.physics.position.x;
                float defenderPosX = defenderCtx.physics.position.x;
                int defenderDir = defenderCtx.charaCtx.characterDirection;
                if (defenderDir == 0) defenderDir = 1;

                float pos = attackerPosX - defenderPosX;
                int frontOrBack = pos >= 0f ? 1 : -1;

                if (defenderDir * frontOrBack == -1) return notify;
            }


            // ジャストガード！！
            if (isJustGuard)
            {
                notify.Default();
                defenderCtx.battleCtx.isSuccessJustGuard = true;
                attackerCtx.battleCtx.isGotJustGuard = true; // このあとノックバック後にスタンステートへ移行させる
                attackerCtx.battleCtx.justGuardedStunFrames = _guardData.justGuardedStunFrames; // スタンを付与
                return notify;
            }

            // 通常ガード
            notify.damage *= _guardData.damageTakenMult.takeDamageMult;
            notify.breakGaugeDamageMult *= _guardData.damageTakenMult.breakGaugeReduceMult;
            notify.staminaDamageMult *= _guardData.damageTakenMult.staminaReduceMult;
            notify.specialGaugeDamageMult *= _guardData.damageTakenMult.specialGaugeReduceMult;
            notify.guardGaugeDamage *= _guardData.damageTakenMult.guardGaugeReduceMult;
            notify.poisonBuildUpMult *= _guardData.ailmentGainMult.poisonBuildUpMult;
            notify.paralysisBuildUpMult *= _guardData.ailmentGainMult.paralysisBuildUpMult;
            notify.dizzyBuildUpMult *= _guardData.ailmentGainMult.dizzyBuildUpMult;
            notify.burnBuildUpMult *= _guardData.ailmentGainMult.burnBuildUpMult;
            notify.sleepBuildUpMult *= _guardData.ailmentGainMult.sleepBuildUpMult;

            return notify;

        }



        public DamagedNotification ApplyParry(ref CharacterContext attackerCtx, ref CharacterContext defenderCtx)
        {
            //
            // パリィフレームかどうかの判定は Attacking ステートにて記述
            // パリィの発生は GuardLogic にて記述
            // パリィ自体は AttackData として管理
            //

            var _parryData = defenderCtx.currentAttackData.parryData;
            DamagedNotification notify = defenderCtx.battleCtx.damagedNotification;

            // 両者の向きが逆なら、パリィを成立させない
            var attackerDir = attackerCtx.charaCtx.characterDirection;
            var defenderDir = defenderCtx.charaCtx.characterDirection;
            if (attackerDir == 0) attackerDir = 1;
            if (defenderDir == 0) defenderDir = 1;
            if (attackerDir * defenderDir == 1) return notify;

            // パリィ成功通知＋相手にのけぞりを与える
            defenderCtx.battleCtx.isSuccessParry = true;
            attackerCtx.battleCtx.isGotParry = true;
            attackerCtx.battleCtx.parryLeanBackFrames = _parryData.parryLeanBackFrames; // のけぞり

            // パリィ成功によるダメージ変動
            notify.damage *= _parryData.damageTakenMult.takeDamageMult;
            notify.breakGaugeDamageMult *= _parryData.damageTakenMult.breakGaugeReduceMult;
            notify.staminaDamageMult *= _parryData.damageTakenMult.staminaReduceMult;
            notify.specialGaugeDamageMult *= _parryData.damageTakenMult.specialGaugeReduceMult;
            notify.guardGaugeDamage *= _parryData.damageTakenMult.guardGaugeReduceMult;
            notify.poisonBuildUpMult *= _parryData.ailmentGainMult.poisonBuildUpMult;
            notify.paralysisBuildUpMult *= _parryData.ailmentGainMult.paralysisBuildUpMult;
            notify.dizzyBuildUpMult *= _parryData.ailmentGainMult.dizzyBuildUpMult;
            notify.burnBuildUpMult *= _parryData.ailmentGainMult.burnBuildUpMult;
            notify.sleepBuildUpMult *= _parryData.ailmentGainMult.sleepBuildUpMult;

            // パリィによって相手に与えるリソースダメージ
            var atkP = attackerCtx.MyStats.baseParam;
            var atkPD = attackerCtx.currentAttackData.parryData;
            DamagedNotification atkNotify = new DamagedNotification();
            atkNotify.Default();
            atkNotify.staminaDamageMult = atkPD.resourceReduceMult.staminaReduceMult * atkP.maxStamina;
            atkNotify.guardGaugeDamage = atkPD.resourceReduceMult.guardGaugeReduceMult * atkP.maxGuardGauge;
            atkNotify.breakGaugeDamageMult = 
                atkPD.resourceReduceMult.breakGaugeReduceMult * atkP.brokenEnterHPMult * atkP.maxHP;
            atkNotify.specialGaugeDamageMult = atkPD.resourceReduceMult.specialGaugeReduceMult * atkP.maxSpecialGauge;
            attackerCtx.battleCtx.damagedNotification = atkNotify; // 相手に持たせて相手の CharacterHealth で適用させる


            return notify;
        }


        public void FinalizeGuard(ref CharacterContext ctx)
        {
            ctx.actionCtx.verticalMovePercentage = 100f; // 空中ガードの落下速度をリセット
            ctx.actionCtx.horizontalMovePercentage = 100f; // ガード中の移動速度をリセット
            isJustGuard = false;
            ctx.Systems.Broadcaster.BroadcastActionFinalize(ref ctx, ActionType.Guard); // 終了通知
        }

        // End Of Class
    }

    // End Of Name Space
}