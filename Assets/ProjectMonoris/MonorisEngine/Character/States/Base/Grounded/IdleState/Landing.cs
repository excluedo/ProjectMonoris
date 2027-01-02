using UnityEngine;
using MonorisEngine.Core;

namespace MonorisEngine.States.Base.Grounded.IdleState
{


    public class Landing : GroundedState
    {

        int landingMotionFrames;
    

        public Landing(IController controller, ref CharacterContext ctx)
            : base(controller, ref ctx)
        {

        }



        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);

            PurifyAndSetState(ref ctx, StateType.Landing);
            SetControlState_LockAll_NonReserve(ref ctx); // 着地中は操作不能。

            ctx.physics.landingVelocityY = 0.0f;

            // ランディング！つまり着地！！
            // 高いところから落ちてすぐに動き出すのは不自然なのでー
            // Landingが生まれました。パチパチ。


            var pref = ctx.MyStats.LandingPref;
            float absVelocity = Mathf.Abs(ctx.physics.landingVelocityY);

            // 着地時の速度に応じてランディング時間を決める。StateOfLiveは立上りやダメージリアクション等々のステートで利用。
            if (absVelocity <= pref.fearlessVelocity)
            {
                ctx.stateOfLive.landing = LandingIntensity.SmartLanding;
                ctx.stateOfLive.standUp = StandUpSpeed.SmartStandUp; 
            }
            else if (absVelocity <= pref.terryfyingVelocity)
            {
                ctx.stateOfLive.landing = LandingIntensity.StableLanding;
                ctx.stateOfLive.standUp = StandUpSpeed.StableStandUp; 
            }
            else if (absVelocity <= pref.painfulVelocity)
            { 
                ctx.stateOfLive.landing = LandingIntensity.PainfulLanding; 
                ctx.stateOfLive.standUp = StandUpSpeed.PainfulStandUp; 
            }
            else if (absVelocity <= pref.toDeadVelocity)
            {
                ctx.stateOfLive.landing = LandingIntensity.MiraculousLanding;
                ctx.stateOfLive.standUp = StandUpSpeed.MiraculousStandUp;
            }
            else
            {
                ctx.stateOfLive.landing = LandingIntensity.HollyShitLanding;
                ctx.stateOfLive.standUp = StandUpSpeed.HollyShitStandUp; 
            }


            // 着地モーションの大きさに伴いアクションを数フレーム止める、の準備。
            landingMotionFrames = ctx.stateOfLive.landing switch
            {
                LandingIntensity.SmartLanding => pref.smartLandingFrames,
                LandingIntensity.StableLanding => pref.stableLandingFrames,
                LandingIntensity.PainfulLanding => pref.painfulLandingFrames,
                LandingIntensity.MiraculousLanding => pref.MiraculousLandingFrames,
                LandingIntensity.HollyShitLanding => pref.hollyShitLandingFrames,
                _ => 0
            };


            // とりまモーション変更？

            Play(ref ctx);
        }




        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);

            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;

            // スリップや動く床などで宙に浮いた
            if (ctx.state.isGrounded == false)
            {
                // ステート終了！
                ctx.actionCtx.canAct = true;
                ctx.actionCtx.canMove = true;
                PurifyAllState(ref ctx);

                // リザーブアクションがあれば実行してリターン
                if (CheckCanActionReserve(ref ctx))
                {
                    ExecuteLatestReservation(ref ctx);
                }

                return;
                
            }
           


            Play(ref ctx);



            if (landingMotionFrames > 0)
            {
                // 着地中。操作不能。
                landingMotionFrames--;
                return;
            }
            else
            {
                // 着地おわり。立上りもちょい操作不能入ります。
                PurifyAndSetState(ref ctx, StateType.StandingUp);
            }

        }



        void Play(ref CharacterContext ctx)
        {
            


            // 対応するモーション再生


        }



    }

}
