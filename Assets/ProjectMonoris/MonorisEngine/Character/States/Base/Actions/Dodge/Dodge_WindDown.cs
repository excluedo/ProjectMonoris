using UnityEngine;using MonorisEngine.Core;using MonorisEngine.Defines;


namespace MonorisEngine.States.Base.Actions.Dodge
{
    public class Dodge_WindDown : ActionState
    {
        int dodgeWindDownFrames;

        public Dodge_WindDown(IController controller, ref CharacterContext ctx)
            : base(controller, ref ctx)
        {


        }



        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            // Enterと同時に、他のステートフラグを折る。
            PurifyAndSetState(ref ctx, StateType.DodgeWindDown);
            SetControlState_FreeAll(ref ctx);

            // ドッジの無敵エフェクト終了

            // ドッジ終了モーション

            // ドッジ終了モーション再生フレーム数
            dodgeWindDownFrames = ctx.MyStats.dodgePref.dodgeWindDownFrames;

        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);

            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;

            // 移動入力があればキャンセル（アクション入力は SetControlState_FreeAll で対応済み）
            if (ctx.charaCtx.isTiltMoveStick)
            {
                PurifyAllState(ref ctx);
                return;
            }

            // 終了判定
            if (--dodgeWindDownFrames <= 0)
            {
                PurifyAllState(ref ctx);
                return;
            }


            Play(ref ctx);

        }


        void Play(ref CharacterContext ctx)
        {

            // ＊＊ドッジ終了後モーション

        }


        // End Of Class
    }

    // End Of Name Space
}
