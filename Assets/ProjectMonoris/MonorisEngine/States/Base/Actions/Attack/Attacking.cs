using UnityEngine;using MonorisEngine.Directors;using MonorisEngine.Core;
using MonorisEngine.Defines;


namespace MonorisEngine.States.Base.Actions.Attack
{
    public class Attacking : ActionState
    {

        //int totalAttackFrames; // 攻撃の合計時間
        //int currentFrame;       // 現在のフレーム
        //int currentTotalFrames; // 総経過フレーム
        //int currentHitDuration; // 当たり判定発生フレーム
        //int currentStepFrame; // 現在のステップ（AttackSettingの攻撃設定）のフレーム
        //int totalStepFrames; // ステップの合計フレーム
        //int repeatIndex;     // 攻撃リピートのカウント

        //int hitIndex;           // なんだっけ？
        //int safeIndex;           // インデックスエラーにならないようにClampしたIndex

        //float secPerFrame;

        //AttackSetting setting;  // メインアクター
        bool hasApplyInvincible;
        bool hasApplyArmed;

        // コンストラクタ
        public Attacking(IController controller, ref CharacterContext ctx)
            : base(controller, ref ctx)
        {

        }


        // エンター（放送呼び出しに対応）
        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            // Enterと同時に、他のステートフラグを折る。
            PurifyAndSetState(ref ctx, StateType.Attacking);
            SetControlState_LockAll_CatchReserve(ref ctx);

            //// すでに攻撃中、かつコンボ遷移では無いなら初期化をスルー
            //if (ctx.state.isAttacking && ctx.attack.currentTotalFrames == 0 && ctx.attack.settings != null)
            //{
            //    Play(ref ctx);
            //    return;
            //}

            // 攻撃実行！
            ctx.Systems.AttackHandler.PlayAttackOffer(ref ctx);
            ctx.Systems.Attack.AttackInitialization(ref ctx);
            ctx.Systems.Broadcaster.BroadcastActionEnter(ref ctx, ActionType.Attack);

            // 🛡️ 【ぬるぽパージの超絶安全ガード！】
            if (ctx.attack.settings == null || ctx.attack.settings.Length == 0)
            {
                ctx.Systems.Attack.FinalizeAttack(ref ctx);
                PurifyAllState(ref ctx);
                return;
            }
            
            var setting = ctx.attack.settings[ctx.attack.hitIndex];

            // moveForceYがあれば初速を与える（Y軸移動はImpulse）
            if (setting.moveForce_Y != 0)
                ctx.Systems.Moving.PushVelocityRequest(ref ctx, setting.moveForce_Y, VelocityMode.SetVerticalOnly);


            // LogicalDPS カウント！
            GameDirector.Instance.AddLogicalDamage(setting.damage);

            hasApplyInvincible = false; // すでに無敵になったよフラグ
            hasApplyArmed = false; // すでにアーマー終わったよフラグ

            // エンターからExeを呼び出すのはNG（base.Exeが走ってしまう）なのでPlayに移行
            Play(ref ctx);
        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);
            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;

            // 攻撃側のヒットストップ明けリザーブ実行（アタッカーは HitStopping ステートに遷移しないのでここで実行する）
            if (ctx.battleCtx.isAttackerHitStopEndFrame)
            {
                ctx.battleCtx.isAttackerHitStopEndFrame = false;

                bool isActivate = ctx.reservation.reservedAction switch
                {
                    ReservedAction.Jump => true,
                    ReservedAction.Dodge => true,
                    ReservedAction.Guard => true,
                    _ => false
                };

                if (isActivate)
                {
                    Debug.Log($"{ctx.myName}: Attacking.Execute にて リザーブ（ExecuteLatestReservation）を実行します。");
                    ctx.Systems.Attack.FinalizeAttack(ref ctx); // 攻撃終了
                    ExecuteLatestReservation(ref ctx);
                    return;
                }
            }

            // 攻撃ステートはジャンプ・ドッジ・ガード・スコープでいつでもキャンセルできる。
            if (ImmediateAttackCancel(ref ctx)) return;

            Play(ref ctx);

        }


        void Play(ref CharacterContext ctx)
        {
            AttackDataSO data = ctx.currentAttackData;

            ////////////////////////////////////////////////////////////////////////
            ///
            /// 🍙　フレームのカウントアップはControllerのBrewContextで行われます。
            /// 
            ////////////////////////////////////////////////////////////////////////

            var setting = ctx.attack.settings[ctx.attack.hitIndex];
            int currentFrame = ctx.attack.currentFrame;

            // 攻撃踏み込み移動（X軸）適用
            float movingX = ctx.Systems.Attack.CalculateAttackMovingX(ref ctx);
            ctx.Systems.Moving.PushVelocityRequest(ref ctx, movingX, VelocityMode.SetHorizontalOnly);


            // 攻擊中の敵すり抜けフレーム
            if (data.canPassThroughEnemies)
            {
                if (ctx.attack.currentTotalFrames >= data.passThroughStartFrame
                    && ctx.attack.currentTotalFrames <= data.passThroughEndFrame)
                {
                    ctx.battleCtx.canPassThroughEnemies = true;
                }
                else
                {
                    ctx.battleCtx.canPassThroughEnemies = false;
                }
            }


            // 無敵フレーム
            if (data.enableInvincibility && !hasApplyInvincible)
            {
                if (!ctx.battleCtx.isInvincible && currentFrame >= data.invStartFrame)
                {
                    ctx.battleCtx.isInvincible = true;
                }

                if (ctx.battleCtx.isInvincible && currentFrame >= data.invEndFrame)
                {
                    ctx.battleCtx.isInvincible = false;
                    hasApplyInvincible = true; // 無敵が終了したらニ度とここに入らないようにする
                }
            }


            // アーマーフレーム
            if ((data.hasSuperArmor || data.hasHyperArmor) && !hasApplyArmed)
            {
                if (currentFrame >= data.armorStartFrame)
                {
                    if (data.hasHyperArmor)
                    {
                        // CharacterHealth の Tick で状態変化させる
                        ctx.stateOfLive.isHyperArmorFrame = true;
                    }
                    else if (data.hasSuperArmor)
                    {
                        // CharacterHealth の Tick で状態変化させる
                        ctx.stateOfLive.isSuperArmorFrame = true;
                    }
                }
                else if (currentFrame >= data.armorEndFrame)
                {
                    // アーマー時間終了でお掃除♪
                    ctx.stateOfLive.isHyperArmorFrame = false;
                    ctx.stateOfLive.isSuperArmorFrame = false;
                    ctx.MySprite.color = ctx.MyOriginalColor;
                    hasApplyArmed = true;
                }
            }


            // パリィ判定フレーム
            bool isParryWindow = data.isParry &&
                currentFrame >= data.parryData.parryStartFrame &&
                currentFrame < (data.parryData.parryStartFrame + data.parryData.parryActiveFrames);
            ctx.battleCtx.isParrying = isParryWindow;


            // 攻撃判定フレーム
            if (ctx.attack.currentStepFrame == setting.hitStartFrame && setting.hitStartFrame != 0)
            {
                Debug.Log($"{ctx.MyCollider.name} : 攻撃判定フレームになりました。" +
                    $" Frame:{GameDirector.Instance.currentTotalFrame}");
                ctx.battleCtx.isDuringHitActive = true;
                ctx.attack.currentHitDuration = 1; // カウントアップはControllerのBrewにて
            }

            if (ctx.battleCtx.isDuringHitActive)
            {
                Debug.Log($"{ctx.myName} : 攻撃判定を開始します。" +
                    $" Frame:{GameDirector.Instance.currentTotalFrame}");
                ctx.Systems.Attack.HandleDuringHitActive(ref ctx);
                /* 　FXをLogicに置くかReactionに置くか…ううむ。  */
                /*   きっとReactionになりそうですね。　　　　　　　　　*/
            }

            if (ctx.attack.currentHitDuration >= setting.hitDuration)
            {
                ctx.battleCtx.isDuringHitActive = false;
            }

            // リピート攻撃
            if (setting.enableRepeat)
            {
                // 全リピートで一度の踏込移動の場合
                if (setting.isLinearContinuousMove)
                {
                    if (ctx.attack.currentStepFrame == setting.StepFrames)
                    {
                        RepeatProcess(ref ctx);
                    }
                }

                // リピート１回ごとの踏込移動の場合
                else if (ctx.attack.currentStepFrame == ctx.attack.totalStepFrames)
                {
                    RepeatProcess(ref ctx);
                }
            }


            // 接地した瞬間のフレームならグラウンドインパクト移行判定
            if (ctx.charaCtx.justGroundingFrame && data.enableGroundImpact && data.groundImpact != null)
            {
                ctx.Systems.Attack.FinalizeAttack(ref ctx);
                ctx.currentAttackData = data.groundImpact;
                ctx.charaCtx.isStateTransitionAnyAlse = true; // 同じ Attacking ステートのEnterに入るために実行
                PurifyAndSetState(ref ctx, StateType.Attacking);
                Broadcast(ref ctx, StateType.Attacking); // 即実行！
                return;
            }


            // リピート攻擊のステップ終了判断
            if (!setting.enableRepeat && ctx.attack.currentStepFrame >= ctx.attack.totalStepFrames)
            {
                ToNextStepIfExist(ref ctx);
            }


            // アタック終了（その前にコンボ受付やフォロースルーに移行するけど、念のため入れときます。）
            if (ctx.attack.currentTotalFrames >= ctx.attack.totalAttackFrames)
            {
                ctx.Systems.Attack.FinalizeAttack(ref ctx);
                PurifyAllState(ref ctx);
                return;
            }


            // 直前で終了判定がでていればリターン
            if (ctx.currentAttackData == null || !ctx.state.isAttacking) return;

            // キャンセルフレームになればコンボ受付ステートへ移行
            if (ctx.attack.currentTotalFrames >= ctx.currentAttackData.cancelableFrame)
            {
                Debug.Log($"{ctx.myName}: Attacking to -> ComboReception.  reserve - {ctx.reservation.reservedAction} " +
                 $": H - {ctx.reservation.reservedHInput} : V - {ctx.reservation.reservedVInput} AttackData={ctx.currentAttackData}" +
                 $" Frame:{GameDirector.Instance.currentTotalFrame}");
                PurifyAndSetState(ref ctx, StateType.AttackComboReception);
                Broadcast(ref ctx, StateType.AttackComboReception); // 速攻で遷移
                return;
            }

        }



        void RepeatProcess(ref CharacterContext ctx)
        {
            var setting = ctx.attack.settings[ctx.attack.hitIndex];

            ctx.attack.repeatIndex++;
            ctx.attack.currentStepFrame = 0;

            if (setting.repeatCount <= ctx.attack.repeatIndex)
            {
                ToNextStepIfExist(ref ctx);
            }
            else
            {
                // リピート攻撃実行
                ctx.attack.currentStepFrame = 0;
                ctx.battleCtx.isDuringHitActive = false;
                float AttackMovingY = setting.moveForce_Y;
                ctx.Systems.Moving.PushVelocityRequest(ref ctx, AttackMovingY, VelocityMode.SetVerticalOnly);
            }
        }


        void ToNextStepIfExist(ref CharacterContext ctx)
        {
            // 終了処理
            ctx.attack.repeatIndex = 0;
            ctx.battleCtx.isDuringHitActive = false;
            ctx.attack.hitIndex++;

            // 次のステップがあれば移行
            float? nextY = ctx.Systems.Attack.ToNextStepIfExist(ref ctx);
            if (nextY != null)
            {
                ctx.Systems.Moving.PushVelocityRequest(ref ctx, nextY.Value, VelocityMode.SetVerticalOnly);
            }

        }

    }

}
