using UnityEngine;using System.Collections.Generic;using MonorisEngine.Directors;
using MonorisEngine.Core;
using MonorisEngine.Defines;

namespace MonorisEngine.Logic
{
    public class DamageResolver : IDamageResolver
    {
        List<ICharacterMonoBeer> dysonTargetList;

        // コンストラクタ
        public DamageResolver()
        {
            dysonTargetList = new List<ICharacterMonoBeer>();

        }


        public DamagedNotification CreateDamageNotification(ref CharacterContext attackerCtx, ref CharacterContext victimCtx)
        {
            // 攻撃の度にお互いのワンショットフラグ＆フレーム数をクリーンにする
            ClearOneShotBattleFlags(ref attackerCtx);
            ClearOneShotBattleFlags(ref victimCtx);

            var setting = attackerCtx.attack.settings[attackerCtx.attack.hitIndex];

            // AttackSetting の基本ダメージ情報
            float damage = setting.damage;
            float staminaDamageMult = setting.resourceReduceMult.staminaReduceMult;
            float breakGaugeDamageMult = setting.resourceReduceMult.breakGaugeReduceMult;
            float specialGaugeDamageMult = setting.resourceReduceMult.specialGaugeReduceMult;
            float guardGaugeDamageMult = setting.resourceReduceMult.guardGaugeReduceMult;
            float poisonBuildUpMult = setting.statusAilmentGainMult.poisonBuildUpMult;
            float paralysisBuildUpMult = setting.statusAilmentGainMult.paralysisBuildUpMult;
            float dizzyBuildUpMult = setting.statusAilmentGainMult.dizzyBuildUpMult;
            float burnBuildUpMult = setting.statusAilmentGainMult.burnBuildUpMult;

            // ＊＊見切り成功ならダメージ倍率プッシュ。
            if (attackerCtx.battleCtx.Wazamae) damage *= 1.5f;

            //
            //  ＊＊防御力などのステータスによる変動も後々ここにいれる
            //

            // 被害対象者が攻擊中なら、各種攻擊やガードのダメージ耐性を適用する
            if (victimCtx.state.isAttacking && victimCtx.currentAttackData != null)
            {
                var mult = victimCtx.currentAttackData.TakenDamageReduceMult;
                damage *= 1 - Mathf.Clamp01(mult.takeDamageMult / 100);
                staminaDamageMult *= mult.staminaReduceMult;
                breakGaugeDamageMult *= mult.breakGaugeReduceMult;
                specialGaugeDamageMult *= mult.specialGaugeReduceMult;
                guardGaugeDamageMult *= mult.guardGaugeReduceMult;
                poisonBuildUpMult *= mult.statusAilmentBuildUpMult;
                paralysisBuildUpMult *= mult.statusAilmentBuildUpMult;
                dizzyBuildUpMult *= mult.statusAilmentBuildUpMult;
                burnBuildUpMult *= mult.statusAilmentBuildUpMult;
            }

            // 一旦ダメージ通知を作り上げる
            DamagedNotification notify = new DamagedNotification
            {
                damage = damage,
                breakGaugeDamageMult = breakGaugeDamageMult,
                staminaDamageMult = staminaDamageMult,
                specialGaugeDamageMult = specialGaugeDamageMult,
                guardGaugeDamage = guardGaugeDamageMult,
                poisonBuildUpMult = poisonBuildUpMult,
                paralysisBuildUpMult = paralysisBuildUpMult,
                dizzyBuildUpMult = dizzyBuildUpMult,
                burnBuildUpMult = burnBuildUpMult,
                isCritical = attackerCtx.battleCtx.Wazamae,

                hitReaction = default,
            };

            victimCtx.battleCtx.damagedNotification = notify; // 被害対象者に持たせる


            // 攻擊をガードした場合
            if (victimCtx.state.isGuarding)
            {
                // ガードの軽減倍率を適用後の notification へ更新（ジャスガの場合は両者の対応フラグを立てる）
                victimCtx.battleCtx.damagedNotification = 
                    victimCtx.Systems.Guard.ApplyGuarded(ref attackerCtx, ref victimCtx);
            }

            // パリィ判定フレーム中（パリィ成功）の場合
            if (victimCtx.battleCtx.isParrying)
            {
                // 両者の　パリィ成功／被パリィ　フラグを立てた上で、パリィ成功の軽減倍率を適用後の notification へ更新
                victimCtx.battleCtx.damagedNotification =
                    victimCtx.Systems.Guard.ApplyParry(ref attackerCtx, ref victimCtx);
            }

            // スーパー・ハイパーアーマー判定
            if (victimCtx.stateOfLive.isHyperArmorFrame || victimCtx.stateOfLive.isSuperArmorFrame)
            {
                var hasAB = attackerCtx.currentAttackData.hasSuperArmorBreak;
                var hasHAB = attackerCtx.currentAttackData.hasHyperArmorBreak;
                // ハイパーアーマー発動中
                if (victimCtx.stateOfLive.isHyperArmorFrame)
                {
                    if (hasHAB) victimCtx.stateOfLive.hasArmorBreak = true; // アーマーブレイク攻擊をもらった
                    else ApplyAllDamageMult(ref victimCtx, 0.1f); // 全リソースダメージを90%軽減
                                                                                       // のけぞり無効は HandleHitReaction にて
                                                                                       // PlayArmorHitEffect();
                }
                // スーパーアーマー発動中
                else if (victimCtx.stateOfLive.isSuperArmorFrame)
                {
                    if (hasAB || hasHAB) victimCtx.stateOfLive.hasArmorBreak = true; // アーマーブレイク攻擊をもらった
                    else ApplyAllDamageMult(ref victimCtx, 0.7f); // 全リソースダメージを30%軽減
                                                                                       // のけぞり無効は HandleHitReaction にて
                                                                                       // PlayArmorHitEffect();

                }
            }

            return notify;
        }


        void ClearOneShotBattleFlags(ref CharacterContext ctx)
        {
            ctx.battleCtx.isGotJustGuard = false;
            ctx.battleCtx.isSuccessJustGuard = false;
            ctx.battleCtx.isGotParry = false;
            ctx.battleCtx.isSuccessParry = false;
            ctx.battleCtx.parryLeanBackFrames = 0;
            ctx.battleCtx.justGuardedStunFrames = 0;
        }


        //public bool IsArmored(ref AssamTea ctx, out bool isHyper)
        //{
        //    isHyper = false;

        //    // 攻擊ステート中かつ攻擊データが存在する場合
        //    if (ctx.state.isAttacking && ctx.currentAttackData != null)
        //    {
        //        var data = ctx.currentAttackData;
        //        int currentFrame = ctx.attack.currentTotalFrames;

        //        // アーマーフレームの範囲内かチェック
        //        if (currentFrame >= data.armorStartFrame && currentFrame <= data.armorEndFrame)
        //        {
        //            if (data.hasHyperArmor)
        //            {
        //                isHyper = true;
        //                return true;
        //            }
        //            if (data.hasSuperArmor)
        //            {
        //                isHyper = false;
        //                return true;
        //            }
        //        }
        //    }

            // 追加でおくすり飲んだらスーパーアーマーになる、とかはここで追加しよう
            // if (ctx.health.hasSuperArmorBuff) return true; みたいな

        //    return false;
        //}


        void ApplyAllDamageMult(ref CharacterContext victimCtx, float mult)
        {
            victimCtx.battleCtx.damagedNotification.damage *= mult;
            victimCtx.battleCtx.damagedNotification.staminaDamageMult *= mult;
            victimCtx.battleCtx.damagedNotification.breakGaugeDamageMult *= mult;
            victimCtx.battleCtx.damagedNotification.specialGaugeDamageMult *= mult;
            victimCtx.battleCtx.damagedNotification.guardGaugeDamage *= mult;
            victimCtx.battleCtx.damagedNotification.dizzyBuildUpMult *= mult;
            victimCtx.battleCtx.damagedNotification.poisonBuildUpMult *= mult;
        }




        public HitReactionRequest CreateHitReaction(ref CharacterContext attackerCtx, ref CharacterContext victimCtx, int hitStop)
        {
            var setting = attackerCtx.attack.settings[attackerCtx.attack.hitIndex];

            if (victimCtx.battleCtx.isTryMikiri) victimCtx.battleCtx.Wazamae = true; // 見切りが成功しました!!　これはすごいことです!!!

            // リコイルフォース　リコリコ（反動）
            float recoilForce = setting.knockbackForce * 0.2f;
            Vector2 recoilVelocity = new Vector2(-attackerCtx.charaCtx.characterDirection * recoilForce, 0f);
            attackerCtx.Systems.Moving.PushVelocityRequest(ref attackerCtx, recoilVelocity, VelocityMode.Add);

            float knockbackDir = GetKnockbackDirection(ref attackerCtx, victimCtx.MyCollider);
            Vector2 finalKnockback = GetKnockbackPower(ref attackerCtx, knockbackDir);

            if (setting.enableDyson)
            {
                DysonSettings dyson = DysonSettings(ref attackerCtx, setting);
                ApplyDysonForce(ref victimCtx, dyson);
                ICharacterMonoBeer enemyBeer = 
                    GameDirector.Instance.GetActiveCharacter(victimCtx.MyCollider);
                dysonTargetList.Add(enemyBeer);
            }

            int attackerDir = attackerCtx.charaCtx.characterDirection; // 攻撃者（自分）の向き
            if (attackerDir == 0) attackerDir = 1;

            // 【自動計算ロジック】ダメージ量に応じて演出を増幅させる
            // 例：ダメージ10を基準(1.0倍)として計算
            var instance = GameDirector.Instance;
            HitReactionRequest notify = new HitReactionRequest()
            {
                //isGuarded = false,
                //isJustGuarded = false,
                //isParried = false,
                //InflictedStunFrames = 0,
                forceVector = finalKnockback,
                knockbackFrames = instance.GetKnockbackDuration(setting.knockbackTime),
                hitStopFrames = hitStop, // ◀みんなでヒットストップの最大値を仲良く共有！
                shakeIntensity = instance.baseShakeIntensity,
                shakeFrames = instance.baseShakeDuration,
                flashFrames = instance.baseFlashDuration,
                disableAerialFreeze = setting.disableAerialFreeze,
                enableAerialSnap = setting.enableAerialSnap,
                inwardPullForce = setting.inwardPullForce,
                aerialYSnapAmount = setting.aerialYSnapAmount,
                snapPivotPosition = new Vector2(setting.aerialSnapPivotOffset.x * attackerDir, setting.aerialSnapPivotOffset.y) +
                    (Vector2)attackerCtx.MyAttackPoint.position,
                enableGroundBounce = attackerCtx.currentAttackData.enableGroundBounce,
                bounceUpwardForce = attackerCtx.currentAttackData.bounceUpwardForce,
            };


            // ジャストガードが決まっていれば
            if (victimCtx.battleCtx.isSuccessJustGuard)
            {
                // ジャスガのヒットストップフレーム数を適用
                notify.Default();
                notify.hitStopFrames = victimCtx.MyStats.guardData.justGuardSuccesStopFrames;
            }

            // パリィが決まっていれば
            if (victimCtx.battleCtx.isSuccessParry)
            {
                // ヒットストップのフレーム数を適用
                notify.Default();
                notify.hitStopFrames = victimCtx.currentAttackData.parryData.parrySuccesStopFrames;

                // 相手にパリィのノックバックを付与
                HitReactionRequest atkNotify = new HitReactionRequest();
                atkNotify.Default();
                atkNotify.forceVector = victimCtx.currentAttackData.parryData.parrySuccessKnockbackPower;
                attackerCtx.battleCtx.damagedNotification.hitReaction = atkNotify;
            }

            // スーパー・ハイパーアーマー判定
            if (victimCtx.stateOfLive.isSuperArmorFrame || victimCtx.stateOfLive.isHyperArmorFrame)
            {
                var hasAB = attackerCtx.currentAttackData.hasSuperArmorBreak;
                var hasHAB = attackerCtx.currentAttackData.hasHyperArmorBreak;

                // ハイパーアーマー発動中
                if (victimCtx.stateOfLive.isHyperArmorFrame && !hasHAB)
                {
                    // ハイパーアーマーによる値の変更
                    notify.enableAerialSnap = false;
                    notify.enableGroundBounce = false;
                }
                // スーパーアーマー発動中
                else if (victimCtx.stateOfLive.isSuperArmorFrame && !hasAB && !hasHAB)
                {
                    // スーパーアーマーによる値の変更
                    notify.enableAerialSnap = false;
                    notify.enableGroundBounce = false;
                }
            }

            return notify;
        }


        float GetKnockbackDirection(ref CharacterContext ctx, Collider2D enemy)
        {
            float horizontalDir = 0;
            var attackPoint = ctx.MyAttackPoint;

            // ノックバックの種類
            switch (ctx.attack.settings[ctx.attack.hitIndex].knockbackType)
            {
                case KnockbackType.Outward:
                    // 自分の左右に吹っ飛ばす
                    horizontalDir = Mathf.Sign(enemy.transform.position.x - attackPoint.transform.position.x);
                    break;

                case KnockbackType.Facing:
                    // 自分の向いている方向に吹っ飛ばす
                    horizontalDir = ctx.charaCtx.characterDirection;
                    break;

                // 自分に寄ってくる方向に吹っ飛ばす
                case KnockbackType.Inward:
                    horizontalDir = -Mathf.Sign(enemy.transform.position.x - attackPoint.transform.position.x);
                    break;
            }

            return horizontalDir;
        }


        Vector2 GetKnockbackPower(ref CharacterContext ctx, float knockbackDir)
        {
            // プレイヤーの向きとスティック入力方向でノックバックパワーが変わる
            float multi;
            var stats = ctx.MyStats;
            var setting = ctx.attack.settings[ctx.attack.hitIndex];

            if (Mathf.Abs(ctx.charaCtx.moveInput.x) >= 0.5f)
            {
                multi = ctx.charaCtx.isCharDirEqualInputDir ?
                    stats.battlePref.strongKnockMult : stats.battlePref.weakKnockMult;
            }
            else
            {
                multi = 1.0f;
            }

            Vector2 kbForce = new Vector2(
                knockbackDir * setting.knockbackForce * multi,
                setting.upwardForce
                );

            return kbForce;
        }


        DysonSettings DysonSettings(ref CharacterContext ctx, AttackSettingSO setting)
        {
            int attackerDir = ctx.charaCtx.characterDirection; // 攻撃者（自分）の向き
            if (attackerDir == 0) attackerDir = 1;

            DysonSettings dyson = new()
            {
                dysonSwitch = true,
                dysonPivot = ctx.MyAttackPoint, // AttackPoint の Transform を取得！Pivot は動的に変化する✧
                dysonPivotOffset = new Vector2(setting.dysonPivotOffset.x * attackerDir, setting.dysonPivotOffset.y),
                dysonPower_X = setting.dysonForce_X,
                dysonPower_Y = setting.dysonForce_Y,
                dysonFrames = setting.StepFrames
            };

            return dyson;
        }


        void ApplyDysonForce(ref CharacterContext enemyCtx, DysonSettings dyson)
        {
            enemyCtx.battleCtx.isApplyDysonForce = true;
            enemyCtx.Systems.Moving.EnableDyson(ref enemyCtx, dyson);
        }


        public void ContinuousDysonVaccum()
        {
            foreach (var enemyBeer in dysonTargetList)
            {
                if (enemyBeer != null)
                {
                    //// 敵のコンポーネント経由で実体の ctx を直接お掃除
                    //enecon.StopDyson();
                    enemyBeer.GetContext.battleCtx.isContinuousDyson = true;
                }
            }

            dysonTargetList.Clear();

        }


        public void ClearDysonTargetList()
        {
            dysonTargetList.Clear();
        }


        // End Of Class
    }

    // End Of Name Space
}
