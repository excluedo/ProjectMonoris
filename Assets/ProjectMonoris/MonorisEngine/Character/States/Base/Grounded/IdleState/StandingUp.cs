using UnityEngine;using MonorisEngine.Core;

namespace MonorisEngine.States.Base.Grounded.IdleState
{

    public class StandingUp : GroundedState
    {

        int standUpMotionFrames;
        int canNotActionFrames;

        public StandingUp(IController controller, ref CharacterContext ctx)
            : base(controller, ref ctx)
        {

        }



        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);

            PurifyAndSetState(ref ctx, StateType.StandingUp);
            SetControlState_LockAll_NonReserve(ref ctx);  // 立ち上がるのです…!!
            SetCharacterInvincible(ref ctx, true);  // 立ち上がり中は無敵


            var pref = ctx.MyStats.StandUpPref;

            // 立ち上がるまでのフレーム数
            standUpMotionFrames = ctx.stateOfLive.standUp switch
            {
                StandUpSpeed.SmartStandUp => pref.smartStandUpFrames,
                StandUpSpeed.StableStandUp => pref.stableStandUpFrames,
                StandUpSpeed.PainfulStandUp => pref.painfulStandUpFrames,
                StandUpSpeed.MiraculousStandUp => pref.miraculousStandUpFrames,
                StandUpSpeed.HollyShitStandUp => pref.hollyShitStandUpFrames,
                _ => 0
            };

            // 操作可能になるまでのフレーム数
            canNotActionFrames = ctx.stateOfLive.standUp switch
            {
                StandUpSpeed.SmartStandUp => pref.smartCanNotMoveFrames,
                StandUpSpeed.StableStandUp => pref.stableCanNotMoveFrames,
                StandUpSpeed.PainfulStandUp => pref.painfulCanNotMoveFrames,
                StandUpSpeed.MiraculousStandUp => pref.miraculousCanNotMoveFrames,
                StandUpSpeed.HollyShitStandUp => pref.hollyShitCanNotMoveFrames,
                _ => 0
            };

            Play(ref ctx);
        }




        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);

            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;



            Play(ref ctx);



            // 合計モーションフレーム
            if (standUpMotionFrames > 0) standUpMotionFrames--;


            // スリップや動く床などで宙に浮いた
            if (ctx.state.isGrounded == false)
            {
                ResetStandUppingPosture(ref ctx);
                return;
            }

            // 立上りモーション終了
            if (standUpMotionFrames <= 0)
            {
                ResetStandUppingPosture(ref ctx);
                return;
            }

            // 操作不能フレーム
            if (canNotActionFrames > 0) 
            {
                canNotActionFrames--;
                return;
            }

            // 操作不能フレーム終了
            else if (canNotActionFrames <= 0)
            {
                ResetStandUppingPosture(ref ctx);

                // リザーブアクションがあれば実行してリターン。
                if (CheckCanActionReserve(ref ctx))
                {
                    ExecuteLatestReservation(ref ctx);
                    return;
                }
            }

            // スティック入力があれば終了
            if (ctx.Systems.Moving.IsTiltMoveStick(ref ctx))
            {
                ResetStandUppingPosture(ref ctx);
                return;
            }

        }



        void Play(ref CharacterContext ctx)
        {
           

           


            // ＊＊＊立上りモーション


        }


        // 終了処理
        void ResetStandUppingPosture(ref CharacterContext ctx)
        {
            // 動けるようにするのを忘れずに！
            ctx.actionCtx.canAct = true;
            ctx.actionCtx.canMove = true;
            SetCharacterInvincible(ref ctx, false);  // 無敵解除
            PurifyAllState(ref ctx);
        }

    }

}
