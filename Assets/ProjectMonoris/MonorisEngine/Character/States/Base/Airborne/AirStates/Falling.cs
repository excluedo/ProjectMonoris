using UnityEngine;using System.Collections.Generic;using MonorisEngine.Core;


namespace MonorisEngine.States.Base.Airborne.AirStates
{
    public class Falling : AirborneState
    {

        List<RaycastHit2D> groundCastResults;


        public Falling(IController controller, ref CharacterContext ctx)
            : base(controller, ref ctx)
        {
            groundCastResults = new List<RaycastHit2D>();
        }

        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);

            PurifyAndSetState(ref ctx, StateType.Falling);
            SetControlState_FreeAll(ref ctx);


            
           

            Play(ref ctx);
        }


        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);

            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;

            if (ctx.actionCtx.coyoteFrameCounter >= 0) 
                //Debug.Log($"{ctx.MyCollider.name}:{GetType().Name}: coyoteFrameCounter = {ctx.actionCtx.coyoteFrameCounter}");


            // 地面が近くなればステートチェンジ
            if (CheckIsNearGround(ref ctx))
            {
            Debug.Log($"CheckIsNearGround : {CheckIsNearGround(ref ctx)}");
                PurifyAndSetState(ref ctx, StateType.NearGround);
                return;
            }


            Play(ref ctx);

        }


        void Play(ref CharacterContext ctx)
        {
            // 空中方向転換
            CheckAndUpdateDirection(ref ctx);
        }


        bool CheckIsNearGround(ref CharacterContext ctx)
        {
            return ctx.Systems.GroundAABB.GetClosestFloorDistanceY
                <= ctx.MyStats.LandingPref.NearGroundDistance;
        }

    }

}
