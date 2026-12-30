using UnityEngine;using MonorisEngine.Core;using MonorisEngine.Defines;


namespace MonorisEngine.States.Base.Actions.Attack
{
    public class Smash_Startup : ActionState
    {

        int chargeStartFrame; // チャージ状態になるまでのフレーム
        int chargeThresholdFrames; // チャージ完了になるまでのフレーム
        int chargedHoldingFrames; // チャージ完了を維持できるフレーム
        bool isSmashMisfire;


        public Smash_Startup(IController controller, ref CharacterContext ctx)
            : base(controller, ref ctx)
        {

        }


        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            // Enterと同時に、他のステートフラグを折る。
            PurifyAndSetState(ref ctx, StateType.SmashStartup);
            SetControlState_MoveOnly_NonReserve(ref ctx); // canAct = false となり、BaseState にて入力はリザーブされるようになるよ

            chargeStartFrame = ctx.MyStats.battlePref.chargeStartFrames;
            chargeThresholdFrames = ctx.MyStats.battlePref.chargeThresholdFrames;
            chargedHoldingFrames = ctx.MyStats.battlePref.chargedHoldingFrames;

            ctx.battleCtx.isBeforeCharging = true;
            ctx.battleCtx.isCharging = false;
            ctx.battleCtx.isCharged = false;
            isSmashMisfire = false;


            // 直剣から大剣への武器の切り替え
            // キラキラエフェクト（実体化はボタンを離した瞬間）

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
            // ジャンプかドッジでいつでもキャンセル可
            if (ctx.charaCtx.isDodgeDown || ctx.charaCtx.isJumpDown)
            {
                ctx.Systems.BufferInput.CatchBufferInput(ref ctx);
                ExecuteLatestReservation(ref ctx);
                return;
            }


            if (ctx.charaCtx.isSmashPress || ctx.battleCtx.isBeforeCharging)
            {
                // ボタンを押している間はVelocity & GravityをMulti
                ctx.physics.currentVelocity.x *= ctx.MyStats.movingPref.chargingHolizontaMoveMult;
                ctx.physics.currentVelocity.y *= ctx.MyStats.movingPref.chargingVerticaMoveMult;
                ctx.physics.currentGravity *= ctx.MyStats.gravityPref.chargingGravityMult;
            }



            //////                                                                        ///////
            ////                                                                                  /////
            ////                      Charged Smash as Our Future !!!!                     /////
            ////                                                                               /////  
            //////                                                                   ////////


            // 0 になるとチャージスタート　　٩(๑òωó๑)۶
            if (ctx.battleCtx.isBeforeCharging)
            {
                chargeStartFrame--;
                if (chargeStartFrame < 0)
                {
                    // チャージ開始前にボタンを離していたらノーマルスマッシュ発動
                    if (!ctx.charaCtx.isSmashPress || ctx.charaCtx.isSmashRelease)
                    {
                        // コンボデータがなければアタックデータを取得
                        if (ctx.currentAttackData == null)
                        {
                            ctx.Systems.AttackHandler.GetSmashData(ref ctx);
                        }
                        ctx.actionCtx.currentAction = ReservedAction.Smash;
                        PurifyAndSetState(ref ctx, StateType.Attacking);
                        Broadcast(ref ctx, StateType.Attacking);
                        ctx.Systems.Broadcaster.BroadcastActionEnter(ref ctx, ActionType.Smash);
                        return;
                    }

                    Debug.Log($"{ctx.myName}: charging...");
                    ctx.battleCtx.isBeforeCharging = false;
                    ctx.battleCtx.isCharging = true;
                    ctx.Systems.Broadcaster.BroadcastActionEnter(ref ctx, ActionType.Charging);
                }
                else
                {
                    MikiriWazamae(ref ctx, true);
                }
            }

            // チャージ中......
            if (ctx.battleCtx.isCharging)
            {
                // チャージ中にボタンを離すと通常スマッシュ
                if (ctx.charaCtx.isSmashRelease)
                {
                    if (ctx.currentAttackData == null)
                    {
                        ctx.Systems.AttackHandler.GetSmashData(ref ctx);
                    }
                    ctx.actionCtx.currentAction = ReservedAction.Smash;
                    PurifyAndSetState(ref ctx, StateType.Attacking);
                    Broadcast(ref ctx, StateType.Attacking);
                    ctx.Systems.Broadcaster.BroadcastActionEnter(ref ctx, ActionType.Smash);
                    return;
                }

                chargeThresholdFrames--;
                if (chargeThresholdFrames < 0)
                {
                    Debug.Log($"{ctx.myName}: charged!!!");
                    ctx.battleCtx.isCharging = false;
                    ctx.battleCtx.isCharged = true;
                    ctx.Systems.Broadcaster.BroadcastActionEnter(ref ctx, ActionType.ChargeMax);
                }
            }

            // チャージ完了!!　　　　　　　　　( ･`ω･´)ｼｬｷｨﾝ✨️
            if (ctx.battleCtx.isCharged)
            {
                if (ctx.charaCtx.isSmashRelease)
                {
                    ctx.actionCtx.currentAction = ReservedAction.ChargedSmash;
                    ctx.Systems.AttackHandler.GetChargedSmashData(ref ctx);
                    PurifyAndSetState(ref ctx, StateType.Attacking);
                    Broadcast(ref ctx, StateType.Attacking);
                    ctx.Systems.Broadcaster.BroadcastActionEnter(ref ctx, ActionType.ChargedSmash);
                    return;
                }

                chargedHoldingFrames--;
                if (chargedHoldingFrames < 0)
                {
                    ctx.battleCtx.isCharged = false;
                    isSmashMisfire = true;
                }
            }

            // チャージ溜めすぎでの不発      (＠_＠) ﾌﾟｽﾝ..
            if (isSmashMisfire)
            {
                Debug.Log($"{ctx.myName}: SmashMisfire...");
                PurifyAndSetState(ref ctx, StateType.SmashMisfire);
                Broadcast(ref ctx, StateType.SmashMisfire);
                return;
            }

        }



        void MikiriWazamae(ref CharacterContext ctx, bool kiai)
        {
            // この間に被激するとハイパーアーマー付与＋スマッシュ攻撃力×1.5（暫定）
            // AttackLogicのTakeDamageAllEnemiesにて見切り判定

            if (kiai == true)
            {
                bool iza = true;
                ctx.battleCtx.isTryMikiri = iza;
            }

            if (kiai == false)
            {
                bool owari = false;
                ctx.battleCtx.isTryMikiri = owari;
            }
        }

    }

}
