using UnityEngine;using MonorisEngine.Core;

namespace MonorisEngine.States.Base.Actions.Attack
{
    public class Attack_WindDown : ActionState
    {
        public Attack_WindDown(IController controller, ref CharacterContext ctx)
            : base(controller, ref ctx)
        {

        }



        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            // Enterと同時に、他のステートフラグを折る。
            PurifyAndSetState(ref ctx, StateType.AttackWindDown);
            SetControlState_FreeAll(ref ctx);

            // アタックの終了！
            ctx.Systems.Attack.FinalizeAttack(ref ctx);

            // 向きのアップデート（逆方向入力でキャンセルした時のため）
            ctx.Systems.Moving.CheckCharacterDir(ref ctx);


            // 大剣が直剣になるエフェクトを呼び出す？
            // 攻撃の終わりにやりたいことを書こう


            //ctx.state.isAttackWindDown = false; ◀本当はこう書くべきなんだろうけど。とりま全フラグ折ります↓
            PurifyAllState(ref ctx);


            Play(ref ctx);
        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);

            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;


            Play(ref ctx);


            PurifyAllState(ref ctx); // 全ステートフラグを折ってBaseStateに次のステートを決めてもらう

        }



        void Play(ref CharacterContext ctx)
        {
           
        }

    }

}
