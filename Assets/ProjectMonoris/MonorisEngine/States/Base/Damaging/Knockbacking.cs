using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;
using MonorisEngine.States.Base;

namespace MonorisEngine.States.Base.Damaging
{

    public class Knockbacking : BaseState
    {


        public Knockbacking(IController controller, ref CharacterContext ctx)
          : base(controller, ref ctx)
        {

        }


        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            PurifyAndSetState(ref ctx, StateType.Knockbacking); // ステートのロック
            SetControlState_LockAll_CatchReserve(ref ctx);

            // ノックバックフォースを与える
            Debug.Log($"{ctx.myName} にノックバックフォースを与えます。=> {ctx.battleCtx.knockbackForce}");
            ctx.Systems.Moving.PushVelocityRequest(ref ctx, ctx.battleCtx.knockbackForce, VelocityMode.Set);

            Play(ref ctx);
        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);
            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;

            // ノックバックフォースで空中に浮いたらノックアップステートへ遷移
            if (ctx.physics.currentVelocity.y > 0.1f)
            {
                // [ブレイクゲージを持っていない（ザコ敵）] もしくは [ブレイク状態] [ぴより状態] でなければ ノックアップ にならない
                if (!ctx.MyStats.baseParam.hasBreakGauge ||
                    ctx.battleCtx.isBroken || ctx.state.isDizzy)
                {
                    PurifyAndBroadcast(ref ctx, StateType.KnockUpping);
                    return;
                }
            }

            // ノックバック中のオリジナル摩擦
            ctx.physics.currentVelocity.x *= 0.9f;

            Play(ref ctx);

        }




        void Play(ref CharacterContext ctx)
        {
            if (ctx.battleCtx.isBroken)
            {
                // ブレイク中のノックバックモーション
            }
            else
            {
                // ノックバックモーション（合計をノックバックフレームで割って遷移？）
            }

            ctx.battleCtx.knockbackCounter--;

            // ノックバック終了
            if (ctx.battleCtx.knockbackCounter < 0)
            {
                ctx.state.isKnockbacking = false;

                if (ctx.battleCtx.isGotParry && ctx.battleCtx.leanBackCounter > 0)
                {
                    PurifyAndBroadcast(ref ctx, StateType.LeanBacking);
                    return;
                }

                if (ctx.battleCtx.isGotJustGuard && ctx.battleCtx.justGuardedStunFrames > 0)
                {
                    PurifyAndBroadcast(ref ctx, StateType.Stunning);
                    return;
                }

                PurifyAllState(ref ctx);
                ExecuteLatestReservation(ref ctx); // リザーブがあれば実行
                return;
            }

        }

        // End Of Class
    }

    // End Of Name Space
}

