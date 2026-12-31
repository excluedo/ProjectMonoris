using UnityEngine;using System.Collections;using MonorisEngine.Core;
using MonorisEngine.Defines;


namespace MonorisEngine.Logic
{


    public class CharacterHealth : IHealth
    {
        float maxBreakGauge;
        int brokenCounter;

        // コンストラクタ
        public CharacterHealth(ref CharacterContext ctx)
        {
            // 各値初期化
            var baseParam = ctx.MyStats.baseParam;
            ctx.stateOfLive.currentHealth = baseParam.maxHP; // HP!!
            ctx.stateOfLive.currentStamina = baseParam.maxStamina; // スタミナ!!
            ctx.stateOfLive.currentGuardGauge = baseParam.maxGuardGauge; // ガードゲージ!!
            ctx.stateOfLive.currentAngerGauge = baseParam.maxAngerGauge; // 怒りゲージ!!
            ctx.stateOfLive.currentSpecialGauge = 0; // スペシャルゲージ!!
            ResetBreakGauge(ref ctx); // ブレイクゲージ!!

            ctx.stateOfLive.currentDizzyBuildUpGauge = 0; // ぴより蓄積値
            ctx.stateOfLive.currentPoisonBuildUpGauge = 0; // 毒蓄積値
            ctx.stateOfLive.currentParalyzeBuildUpGauge = 0; // 麻痺蓄積値
            ctx.stateOfLive.currentBurnBuildUpGauge = 0; // 火傷蓄積値
            ctx.stateOfLive.currentSleepBuildUpGauge = 0; // 睡眠蓄積値

            // サブスク登録
            ctx.Systems.Broadcaster.OnDamaged += TakeDamage;
            ctx.Systems.Broadcaster.OnHappyDelete += OnHappyDelete;
        }



        void TakeDamage(ref CharacterContext ctx, ref DamagedNotification notify)
        {
            // ブレイクゲージを持っている使徒や使いであればブレイクゲージを削る
            if (ctx.MyStats.baseParam.hasBreakGauge)
            {
                // ブレイクゲージ減少値
                float breakGaugeReduce = notify.damage * notify.breakGaugeDamageMult;

                // 業前ならブレイクゲージは2倍削れる
                ctx.stateOfLive.currentBreakGauge -= ctx.battleCtx.Wazamae ? breakGaugeReduce * 2f : breakGaugeReduce;
                Debug.Log($"{ctx.myName}のブレイクゲージを {breakGaugeReduce} 減少！ B_HP：{ctx.stateOfLive.currentBreakGauge}");
            }

            // ジャストガードを喰らったならばジャスガ倍率を適用
            if (ctx.battleCtx.isGotJustGuard)
            {

            }

            // パリィを喰らったならばパリィ倍率を適用
            if (ctx.battleCtx.isGotParry)
            {

            }


            // 実ダメージを適用
            var _baseParam = ctx.MyStats.baseParam;
            ctx.stateOfLive.currentHealth -= notify.damage;
            ctx.stateOfLive.currentGuardGauge -= notify.guardGaugeDamage;
            ctx.stateOfLive.currentStamina -= notify.staminaDamageMult * _baseParam.maxSpecialGauge;
            // 状態異常蓄積値の計算（耐性値 ResistMult が100で完全耐性）
            ctx.stateOfLive.currentDizzyBuildUpGauge +=
                notify.dizzyBuildUpMult * (100f - Mathf.Clamp( _baseParam.dizzyResistMult, 0f, 100f));
            ctx.stateOfLive.currentPoisonBuildUpGauge +=
                notify.poisonBuildUpMult * (100f - Mathf.Clamp(_baseParam.poisonResistMult, 0f, 100f));


            Debug.Log($"{ctx.myName}に {notify.damage} のダメージ！ HP：{ctx.stateOfLive.currentHealth}");


            // HPは0、つまりはハッピーデリート♡♡♡
            if (ctx.stateOfLive.currentHealth <= 0) HappyDeleteRequest(ref ctx);


            // ブレイクしました！
            if (ctx.isAI && ctx.stateOfLive.currentBreakGauge <= 0)
            {
                ctx.battleCtx.isBroken = true;
                ctx.state.isBrakeTransition = true;

                ctx.MySprite.color = Color.blue;
                Debug.Log($"{ctx.myName}: ブレイク状態になりました！_(:3」∠)_");
            }


            // ジャストガード成功ならばリソースを回復
            if (ctx.battleCtx.isSuccessJustGuard)
            {

            }

            // パリィ成功ならばリソースを回復
            if (ctx.battleCtx.isSuccessParry)
            {

            }


            // HPと健康状態の連動
            float HPPercentage = ctx.stateOfLive.currentHealth / Mathf.Clamp(
                ctx.MyStats.baseParam.maxHP, 0.1f, 99999999f);
            if (HPPercentage > 0.6f)
                ctx.stateOfLive.vitality = Vitality.Healthy;
            else if (HPPercentage > 0.3f)
                ctx.stateOfLive.vitality = Vitality.Wounded;
            else if (HPPercentage > 0.1f)
                ctx.stateOfLive.vitality = Vitality.Broken;
            else
                ctx.stateOfLive.vitality = Vitality.NearDeath;


            // ダメージ計算全部終わったので、notify をリセットしておく
            ctx.battleCtx.damagedNotification.Default();

        }



        public void Tick(ref CharacterContext ctx)
        {
            var param = ctx.MyStats.baseParam;

            if (param.hasBreakGauge && ctx.stateOfLive.currentBreakGauge <= maxBreakGauge)
            {
                // 毎フレームブレイクゲージを回復させる
                ctx.stateOfLive.currentBreakGauge += maxBreakGauge * param.healBrakeGaugeMultOneFrame;
            }

            // 状態異常：ポイズン
            if (ctx.stateOfLive.currentPoisonBuildUpGauge >= 100f)
            {
                ctx.stateOfLive.currentPoisonBuildUpGauge = 100f;
                ctx.stateOfLive.isPoison = true;
            }

            // 状態異常：ぴより
            if (ctx.stateOfLive.currentDizzyBuildUpGauge >= 100f)
            {
                ctx.stateOfLive.currentDizzyBuildUpGauge = 100f;
                ctx.state.isDizzy = true;
            }

            // 状態異常の回復
            {

            }

            // ブレイク中のルーティン
            if (ctx.battleCtx.isBroken)
            {
                brokenCounter--;
                if (brokenCounter <= 0)
                {
                    ResetBreakGauge(ref ctx);
                    ctx.battleCtx.isBroken = false;
                    ctx.actionCtx.canAct = true;

                    ctx.MySprite.color = ctx.MyOriginalColor;
                }
            }

            // アーマー中の状態変化
            if (ctx.stateOfLive.isHyperArmorFrame || ctx.stateOfLive.isSuperArmorFrame)
            {
                if (ctx.stateOfLive.isSuperArmorFrame) ctx.MySprite.color = Color.cyan;
                if (ctx.stateOfLive.isHyperArmorFrame) ctx.MySprite.color = Color.yellow;

                // アーマーフラグが折れずに攻擊が終了した場合のお掃除♪
                if (!ctx.state.isAttacking)
                {
                    ctx.stateOfLive.isHyperArmorFrame = false;
                    ctx.stateOfLive.isSuperArmorFrame = false;
                    ctx.MySprite.color = ctx.MyOriginalColor;
                }
            }

            // 毒の状態異常とかをかきこんでいきましょう。
            // いきましょう。

        }


        public void ResetBreakGauge(ref CharacterContext ctx)
        {
            var param = ctx.MyStats.baseParam;
            // ブレイクゲージ復活!!
            if (param.hasBreakGauge)
            {
                ctx.stateOfLive.currentBreakGauge = param.maxHP * param.brokenEnterHPMult; // ブレイクゲージ!!
                brokenCounter = param.brokenDuration;  // カウンターも初期化
            }
            else
            {
                ctx.stateOfLive.currentBreakGauge = float.MaxValue; // ここは後に変更するかも？
                brokenCounter = int.MinValue;
            }

            maxBreakGauge = ctx.stateOfLive.currentBreakGauge; // 気軽に扱えるようメンバ変数にも保存
        }



        private void HappyDeleteRequest(ref CharacterContext ctx)
        {
            ctx.Systems.myBeer.HappyDelete();
        }

        void OnHappyDelete(ref CharacterContext ctx)
        {
            ctx.Systems.Broadcaster.OnDamaged -= TakeDamage;
            ctx.Systems.Broadcaster.OnHappyDelete -= OnHappyDelete;
        }


        // End Of Class
    }

    // End Of Name Space
}
