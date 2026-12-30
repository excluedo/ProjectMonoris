using UnityEngine;using MonorisEngine.Core;using MonorisEngine.Defines;
using MonorisEngine.States.Base.Actions;



namespace MonorisEngine.States.Base.Actions.Attack
{
    public class Attack_FollowThrough : ActionState
    {
        public Attack_FollowThrough(IController controller, ref CharacterContext ctx)
            : base(controller, ref ctx)
        {

        }



        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            // Enterと同時に、他のステートフラグを折る。
            PurifyAndSetState(ref ctx, StateType.AttackFollowThrough);
            SetControlState_FreeAll(ref ctx);

            Play(ref ctx);
        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);

            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;


            // 物理物理！！
            ctx.Systems.Moving.CalculateBaseMove(ref ctx);
            

            // フォロースルーまで完全終了！おつかれさまでした。
            if (ctx.attack.currentTotalFrames >= ctx.attack.totalAttackFrames)
            {
                PurifyAndSetState(ref ctx, StateType.AttackWindDown);
                Broadcast(ref ctx, StateType.AttackWindDown);
                return;
            }

           


            Play(ref ctx);


        }



        void Play(ref CharacterContext ctx)
        {

            // スマッシュでのキャンセル
            if (ctx.charaCtx.isSmashPress)
            {
                ctx.Systems.Attack.FinalizeAttack(ref ctx);
                PurifyAndSetState(ref ctx, StateType.SmashStartup);
                Broadcast(ref ctx, StateType.SmashStartup); // 即実行！
                return;
            }


            // ニューアタックでキャンセル
            if (ctx.reservation.reservedAction == ReservedAction.Attack)
            {
                ctx.Systems.AttackHandler.GetAttackData(ref ctx); // 次の技データを取得
                PurifyAndSetState(ref ctx, StateType.Attacking); // フラグを全部折ってから立てる（お約束）
                Broadcast(ref ctx, StateType.Attacking); // 即実行！
                return;
            }


            // スコープでのキャンセル
            if (ctx.charaCtx.isGearDown)
            {
                PurifyAndSetState(ref ctx, StateType.RangedWPScoping);
                return;
            }


            // 移動でもキャンセルできるんです
            if (ctx.Systems.Moving.IsTiltMoveStick(ref ctx))
            {
                PurifyAndSetState(ref ctx, StateType.AttackWindDown);
                Broadcast(ref ctx, StateType.AttackWindDown);
                return;
            }



            // フォロースルーモーション

            // BaseStateでアクションが起こるまで

            // ここで歩行可能にするのも良いね。　◀しました。

        }

        // End Of Class
    }

    // End Of Name Space
}
