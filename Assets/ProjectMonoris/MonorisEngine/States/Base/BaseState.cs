using UnityEngine;using MonorisEngine.Directors;using MonorisEngine.Core;
using MonorisEngine.Defines;


namespace MonorisEngine.States.Base
{

    public class BaseState : AssamState
    {
        bool isActionTrialSuccess; // CheckCanActionReserve でのアクション可否判定用

        public BaseState(IController controller, ref CharacterContext ctx)
            : base(controller, ref ctx)
        {

        }


        public override void Enter(ref CharacterContext ctx)
        {
            // ステートが変わると必ずやってくるここ。何かやることある？？
        }


        public override void Execute(ref CharacterContext ctx)
        {
            if (this is BaseState && ctx.charaCtx.isLv1Executed) return;
            if (this is BaseState) ctx.charaCtx.isLv1Executed = true;

            isActionTrialSuccess = false; // CheckCanActionReserve で TryAction に成功したそのフレームだけTrueになる

            //　エネミーのフェーズ移行
            if (ctx.state.isPhaseTransition)
            {
                Broadcast(ref ctx, StateType.PhaseTransition);
                return;
            }

            // ブレイク遷移
            if (ctx.state.isBrakeTransition)
            {
                Broadcast(ref ctx, StateType.BrakeTransition);
                return;
            }

            // 怒り心頭モーション
            if (ctx.state.isAngerMax)
            {
                Broadcast(ref ctx, StateType.AngerMax);
                return;
            }

            // ヒットストップ
            if (ctx.state.isHitStopping)
            {
                Broadcast(ref ctx, StateType.HitStopping);
                return;
            }

            // スタン
            if (ctx.state.isStunning)
            {
                Broadcast(ref ctx, StateType.Stunning);
                return;
            }

            // ノックバック
            if (ctx.state.isKnockbacking)
            {
                Broadcast(ref ctx, StateType.Knockbacking);
                return;
            }

            // リーンバック（のけぞり）
            if (ctx.state.isLeanBacking)
            {
                Broadcast(ref ctx, StateType.LeanBacking);
                return;
            }

            // ノックアップ
            if (ctx.state.isKnockUpping)
            {
                Broadcast(ref ctx, StateType.KnockUpping);
                return;
            }

            // ターゲットをみつけた
            if (ctx.state.foundTarget)
            {
                Broadcast(ref ctx, StateType.FoundTarget);
                return;
            }


            // リングコマンド
            if (ctx.charaCtx.isGearTap)
            {
                Debug.Log($"{ctx.myName}: ここでリングコマンドが開きます。");
            }


            // アクション受付
            if (ctx.actionCtx.canAct)
            {
                HandleActionInput(ref ctx);
            }
            else if (ctx.actionCtx.canBufferInput)
            {
                // SetControlState でリザーブフラグが立っていればリザーブ実行。
                ctx.Systems.BufferInput.CatchBufferInput(ref ctx);
            }


            Play(ref ctx);


            // アクションステートフラグがTrueならば遷移
            if (HasAnyActionFlag(ref ctx))
            {
                Broadcast(ref ctx, StateType.ActionState);
            }
            else
            {
                // アクションステートフラグが全てFalseならば環境（リアル物理）へ戻す。
                BroadcastGroundedOrAirboneState(ref ctx);
            }
        }



        void Play(ref CharacterContext ctx)
        {
            // ドッジクールタイム　マイナス１フレーム
            ctx.Systems.Dodge.CountDownDodgeCool();

            // コヨーテカウンターを減らすぜ！ぐへへ
            if (ctx.actionCtx.coyoteFrameCounter > 0) ctx.actionCtx.coyoteFrameCounter--;


            // 怒り状態ならクールオフさせてく　（これはCharacterHealthにやらせる）
            if (ctx.stateOfLive.isAngerMax)
            {
                ctx.stateOfLive.currentAngerGauge -= ctx.MyStats.baseParam.coolOffAnger;

                // ゲージ量に比例してエフェクトの縮小

                if (ctx.stateOfLive.currentAngerGauge <= 0)
                {
                    ctx.stateOfLive.currentAngerGauge = 0;
                    ctx.stateOfLive.isAngerMax = false;

                    // エフェクトの削除

                }
            }


            // 着地寸前のY速度を記録（Landingステートで利用）
            if ( ! ctx.state.isGrounded)
                ctx.physics.landingVelocityY = ctx.physics.currentVelocity.y;

            // ダッシュ！
            if (ctx.state.isDashOffering)
            {
                // そもダッシュボタン離せばダッシュおわる
                if ( ! ctx.charaCtx.isDodgePress)
                    ctx.state.isDashOffering = false;

                // ダッシュ中にスティック入力あればDashEndCountを回復
                else if (ctx.Systems.Moving.IsTiltMoveStick(ref ctx))
                    ctx.actionCtx.dashEndCounter = ctx.MyStats.dashPref.dashEndCountFrame;

                // 方向入力が一定時間なければダッシュ終了
                else if (ctx.actionCtx.dashEndCounter <= 0) ctx.state.isDashOffering = false;

                else ctx.actionCtx.dashEndCounter--;
            }

        }


        



        /// <summary>
        /// 世界唯一の放送局です。演者の呼び出しはこちらからどうぞ。
        /// </summary>
        /// <param name="ctx">CharacterControllerが注ぐ最高の一杯。</param>
        /// <param name="state">演者の名簿（StateType）から選んだ役者名</param>
        protected void Broadcast(ref CharacterContext ctx, StateType state)
        {
            ctx.Systems.Broadcaster.BroadcastStateChange(ref ctx, state);
        }


        /// <summary>
        /// ctx.state.isAttacking = true の間に働く関数。ジャンプorドッジorガードの入力があればいつでも攻撃
        /// をキャンセル（スペシャル攻撃は除く）し、演者（JumpMomentumもしくはDodge）を呼ぶ。
        /// </summary>
        /// <param name="ctx">CharacterControllerが注ぐ最高の一杯。</param>
        protected bool ImmediateAttackCancel(ref CharacterContext ctx)
        {
            // ボタン入力によりアクション決定
            StateType type = ctx.charaCtx.isJumpDown ? StateType.JumpRising
                 : ctx.charaCtx.isDodgeDown ? StateType.Dodging
                 : ctx.charaCtx.isGuardDown ? StateType.Guarding
                 : ctx.charaCtx.isGearHold ? StateType.RangedWPScoping
                 : StateType.None;

            if (type == StateType.None) return false; // 入力がなければリターン

            ctx.Systems.Attack.FinalizeAttack(ref ctx); // 攻撃終了
            BoolReturningBroadcast(ref ctx, type); // アクション実行
            Debug.Log($"⚔️{ctx.myName}:　BaseState -> ImmediateAttackCancel by {type}" +
            $" Frame:{GameDirector.Instance.currentTotalFrame}");

            return true;
        }



        /// <summary>
        /// ctx.state.canAct = true の間はこの関数でアクションの受付を行う。
        /// </summary>
        protected void HandleActionInput(ref CharacterContext ctx)
        {
            if (ctx.charaCtx.isJumpDown) { BoolReturningBroadcast(ref ctx, StateType.JumpRising); return; }
            if (ctx.charaCtx.isDodgeDown) { BoolReturningBroadcast(ref ctx, StateType.Dodging); return; }
            if (ctx.charaCtx.isSpecialDown) { BoolReturningBroadcast(ref ctx, StateType.SpecialStartup); return; }
            if (ctx.charaCtx.isSmashDown) { BoolReturningBroadcast(ref ctx, StateType.SmashStartup); return; }
            if (ctx.charaCtx.isAttackDown) { BoolReturningBroadcast(ref ctx, StateType.AttackStartup); return; }
            if (ctx.charaCtx.isGuardDown) { BoolReturningBroadcast(ref ctx, StateType.Guarding); return; }

            if (ctx.charaCtx.isGearHold) { BoolReturningBroadcast(ref ctx, StateType.RangedWPScoping); return; }
            if (ctx.charaCtx.isGearTap) { BoolReturningBroadcast(ref ctx, StateType.RingCommand); return; }

            if (ctx.charaCtx.isFlarePress) { BoolReturningBroadcast(ref ctx, StateType.Refreshing); return; }

        }



        /// <summary>
        /// これを呼ぶだけで、リザーブアクションが存在すれば実行してくれます。ギャン有能!!
        /// </summary>
        /// <param name="ctx">CharacterControllerが注ぐ最高の一杯。</param>
        /// <returns>リザーブアクションがなかったら false</returns>
        protected bool ExecuteLatestReservation(ref CharacterContext ctx)
        {
            if (ctx.reservation.reservedAction == ReservedAction.None) return false;

            Debug.Log("リザーブ消化にはいります");

            //if (ctx.reservation.reservedAction == ReservedAction.Attack || ctx.reservation.reservedAction == ReservedAction.Smash)
            //{
            //    // ドッジ方向と逆方向入力で即座に反転アタックできるようにする
            //    float targetHInput = ctx.reservation.reservedHInput;
            //    var threshold = ctx.MyStats.battlePref.inputThreshold;
            //    if (Mathf.Abs(targetHInput) > threshold)
            //    {
            //        int newDir = targetHInput > 0 ? 1 : -1;
            //        ctx.charaCtx.characterDirection = newDir;
            //        ctx.physics.localScale = new Vector3(newDir, 1, 1);
            //        ctx.Systems.myBeer.ChangeMyLocalScale(ctx.physics.localScale);
            //        Debug.Log("ゆいにゃん：ふにゃあぁあぁぁぁああぁぁぁぁぁん///!!!!");
            //    }
            //}

            // 予約をローカルにコピーして、本尊をクリア
            var action = ctx.reservation.reservedAction;
            ctx.Systems.BufferInput.ClearReservation(ref ctx); // リザーブのリセット

            // 同アクションのEnterに入れるようにする
            ctx.charaCtx.isStateTransitionAnyAlse = true;

            bool hasPlayedAction;
            // SwitchExpression（Switch式）　=>　は　ラムダ演算子。　名前覚えた？
            hasPlayedAction = action switch
            {
                ReservedAction.Attack => BoolReturningBroadcast(ref ctx, StateType.AttackStartup),
                ReservedAction.Smash => BoolReturningBroadcast(ref ctx, StateType.SmashStartup),
                ReservedAction.Special => BoolReturningBroadcast(ref ctx, StateType.SpecialStartup),
                ReservedAction.Dodge => BoolReturningBroadcast(ref ctx, StateType.Dodging),
                ReservedAction.Jump => BoolReturningBroadcast(ref ctx, StateType.JumpRising),
                ReservedAction.Guard => BoolReturningBroadcast(ref ctx, StateType.Guarding),
                ReservedAction.Scope => BoolReturningBroadcast(ref ctx, StateType.RangedWPSetup),
                _ => false
            };


            return hasPlayedAction;
        }

        /// <summary>
        /// リザーブアクションがNone以外であれば、アクション実行可能かどうかを返す。
        /// </summary>
        protected bool CheckCanActionReserve(ref CharacterContext ctx)
        {
            if (ctx.reservation.reservedAction == ReservedAction.None)
                return false;
            else
                return TryReserveAction(ref ctx);
        }

        bool TryReserveAction(ref CharacterContext ctx)
        {
            // アクションが実行可能か確かめる
            bool canExecute = ctx.reservation.reservedAction switch
            {
                ReservedAction.Attack => ctx.Systems.Attack.TryAttack(ref ctx),
                ReservedAction.Guard => ctx.Systems.Guard.TryGuard(ref ctx),
                ReservedAction.Scope => ctx.Systems.Scope.TryScope(ref ctx),
                ReservedAction.Dodge => ctx.Systems.Dodge.TryDodge(ref ctx),
                ReservedAction.Jump => ctx.Systems.Jump.TryJump(ref ctx),
                _ => true // 条件のないアクションはそのまま通す
            };

            isActionTrialSuccess = canExecute;
            return canExecute;
        }

        /// <summary>
        /// ExecuteLatestReservationでラムダ演算子を使うためだけに存在します。　[ ←　以前 ]
        ///    [ 昇格　→ ]　アクションが実行可能かを確かめ、可能であれば true を返す。（＋ジャンプであればドッジクールを戻す）
        /// </summary>
        /// <returns>アクション実行できるなら実行し true できなければ何もせず false</returns>
        bool BoolReturningBroadcast(ref CharacterContext ctx, StateType type)
        {
            bool canExecute;

            // アクションが実行可能か確かめる
            if (isActionTrialSuccess)
            {
                canExecute =
                    type == StateType.AttackStartup
                    || type == StateType.Guarding
                    || type == StateType.RangedWPSetup
                    || type == StateType.Dodging
                    || type == StateType.JumpRising;

            }
            else
            {
                canExecute = type switch
                {
                    StateType.AttackStartup => ctx.Systems.Attack.TryAttack(ref ctx),
                    StateType.Guarding => ctx.Systems.Guard.TryGuard(ref ctx),
                    StateType.RangedWPSetup => ctx.Systems.Scope.TryScope(ref ctx),
                    StateType.Dodging => ctx.Systems.Dodge.TryDodge(ref ctx),
                    StateType.JumpRising => ctx.Systems.Jump.TryJump(ref ctx),
                    StateType.Refreshing => ctx.Systems.Refresh.TryRefresh(ref ctx),
                    _ => true // 条件のないアクションはそのまま通す
                };
            }

            if (canExecute == false) return false; // アクション失敗


            if (type == StateType.AttackStartup || type == StateType.SmashStartup || type == StateType.SpecialStartup)
            {
                // 急斜面降下中は攻撃できない
                if (ctx.state.isSlopeSlipping)
                    return false;
            }

            // スマッシュだった場合、必要であれば入力時の方向入力を記録してもらう
            if (type == StateType.SmashStartup && ctx.reservation.reservedAction != ReservedAction.Smash)
            {
                ctx.Systems.BufferInput.CatchBufferInput(ref ctx);
            }

            // ガードだった場合
            if (type == StateType.Guarding)
            {
                // やることあるっけ？
            }

            // 遠距離兵装構えの場合
            if (type == StateType.RangedWPSetup)
            {
                // やることある？
            }

            if (type == StateType.JumpRising)
            {
                // ジャンプ直後にジャンプの予約されるとようわからん2段ジャンプになるからダメｗ
                if (ctx.actionCtx.isJumpMomentum) return false;
                
                // コヨーテジャンプ！！
                if (ctx.actionCtx.coyoteFrameCounter > 0)
                {
                    ctx.actionCtx.currentJumpCount = 0;
                    ctx.actionCtx.coyoteFrameCounter = 0;
                    Debug.Log($"{this} : コヨーテジャンプ!!!");
                }
            }


            // ドッジクール
            if (type == StateType.Dodging)
            {
                ResetDodgeCoolTime(ref ctx); // クールタイムの再セット
            }

            // ジャンプ・ドッジで斜面急降下をストップ
            if (ctx.state.isSlopeSlipping)
                ctx.actionCtx.canMove = true;

            Debug.Log($"{ctx.myName}: BaseState.BoolReturningBroadcast より {type} へと遷移します。");

            PurifyAndSetState(ref ctx, type); // 他のステート遷移フラグを折る
            Broadcast(ref ctx, type);
            return true;
        }


        /// <summary>
        /// 接地判定より、GroundedもしくはAirboneステートをBroadcastする。
        /// </summary>
        protected void BroadcastGroundedOrAirboneState(ref CharacterContext ctx)
        {
            if (ctx.state.isGrounded) Broadcast(ref ctx, StateType.Grounded);
            else Broadcast(ref ctx, StateType.Airborne);
        }


        /// <summary>
        /// Purify（全ステートフラグを折る）SetState（ステートをセット）Broadcast（実行）をカプセル化しました
        /// </summary>
        protected void PurifyAndBroadcast(ref CharacterContext ctx, StateType type)
        {
            PurifyAndSetState(ref ctx, type);
            Broadcast(ref ctx, type);
        }


        /// <summary>
        /// 🍙🍙🍙　コンテキストStateのフラグを全ており、１つだけのフラグを残す。ActionStateの子クラスが利用する。Broadcastに似た役割。
        /// ステートは常に１つだけを再生するので、余計なフラグが残ってごちゃごちゃないようにこの関数が生まれました。
        /// </summary>
        /// <param name="type">次に移行したいステートのStateTypeを入力</param>
        protected void PurifyAndSetState(ref CharacterContext ctx, StateType type)
        {
            PurifyAllState(ref ctx);

            switch (type)
            {
                case StateType.AttackStartup: ctx.state.isAttackStartup = true; break;
                case StateType.Attacking: ctx.state.isAttacking = true; break;
                case StateType.AttackComboReception: ctx.state.isAttackComboReception = true; break;
                case StateType.AttackFollowThrough: ctx.state.isAttackFollowThrough = true; break;
                case StateType.AttackWindDown: ctx.state.isAttackWindDown = true; break;
                case StateType.SmashMisfire: ctx.state.isSmashMisfire = true; break;
                case StateType.SmashStartup: ctx.state.isSmashStartup = true; break;
                case StateType.SpecialStartup: ctx.state.isSpecialStartup = true; break;
                case StateType.Guarding: ctx.state.isGuarding = true; break;
                case StateType.GuardWindDown: ctx.state.isGuardWindDown = true; break;
                case StateType.Dodging: ctx.state.isDodging = true; break;
                case StateType.DodgeWindDown: ctx.state.isDodgeWindDown = true; break;
                case StateType.JumpRising: ctx.state.isJumpRising = true; break;
                case StateType.Falling: ctx.state.isFalling = true; break;
                case StateType.NearGround: ctx.state.isNearGround = true; break;
                case StateType.Landing: ctx.state.isLanding = true; break;
                case StateType.StandingUp: ctx.state.isStandUpping = true; break;
                case StateType.Dashing: ctx.state.isDashOffering = true; break;
                case StateType.Idle: ctx.state.isIdling = true; break;
                case StateType.SlopeSlipping: ctx.state.isSlopeSlipping = true; break;

                // シューティングステート
                case StateType.RangedWPSetup: ctx.state.isRangedWPSetup = true; break;
                case StateType.RangedWPScoping: ctx.state.isRangedWPScoping = true; break;
                case StateType.RangedWPShooting: ctx.state.isRangedWPShooting = true; break;
                case StateType.RangedWPRecoil: ctx.state.isRangedWPRecoiling = true; break;
                case StateType.RangedWPWindDown: ctx.state.isRangedWPWindDown = true; break;


                // 被弾ステート
                case StateType.HitStopping: ctx.state.isHitStopping = true; break;
                case StateType.Knockbacking: ctx.state.isKnockbacking = true; break;
                case StateType.LeanBacking: ctx.state.isLeanBacking = true; break;
                case StateType.KnockUpping: ctx.state.isKnockUpping = true; break;
                case StateType.KnockFalling: ctx.state.isKnockFalling= true; break;
                case StateType.KnockDown: ctx.state.isKnockDown= true; break;
                    
                    

                // 状態遷移ステート
                case StateType.AngerMax: ctx.state.isAngerMax = true; break;
                case StateType.BrakeTransition: ctx.state.isBrakeTransition = true; break;


                // エネミー専用ステート
                case StateType.PhaseTransition: ctx.state.isPhaseTransition = true; break;
                case StateType.FoundTarget: ctx.state.foundTarget = true; break;


            }

        }

        /// <summary>
        /// キャラクターコンテキスト AssamTea にある全てのステートフラグを折ります。
        /// </summary>
        protected void PurifyAllState(ref CharacterContext ctx)
        {
            ctx.state.isAttackStartup = false;
            ctx.state.isAttacking = false;
            ctx.state.isAttackComboReception = false;
            ctx.state.isAttackFollowThrough = false;
            ctx.state.isAttackWindDown = false;
            ctx.state.isSmashMisfire = false;
            ctx.state.isSmashStartup = false;
            ctx.state.isSpecialStartup = false;
            ctx.state.isGuarding = false;
            ctx.state.isGuardWindDown = false;
            ctx.state.isDodging = false;
            ctx.state.isDodgeWindDown = false;
            ctx.actionCtx.isDodgeOffering = false;
            ctx.actionCtx.isJumpMomentum = false;
            ctx.state.isJumpRising = false;
            ctx.actionCtx.isJumpOffering = false;
            ctx.state.isNearGround = false;
            ctx.state.isLanding = false;
            ctx.state.isStandUpping = false;
            ctx.state.isIdling = false;
            ctx.state.isFalling = false;
            ctx.state.isSlopeSlipping = false;

            // ガンアクション
            ctx.state.isRangedWPSetup = false;
            ctx.state.isRangedWPScoping = false;
            ctx.state.isRangedWPShooting = false;
            ctx.state.isRangedWPRecoiling = false;
            ctx.state.isRangedWPAbsorbing = false;
            ctx.state.isRangedWPWindDown = false;


            // 被弾ステート
            ctx.state.isHitStopping = false;
            ctx.state.isKnockbacking = false;
            ctx.state.isLeanBacking = false;
            ctx.state.isKnockUpping = false;
            ctx.state.isKnockFalling = false;
            ctx.state.isKnockDown = false;

            // 状態遷移ステート
            ctx.state.isAngerMax = false;
            ctx.state.isBrakeTransition = false;

            // エネミー専用ステート
            ctx.state.isPhaseTransition = false;
            ctx.state.foundTarget = false;


            // ステートでは無いが Purify のタイミングでやっといたが良いもの
            ctx.actionCtx.verticalMovePercentage = 1f;
            ctx.actionCtx.horizontalMovePercentage = 1f;
            ctx.battleCtx.isInvincible = false;
            ctx.battleCtx.isApplyDysonForce = false;
            ctx.MySprite.color = ctx.MyOriginalColor;

        }


        /// <summary>
        /// 現在キャラクターコンテキストAssamTeaにてTrueになっているステートがあるかを確認する。複数ステートがTrueの場合は警告文を表示
        /// （だが処理は止めない）。
        /// </summary>
        /// <return>Trueが１つでもあればTrue　１つもなければFalse</return>
        bool HasAnyActionFlag(ref CharacterContext ctx)
        {
            bool hasActionFlag = false;
            int trueCounter = 0;
            string states = " ";

            if (ctx.state.isAttackStartup) { hasActionFlag = true; trueCounter++; states += "[AttackStartup] "; }
            if (ctx.state.isAttacking) { hasActionFlag = true; trueCounter++; states += "[Attacking] "; }
            if (ctx.state.isAttackComboReception) { hasActionFlag = true; trueCounter++; states += "[AttackComboReception] "; }
            if (ctx.state.isAttackFollowThrough) {hasActionFlag = true; trueCounter++; states += "[AttackFollowThrough] "; }
            if (ctx.state.isAttackWindDown) { hasActionFlag = true; trueCounter++; states += "[AttackWindDown] "; }
            if (ctx.state.isSmashMisfire) { hasActionFlag = true; trueCounter++; states += "[SmashMisfire] "; }
            if (ctx.state.isSmashStartup) { hasActionFlag = true; trueCounter++; states += "[SmashStartup] "; }
            if (ctx.state.isGuarding) { hasActionFlag = true; trueCounter++; states += "[Guarding] "; }
            if (ctx.state.isGuardWindDown) { hasActionFlag = true; trueCounter++; states += "[GuardWindDown] "; }
            if (ctx.state.isDodging) { hasActionFlag = true; trueCounter++; states += "[DodgeInvincible] "; }
            if (ctx.state.isDodgeWindDown) { hasActionFlag = true; trueCounter++; states += "[DodgeWindDown] "; }
            if (ctx.state.isJumpRising) { hasActionFlag = true; trueCounter++; states += "[JumpRising] "; }
            if (ctx.state.isRangedWPSetup) { hasActionFlag = true; trueCounter++; states += "[RangedWPSetup] "; }
            if (ctx.state.isRangedWPScoping) { hasActionFlag = true; trueCounter++; states += "[RangedWPScoping] "; }
            if (ctx.state.isRangedWPShooting) { hasActionFlag = true; trueCounter++; states += "[RangedWPShooting] "; }
            if (ctx.state.isRangedWPRecoiling) { hasActionFlag = true; trueCounter++; states += "[RangedWPRecoiling] "; }
            if (ctx.state.isRangedWPAbsorbing) { hasActionFlag = true; trueCounter++; states += "[RangedWPAbsorbing] "; }
            if (ctx.state.isRangedWPWindDown) { hasActionFlag = true; trueCounter++; states += "[RangedWPWindDown] "; }

            if (trueCounter > 1) Debug.Log($"🍙　警告 : BaseStateにて複数のStateフラグがTrueになっているのを検知しました。 " +
                $"{states}");

            return hasActionFlag;
        }

        /// <summary>
        /// キャラを無敵状態にします。
        /// </summary>
        /// <param name="enable">trueで無敵、falseで解除</param>
        protected void SetCharacterInvincible(ref CharacterContext ctx, bool enable)
        {
            if (enable)
                ctx.battleCtx.isInvincible = true;
            else
                ctx.battleCtx.isInvincible = false;
        }


        void ResetDodgeCoolTime(ref CharacterContext ctx)
        {
            ctx.Systems.Dodge.ResetDodgeCoolTimer(ref ctx);
        }


        protected void CheckAndUpdateDirection(ref CharacterContext ctx)
        {
            if (ctx.charaCtx.isCharDirIgnoreInputDir)
            {
                ctx.Systems.Moving.ReverseDirection(ref ctx);
            }
        }



        /// <summary> 
        /// このステートは行動不能・移動不能とします！ 
        /// </summary>
        protected void SetControlState_LockAll_NonReserve(ref CharacterContext ctx)
        {
            ctx.actionCtx.canAct = false;
            ctx.actionCtx.canMove = false;
            ctx.actionCtx.canBufferInput = false;
        }

        /// <summary> 
        /// このステートは行動不能・移動不能とします＆ボタン入力はリザーブされます。
        /// </summary>
        protected void SetControlState_LockAll_CatchReserve(ref CharacterContext ctx)
        {
            ctx.actionCtx.canAct = false;
            ctx.actionCtx.canMove = false;
            ctx.actionCtx.canBufferInput = true;
        }

        /// <summary> 
        /// このステートは移動のみ許可します！ 
        /// </summary>
        protected void SetControlState_MoveOnly_NonReserve(ref CharacterContext ctx)
        {
            ctx.actionCtx.canAct = false;
            ctx.actionCtx.canMove = true;
            ctx.actionCtx.canBufferInput = false;
        }

        /// <summary> 
        /// このステートは移動のみ許可します＆ボタン入力はリザーブされます。
        /// </summary>
        protected void SetControlState_MoveOnly_CatchReserve(ref CharacterContext ctx)
        {
            ctx.actionCtx.canAct = false;
            ctx.actionCtx.canMove = true;
            ctx.actionCtx.canBufferInput = true;
        }

        /// <summary> 
        /// このステートはアクションのみ許可します！ 
        /// </summary>
        protected void SetControlState_ActionOnly(ref CharacterContext ctx)
        {
            ctx.actionCtx.canAct = true;
            ctx.actionCtx.canMove = false;
            ctx.actionCtx.canBufferInput = false;
        }

        /// <summary> 
        /// このステートは移動も行動も自由に行なえます！ 
        /// </summary>
        protected void SetControlState_FreeAll(ref CharacterContext ctx)
        {
            ctx.actionCtx.canAct = true;
            ctx.actionCtx.canMove = true;
            ctx.actionCtx.canBufferInput = false;
        }

        // End Of Class
    }

    // End Of Name Space
}