using UnityEngine;using MonorisEngine.Core;using MonorisEngine.Defines;


namespace MonorisEngine.Logic
{

    public class HandleHitReaction : IHitReaction
    {

        Vector2 knockbackForce;
        float shakeIntensity;

        int hitStopCounter; // ヒットストップ＆ヒットシェイク共通のカウンター
        int knockbackCounter; // ヒットストップ明けの、ノックバックカウンター
        int leanBackCounter; // リーンバック（のけぞり）カウンター
        int flashCounter; // 被弾フラッシュ（発光？）のカウンター

        int aerialFreezeCounter; // 被弾時の滞空時間カウンター
        bool disableAerialFreeze;
        float inwardPullForce;
        float aerialYSnapAmount;
        Vector2 snapPivotPosition;
        bool enableGroundBounce;
        float bounceUpwardForce;

        int totalShakeFrames;
        int shakeErapsed;



        public HandleHitReaction(ref CharacterContext ctx)
        {
            ctx.Systems.Broadcaster.OnDamaged += HitReactionRequest;
            ctx.Systems.Broadcaster.OnHappyDelete += OnHappyDelete;
        }


        void HitReactionRequest(ref CharacterContext ctx, ref DamagedNotification notify)
        {

            HitReactionRequest reaction = notify.hitReaction;

            if (ctx.battleCtx.isBroken) reaction.knockbackFrames *= 2; // ブレイク中はノックバック時間倍増

            if (notify.hitReaction.hitStopFrames > 0 && !ctx.battleCtx.isAttackerHitStop) ctx.state.isHitStopping = true;
            if (notify.hitReaction.shakeFrames > 0) ctx.battleCtx.isHitShaking = true;
            if (notify.hitReaction.flashFrames > 0) ctx.battleCtx.isHitFlashing = true;

            // まだノックバックはさせない（ヒットストップ後にノックバックさせる）
            ctx.state.isKnockbacking = false;
            //hasKnocked = false;

            hitStopCounter = reaction.hitStopFrames;
            shakeIntensity = reaction.shakeIntensity;
            flashCounter = reaction.flashFrames;
            knockbackForce = reaction.forceVector;
            knockbackCounter = reaction.knockbackFrames;
            leanBackCounter = ctx.battleCtx.parryLeanBackFrames;
            disableAerialFreeze = reaction.disableAerialFreeze;
            inwardPullForce = reaction.inwardPullForce;
            aerialYSnapAmount = reaction.aerialYSnapAmount;
            snapPivotPosition = reaction.snapPivotPosition;
            enableGroundBounce = reaction.enableGroundBounce;
            bounceUpwardForce = reaction.bounceUpwardForce;

            totalShakeFrames = Mathf.Max(1, reaction.shakeFrames); // 合計値を保持
            shakeErapsed = 0;

            // パリィを喰らっていたらノックバック時間を固定値にする（その後のリーンバックに繋げる）
            if (ctx.battleCtx.isGotParry) knockbackCounter = 3;

            // エアリアル被弾時に滞空タイマーをセット
            if (!ctx.state.isGrounded) // アタッカー以外に適用
            {
                if (disableAerialFreeze)
                {
                    // エアリアルフリーズしないフラグがONならフリーズカウントをリセット、フリーズをパージする
                    aerialFreezeCounter = 0;
                    ctx.actionCtx.verticalMovePercentage = 1f;
                }
                else
                {
                    // そうでなければフリーズカウントをセット！
                    aerialFreezeCounter = ctx.MyStats.gravityPref.aerialFreezeFrames;
                }
            }

            // スナップ設定があればスナップ移動させる
            if (reaction.enableAerialSnap && (aerialYSnapAmount > 0 || inwardPullForce > 0))
            {
                float newX = ctx.physics.position.x;
                float newY = ctx.physics.position.y;

                // スナップ地点へ吸着
                float targetX = inwardPullForce > 0 ? snapPivotPosition.x : newX;
                float targetY = aerialYSnapAmount > 0 ? snapPivotPosition.y : newY;
                newX = Mathf.MoveTowards(ctx.physics.position.x, targetX, inwardPullForce * Time.deltaTime);
                newY = Mathf.MoveTowards(ctx.physics.position.y, targetY, aerialYSnapAmount * Time.deltaTime);

                // 座標を直接上書き更新
                Debug.Log($"{ctx.myName}: AerialSnap!! position change [{ctx.physics.position}] => [{newX}, {newY}]");
                ctx.Systems.myBeer.ChangeMyPosition(
                    new Vector2(newX - ctx.physics.position.x, newY - ctx.physics.position.y));
                //ctx.physics.position = new Vector2(newX, newY);
            }

            // 地面激突でバウンドさせる
            if (enableGroundBounce)
            {
                Debug.Log($"{ctx.myName}: Ground Bounce Flug ON");
                ctx.battleCtx.applyGroundBounce = true;
                ctx.battleCtx.bounceUpwardForce = bounceUpwardForce;
            }
            else
            {
                // バウンドさせない攻擊のときは、ちゃんと判定をリセットする
                ctx.battleCtx.applyGroundBounce = false;
            }


            // あとは ヒットストップ・ノックバック等のステートに丸投げ
            ctx.battleCtx.hitStopCounter = hitStopCounter;
            ctx.battleCtx.knockbackCounter = knockbackCounter;
            ctx.battleCtx.leanBackCounter = leanBackCounter;
            ctx.battleCtx.knockbackForce = knockbackForce;

            // HitRection の中身は全部コピー済みなので本尊をリセット
            reaction.Default();

        }


        public void Tick(ref CharacterContext ctx)
        {

            if (ctx.battleCtx.isHitFlashing == true) FlashRoutine(ref ctx);
            if (ctx.battleCtx.isHitShaking == true) ShakeSpriteRoutine(ref ctx);

            if (ctx.state.isHitStopping) return; // ヒットストップ中は以下のノックバックループへは入らない

            // エアリアル被弾時の滞空フリーズ
            if (aerialFreezeCounter > 0)
            {
                aerialFreezeCounter--;
                ctx.actionCtx.verticalMovePercentage = 0f;

                // カウンターが０になるか吹き飛ばし攻擊でフリーズ解除
                if (aerialFreezeCounter == 0)
                {
                    ctx.actionCtx.verticalMovePercentage = 1f;
                }
            }

        }


        void ApplyAerialKnockbackForce(ref CharacterContext ctx)
        {
            Debug.Log($"{ctx.MyCollider.name} にノックバックフォースを与えます。=> {knockbackForce}");
            ctx.Systems.Moving.PushVelocityRequest(ref ctx, knockbackForce, VelocityMode.Set);
        }



        void LeanBackRoutine(ref CharacterContext ctx)
        {
            leanBackCounter--;

            if (leanBackCounter <= 0)
            {
                ctx.state.isLeanBacking = false; // のけぞり硬直終了
            }
        }



        void FlashRoutine(ref CharacterContext ctx)
        {
            ctx.MySprite.color = ctx.MyStats.battlePref.hitFlashColor;
            //_sprite.color = Color.white * 2.0f; // ◀発光させるのもアリ

            flashCounter--;

            if (flashCounter <= 0)
            {
                ctx.battleCtx.isHitFlashing = false;
                ctx.MySprite.color = ctx.MyOriginalColor;
            }
        }


        void ShakeSpriteRoutine(ref CharacterContext ctx)
        {
            shakeErapsed++;

            float progress = (float)shakeErapsed / totalShakeFrames;
            float currentIntensity = Mathf.Lerp(shakeIntensity, 0f, progress);

            float x = Random.Range(-1.0f, 1.0f) * currentIntensity;
            float y = Random.Range(-1.0f, 1.0f) * currentIntensity;

            ctx.MySprite.transform.localPosition = new Vector3(x, y, 0f);

            if (shakeErapsed >= totalShakeFrames)
            {
                ctx.MySprite.transform.localPosition = Vector3.zero; // スプライトの位置をもどす
                ctx.battleCtx.isHitShaking = false;
            }

        }



        void OnHappyDelete(ref CharacterContext ctx)
        {
            ctx.Systems.Broadcaster.OnDamaged -= HitReactionRequest;
            ctx.Systems.Broadcaster.OnHappyDelete -= OnHappyDelete;
        }

        // End Of Class
    }

    // End Of Name Space
}
