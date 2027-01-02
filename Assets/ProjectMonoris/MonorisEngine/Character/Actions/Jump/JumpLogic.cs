using UnityEngine;using MonorisEngine.Core;using MonorisEngine.Defines;


namespace MonorisEngine.Logic
{
    /// <summary>
    /// 注意：ステートの SetControlMode でアクション実行不可にしないとジャンプ初動の jumpMomentum が上手く機能しません。
    /// </summary>
    public class JumpLogic : IJump
    {

        float jumpStart_Y;
        int jumpMomentumCounter;

        // コンストラクタ
        public JumpLogic()
        {

        }


        public bool TryJump(ref CharacterContext ctx)
        {

            if (ctx.state.isGrounded) return true; // 地上だといつでもジャンプできる

            else if (!TryDoubleJump(ref ctx)) // 空中ジャンプができるか

                return false; // 空中ジャンプできません

            else 

                return true; // 空中ジャンプできます！

        }


        public bool TryDoubleJump(ref CharacterContext ctx)
        {
            if (ctx.actionCtx.currentJumpCount < ctx.MyStats.jumpPref.maxJumpCount 
                && ctx.actionCtx.canJumpInAir)
                return true;
            else
                return false;
        }



        public void JumpInitialization(ref CharacterContext ctx)
        {
            // ジャンプを起動した自身のボタン入力を先行予約させないようクリア！
            ctx.Systems.BufferInput.ClearReservation(ref ctx);

            ctx.actionCtx.currentJumpCount++;

            // ジャンプ回数の制限
            if (ctx.actionCtx.currentJumpCount >= ctx.MyStats.jumpPref.maxJumpCount)
            {
                ctx.actionCtx.canJumpInAir = false;
            }

            jumpStart_Y = ctx.physics.position.y;
            jumpMomentumCounter = ctx.MyStats.jumpPref.jumpMomentumFrames;
            ctx.actionCtx.isJumpOffering = true; // ジャンプ中フラグ
            ctx.state.isGrounded = false;
            ctx.actionCtx.isJumpMomentum = true; // ジャンプ初動フラグ
            ctx.state.isCoyoteEligible = false;  // コヨーテジャンプ資格フラグを折る（2段ジャンプがコヨーテにならないように）
            ctx.actionCtx.canBufferInput = true; // BaseState にリザーブ取得を依頼

            // すぐドッジできる　＋　空中ドッジ権を回復
            ctx.Systems.Dodge.PurgeDodgeCoolDown(); // ドッジクールダウンタイマーを０にする
            ctx.actionCtx.canDodgedInAir = true;

            // 空中コンボ権の復活
            if (!ctx.state.isGrounded) ctx.Systems.AttackHandler.AerialLimitReset(ref ctx);

            // 上昇速度を付与
            ctx.Systems.Moving.PushVelocityRequest(
               ref ctx, ctx.MyStats.jumpPref.jumpForce, VelocityMode.SetVerticalOnly
               );

            ctx.Systems.Broadcaster.BroadcastActionEnter(ref ctx, ActionType.Jump); // 開始通知
        }


        public  void TickJump(ref CharacterContext ctx)
        {
            if (ctx.actionCtx.isJumpMomentum)
            {
                if (--jumpMomentumCounter <= 0)
                {
                    ctx.actionCtx.isJumpMomentum = false;
                }
            }
            else
            {
                TickJumpRising(ref ctx);
            }
        }


        // ジャンプ押しっぱ上昇
        void TickJumpRising(ref CharacterContext ctx)
        {
            var pref = ctx.MyStats.jumpPref;

            float currentHeight = ctx.physics.position.y - jumpStart_Y;

            // StatsのJumpForceが小さすぎてMinJumpHeightに届かない場合にジャンプを終わらせる
            // ・・・そんなことある？？
            if (ctx.physics.currentVelocity.y < 0)
            {
                FinalizeJump(ref ctx);
                return;
            }

            // 最高高度に達するかジャンプボタンを離すかでジャンプ終了
            if (currentHeight >= pref.maxJumpHeight || !ctx.charaCtx.isJumpPress)
            {
                FinalizeJump(ref ctx);
                return;
            }

            // ボタンを押し続けている間は、上昇重力を軽減
            if (currentHeight > pref.minJumpHeight && ctx.charaCtx.isJumpPress)
            {
                Debug.Log("じゃんぷらいじんぐ とあああああ！！");
                ctx.Systems.Gravity.PushGravityRequest(
                    ref ctx, ctx.MyStats.gravityPref.risingGravity * pref.risingGravityMult);
            }
        }


        // ライジング中はこれを使って下さい。
        public void ApplyRisingForce(ref CharacterContext ctx)
        {
            Debug.Log("ApplyRisingForce");
            ctx.Systems.Moving.PushVelocityRequest(
                    ref ctx, 0, ctx.MyStats.jumpPref.jumpKnockUpForce,
                    VelocityMode.Add
                    );
        }

        // ライジング終了時、ジャンプ終了時に使って下さい。
        public void ApplyJumpEndVerticalMulti(ref CharacterContext ctx)
        {
            Debug.Log("ApplyJumpEndVerticalMulti");
            ctx.Systems.Moving.PushVelocityRequest(
                    ref ctx, ctx.physics.currentVelocity.y * ctx.MyStats.jumpPref.jumpEndGravity,
                    VelocityMode.SetVerticalOnly
                    );
        }


        public bool HasJumpMomentumReserve(ref CharacterContext ctx)
        {
            if (ctx.actionCtx.isJumpOffering && !ctx.actionCtx.isJumpMomentum)
            {
                if (ctx.reservation.reservedAction != ReservedAction.None) return true;
            }

            return false;
        }


        public void FinalizeJump(ref CharacterContext ctx)
        {
            ctx.actionCtx.isJumpOffering = false;
            ctx.actionCtx.isJumpMomentum = false;
            ctx.state.isJumpFloating = false;
            ctx.state.isJumpRising = false;
            ctx.actionCtx.canBufferInput = false;
            ApplyJumpEndVerticalMulti(ref ctx);
            ctx.Systems.Broadcaster.BroadcastActionFinalize(ref ctx, ActionType.Jump); // 終了通知
        }

    }

}
