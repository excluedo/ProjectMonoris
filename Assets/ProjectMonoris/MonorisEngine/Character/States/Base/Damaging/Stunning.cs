using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;

namespace MonorisEngine.States.Base.Damaging
{
    public class Stunning : BaseState
    {
        int stunCounter;
        float startHeight;

        public Stunning(IController controller, ref CharacterContext ctx) : base(controller, ref ctx)
        {

        }


        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            PurifyAndSetState(ref ctx, StateType.Stunning); // ステートのロック
            SetControlState_LockAll_NonReserve(ref ctx); // スタン中は行動不能

            // 空中なら、最初の高さを記録しておく（一定以上の高さから落ちたらバウンドさせる）
            if (!ctx.state.isGrounded) startHeight = ctx.physics.position.y;

            var stats = ctx.MyStats;

            stunCounter = Mathf.Max(0, Mathf.RoundToInt(
                ctx.battleCtx.justGuardedStunFrames * (1 - stats.baseParam.stunResistMult / 100)));

            // スタン開始演出
            ctx.MySprite.color = Color.blue;

            Play(ref ctx);
        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);
            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;

            Play(ref ctx);

        }


        void Play(ref CharacterContext ctx)
        {
            stunCounter--;

            // カウンターが 0、かつ接地状態なら状態異常復帰ステートへ（空中なら落下するまで終わらせない）
            if (stunCounter < 0 && ctx.state.isGrounded)
            {
                // スタン終了からスタン復帰ステートへ
                if (ctx.state.isHitStopping == false)
                {
                    ctx.MySprite.color = ctx.MyOriginalColor;
                    PurifyAndSetState(ref ctx, StateType.AilmentWindDown);
                    return;
                }
            }

            if (ctx.charaCtx.justGroundingFrame)
            {
                // 身長の2倍の高さから落ちたらバウンドさせる
                if (startHeight - ctx.physics.position.y > ctx.physics.localScale.y * 2)
                {
                    ctx.MySprite.color = ctx.MyOriginalColor;
                    ctx.Systems.Moving.PushVelocityRequest(ref ctx, 20f, VelocityMode.SetVerticalOnly); // ＊＊ここあとで修正
                    PurifyAndSetState(ref ctx, StateType.KnockUpping);
                    return;
                }
            }

        }


        // End Of Class
    }

    // End Of Name Space
}
