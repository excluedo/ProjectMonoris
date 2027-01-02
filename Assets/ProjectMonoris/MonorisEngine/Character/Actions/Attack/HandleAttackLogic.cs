using UnityEngine;using UnityEngine.Playables;using MonorisEngine.Directors;
using MonorisEngine.Core;
using MonorisEngine.Defines;


namespace MonorisEngine.Logic
{

    public class HandleAttackLogic : IAttackHandler
    {
        readonly PlayableDirector _playableDirector;
        

        // コンストラクタ
        public HandleAttackLogic(PlayableDirector playableDirector)
        {
            _playableDirector = playableDirector;
        }



        // 攻撃実行のための前処理
        public void PlayAttackOffer(ref CharacterContext ctx)
        {
            if (ctx.currentAttackData == null) return;

            ctx.physics.mass = ctx.MyStats.battlePref.attackingMass;

            PlayAttack(ref ctx);

            ctx.Systems.BufferInput.ClearReservation(ref ctx);
        }



        // スペシャル攻撃実行のための前処理
        void PlaySpecialOffer(ref CharacterContext ctx)
        {
            //if (_ctx.actionCtx.isJumpOffering) _ctx = StopJumpOffering(_ctx);
            if (ctx.state.isAttacking) ctx.battleCtx.isStopAttackRequest = true;
            ctx.state.isSpecialReserveRequest = true;
        }



        // 攻撃実行
        void PlayAttack(ref CharacterContext ctx)
        {
            ctx.state.isAttacking = true;

            ctx.attack.currentFrame = 0;
            ctx.attack.currentTotalFrames = 0;
            ctx.attack.currentStepFrame = 0;
            ctx.attack.currentHitDuration = 0;
            ctx.attack.hitIndex = 0;
            ctx.attack.repeatIndex = 0;

            //////////////////////// TimeLine Start !!! ///////////////////////
            _playableDirector.playableAsset = ctx.currentAttackData.timeline演出;
            Debug.Log($"{ctx.MyCollider.name} : {_playableDirector.playableAsset}スタート" +
                $" Frame:{GameDirector.Instance.currentTotalFrame}");
            _playableDirector.Play();
            _playableDirector.time = GameDirector.Instance.framePerSec;
        }



        // CharacterControllerから呼び出されるスペシャル攻撃実行処理
        public void ExecuteSpecialAttack(ref CharacterContext ctx, SpecialAttackType type, AttackSet set)
        {
            AttackDataSO data;

            if (ctx.state.isGrounded)
            {
                data = type switch
                {
                    SpecialAttackType.Hi => set.SpecialGround.specialHi_Ground,
                    SpecialAttackType.Lw => set.SpecialGround.specialLw_Ground,
                    SpecialAttackType.Fr => set.SpecialGround.specialFr_Ground,
                    SpecialAttackType.Bk => set.SpecialGround.specialBk_Ground,
                    _ => set.SpecialGround.specialNt_Ground
                };
            }
            else
            {
                data = type switch
                {
                    SpecialAttackType.Hi => set.SpecialAir.specialHi_Air,
                    SpecialAttackType.Lw => set.SpecialAir.specialLw_Air,
                    SpecialAttackType.Fr => set.SpecialAir.specialFr_Air,
                    SpecialAttackType.Bk => set.SpecialAir.specialBk_Air,
                    _ => set.SpecialAir.specialNt_Air
                };
            }

            GameDirector.Instance.isSpecialReserved = false;
            PlayAttackOffer(ref ctx);
        }




        public void GetAttackData(ref CharacterContext ctx)
        {
            AerialResetProcess(ref ctx);

            var attackSet = ctx.MyAttackSet;

            AerialComboState state = ctx.aerial;
            var threshold = ctx.MyStats.battlePref.inputThreshold;

            AttackDataSO attackToPlay = null;
            float inputY = ctx.charaCtx.moveInput.y;
            float inputX = ctx.charaCtx.moveInput.x;
            InputDirectionCondition inputDir = GetCurrentInputCondition(ref ctx, inputX, inputY);

            bool isDashAttackEligible = ctx.actionCtx.isDodgeOffering
                && ctx.Systems.Dodge.canDashAttack;

            if (ctx.state.isGrounded)
            {
                if (isDashAttackEligible || ctx.state.isDashOffering)
                {
                    attackToPlay = attackSet.Ground.dashAttack_Ground;
                    ctx.state.isDashOffering = false; // ダッシュ攻擊したらダッシュは終了！
                }
                else if (inputDir == InputDirectionCondition.High)
                    attackToPlay = attackSet.Ground.attackHi_Ground;
                else if (inputDir == InputDirectionCondition.Low)
                    attackToPlay = attackSet.Ground.attackLw_Ground;
                else
                    attackToPlay = attackSet.Ground.initialAttack_Ground;
            }
            else
            {
                if (isDashAttackEligible || ctx.state.isDashOffering)
                {
                    attackToPlay = attackSet.Air.dashAttack_Air;
                    ctx.state.isDashOffering = false; // ダッシュ攻擊したらダッシュは終了！
                }
                else if (inputDir == InputDirectionCondition.High)
                {
                    if (state.canAerialHi)
                    {
                        attackToPlay = attackSet.Air.attackHi_Air;
                        state.canAerialHi = false;
                        state.hasAerialResetByHi = true;
                    }
                }
                else if (inputDir == InputDirectionCondition.Low)
                {
                    if (state.canAerialLw)
                    {
                        attackToPlay = attackSet.Air.attackLw_Air;
                        state.canAerialLw = false;
                    }
                }
                else if (state.canAerial)
                {
                    attackToPlay = attackSet.Air.initialAttack_Air;
                    state.canAerial = false;
                }

                if (attackToPlay == null)
                {
                    Debug.LogWarning($"⚠️ {ctx.myName}:HandleAttackLogic.GetAttackData : Attackデータを取得できませんでした！" +
                        $" (isGrounded={ctx.state.isGrounded}, " +
                        $"canAerialCombo={state.canAerial}, " +
                        $"attackSet.initialAttack_Air={attackSet.Air.initialAttack_Air?.name ?? "NULL"}" +
                        $" Frame:{GameDirector.Instance.currentTotalFrame})");
                }
            }


            //ctx.Systems.BufferInput.ClearReservation(ref ctx); // リザーブをクリア
            ctx.currentAttackData = attackToPlay;
            ctx.aerial = state;
        }


        public void GetSmashData(ref CharacterContext ctx)
        {
            AerialResetProcess(ref ctx);

            var attackSet = ctx.MyAttackSet;

            AerialComboState state = ctx.aerial;
            var threshold = ctx.MyStats.battlePref.inputThreshold;

            AttackDataSO attackToPlay = null;

            float inputX;
            float inputY;

            // リザーブがあればリザーブの、そうでなければ今の方向入力を採用
            if (ctx.reservation.reservedAction == ReservedAction.Smash)
            {
                inputX = ctx.reservation.reservedHInput;
                inputY = ctx.reservation.reservedVInput;
            }
            else
            {
                inputX = ctx.charaCtx.moveInput.x;
                inputY = ctx.charaCtx.moveInput.y;
            }

            // 入力から入力方向を決定
            InputDirectionCondition inputDir = GetCurrentInputCondition(ref ctx, inputX, inputY);


            if (ctx.state.isGrounded)
            {
                if (ctx.actionCtx.isDodgeOffering && ctx.Systems.Dodge.canDashAttack || ctx.state.isDashOffering)
                {
                    attackToPlay = attackSet.Ground.dashSmash_Ground;
                    ctx.state.isDashOffering = false; // ダッシュ攻擊したらダッシュは終了！
                }
                else if (inputDir == InputDirectionCondition.High)
                    attackToPlay = attackSet.Ground.smashHi_Ground;
                else if (inputDir == InputDirectionCondition.Low)
                    attackToPlay = attackSet.Ground.smashLw_Ground;
                else
                    attackToPlay = attackSet.Ground.initialSmash_Ground;
            }
            else
            {
                if (ctx.actionCtx.isDodgeOffering && ctx.Systems.Dodge.canDashAttack || ctx.state.isDashOffering)
                {
                    attackToPlay = attackSet.Air.dashSmash_Air;
                    ctx.state.isDashOffering = false; // ダッシュ攻擊したらダッシュは終了！
                }
                else if (inputDir == InputDirectionCondition.High)
                {
                    if (state.canAerialHi)
                    {
                        attackToPlay = attackSet.Air.smashHi_Air;
                        state.canAerialHi = false;
                        state.hasAerialResetByHi = true;
                    }
                }
                else if (inputDir == InputDirectionCondition.Low)
                {
                    if (state.canAerialLw)
                    {
                        attackToPlay = attackSet.Air.smashLw_Air;
                        state.canAerialLw = false;
                    }
                }
                else if (state.canAerial)
                {
                    attackToPlay = attackSet.Air.initialSmash_Air;
                    state.canAerial = false;
                }

            }

            if (attackToPlay == null)
            {
                Debug.LogWarning($"⚠️ {ctx.myName}:HandleAttackLogic.GetAttackData : Smashデータを取得できませんでした！" +
                    $" (isGrounded={ctx.state.isGrounded}, " +
                    $"canAerialCombo={state.canAerial}, " +
                    $"attackSet.initialSmash_Air={attackSet.Air.initialSmash_Air?.name ?? "NULL"}" +
                    $" Frame:{GameDirector.Instance.currentTotalFrame})");
            }


            //ctx.Systems.BufferInput.ClearReservation(ref ctx); // リザーブをクリア
            ctx.currentAttackData = attackToPlay;
            ctx.aerial = state;

        }


        public void GetChargedSmashData(ref CharacterContext ctx)
        {
            AttackDataSO attackToPlay = null;
            float inputX = ctx.charaCtx.moveInput.x;
            float inputY = ctx.charaCtx.moveInput.y;

            InputDirectionCondition inputDir = GetCurrentInputCondition(ref ctx, inputX, inputY);

            var attackSet = ctx.MyAttackSet;
            var threshold = ctx.MyStats.battlePref.inputThreshold;

            // 溜めスマッシュ攻撃
            if (ctx.battleCtx.isCharged && GameDirector.Instance.BattleUI.TryConsumeStock())
            {
                if (ctx.state.isGrounded)  // 地上ため攻撃
                {
                    // 4方向＆ニュートラルのキー入力に応じて対応する溜めスマッシュを繰り出す
                    attackToPlay = inputDir switch
                    {
                        InputDirectionCondition.High => attackSet.ChargedGround.chargedSmashHi_Ground,
                        InputDirectionCondition.Low => attackSet.ChargedGround.chargedSmashLw_Ground,
                        InputDirectionCondition.Forward => attackSet.ChargedGround.chargedSmashFr_Ground,
                        InputDirectionCondition.Back => attackSet.ChargedGround.chargedSmashBk_Ground,
                        InputDirectionCondition.Neutral => attackSet.ChargedGround.chargedSmashNt_Ground,
                        _ => attackSet.ChargedGround.chargedSmashNt_Ground
                    };
                }
                else // 空中ため攻撃
                {
                    attackToPlay = inputDir switch
                    {
                        InputDirectionCondition.High => attackSet.ChargedAir.chargedSmashHi_Air,
                        InputDirectionCondition.Low => attackSet.ChargedAir.chargedSmashLw_Air,
                        InputDirectionCondition.Forward => attackSet.ChargedAir.chargedSmashFr_Air,
                        InputDirectionCondition.Back => attackSet.ChargedAir.chargedSmashBk_Air,
                        InputDirectionCondition.Neutral => attackSet.ChargedAir.chargedSmashNt_Air,
                        _ => attackSet.ChargedAir.chargedSmashNt_Air
                    };
                }
            }

            ctx.currentAttackData = attackToPlay;

        }




        void AerialResetProcess(ref CharacterContext ctx)
        {
            // エアリアル権判定は地上では無視
            if (ctx.state.isGrounded) return;

            if (ctx.aerial.hasAerialResetByHi)
            {
                AerialLimitReset(ref ctx);
                ctx.aerial.canAerialHi = false;
                ctx.aerial.hasAerialResetByHi = false;
            }

        }


        public void AerialLimitReset(ref CharacterContext ctx)
        {
            ctx.aerial.canAerial = true;
            ctx.aerial.canAerialHi = true;
            ctx.aerial.canAerialLw = true;
            ctx.aerial.hasAerialResetByHi = false;
        }




        public bool GetNextComboData(ref CharacterContext ctx)
        {
            AerialResetProcess(ref ctx);

            var attackSet = ctx.MyAttackSet;

            AttackDataSO nextAttack = null;
            AttackDataSO neutralFallback = null;  // 方向が一致しなかった時のための予備

            InputDirectionCondition currentInput; // 入力方向を入れる箱


            // 今押されたアクション（AttackかSmash）を取得
            ReservedAction inputAction = ctx.reservation.reservedAction;
            if (inputAction == ReservedAction.None)
            {
                // リザーブが無ければ現在の入力を採用
                inputAction = ctx.charaCtx.isSmashPress ? ReservedAction.Smash : ReservedAction.Attack;
                currentInput = GetCurrentInputCondition(ref ctx, ctx.charaCtx.moveInput.x, ctx.charaCtx.moveInput.y);
            }
            else
            {
                // リザーブがあればリザーブの入力を採用
                currentInput = GetCurrentInputCondition(ref ctx, ctx.reservation.reservedHInput, ctx.reservation.reservedVInput);
            }


            

            // コンボがあればどのコンボかを決定
            if (ctx.currentAttackData != null)
            {
                foreach (var der in ctx.currentAttackData.derivations)
                {
                    if (der.reserveType == inputAction)
                    {
                        // インスペクターで選んだ「条件」と「実際の入力」が一致するかチェック
                        if (der.directionCondition == currentInput && currentInput != InputDirectionCondition.Neutral)
                        {
                            nextAttack = der.nextAttack;
                            break;
                        }

                        if (der.directionCondition == InputDirectionCondition.Neutral)
                        {
                            neutralFallback = der.nextAttack;
                        }
                    }
                }
            }

            if (nextAttack == null)
            {
                nextAttack = neutralFallback;
            }

            Debug.Log($"⚔️{ctx.myName}: HandleAttackLogic ctx.currentAttackData = {ctx.currentAttackData}" +
                $"inputAction = {inputAction} currentInput = {currentInput} nextAttack = {nextAttack}");

            ctx.currentAttackData = nextAttack;

            // エアリアル判定を設定。
            // 滞空中にHi・Lw・通常　の３種類を１度ずつ出せる。
            // 空中Attackから空中スマッシュに繋がる。逆はムリ。
            // Hiを出すと　通常・Lw　の判定復活。　（←ここはアンロック制にする？）
            // ジャンプ or ドッジ　すると全判定復活。（←ここもアンロック制にする？）
            if ((nextAttack == attackSet.Air.attackHi_Air || nextAttack == attackSet.Air.smashHi_Air))
            {
                if (ctx.aerial.canAerialHi)
                {
                    ctx.aerial.canAerialHi = false;
                    ctx.aerial.hasAerialResetByHi = true;
                }
                else
                {
                    Debug.Log($"⚠️⚔️{ctx.myName}: HandleAttackLogic [ canAerialHi == false ] -> AttackEnd");
                    ctx.currentAttackData = null;
                    ctx.Systems.BufferInput.ClearReservation(ref ctx); // アタック失敗。リザーブもしっかり削除
                    return false;
                }
            }
            else if ((nextAttack == attackSet.Air.attackLw_Air || nextAttack == attackSet.Air.smashLw_Air))
            {
                if (ctx.aerial.canAerialLw)
                {
                    ctx.aerial.canAerialLw = false;
                }
                else
                {
                    Debug.Log($"⚠️⚔️{ctx.myName}: HandleAttackLogic [ canAerialLw == false ] -> AttackEnd");
                    ctx.currentAttackData = null;
                    ctx.Systems.BufferInput.ClearReservation(ref ctx); // アタック失敗。リザーブもしっかり削除
                    return false;
                }
            }
            else if (nextAttack == attackSet.Air.initialAttack_Air)
            {
                if (ctx.aerial.canAerial)
                {
                    ctx.aerial.canAerial = false;
                }
                else
                {
                    Debug.Log($"⚠️⚔️{ctx.myName}: HandleAttackLogic [ canAerial == false ] -> AttackEnd");
                    ctx.currentAttackData = null;
                    ctx.Systems.BufferInput.ClearReservation(ref ctx); // アタック失敗。リザーブもしっかり削除
                    return false;
                }
            }
            else if (nextAttack == attackSet.Air.initialSmash_Air)
            {
                if (ctx.aerial.canAerial)
                {
                    ctx.aerial.canAerial = false;
                }
                else
                {
                    ctx.currentAttackData = null;
                    ctx.Systems.BufferInput.ClearReservation(ref ctx); // アタック失敗。リザーブもしっかり削除
                    return false;
                }
            }

            Debug.Log($"⚔️{ctx.myName}: HandleAttackLogic [ Pass through Aerial Check. ]");

            // コンボがなければ入力から次の攻撃を決定
            if (nextAttack == null)
            {
                if (ctx.actionCtx.currentAction == ReservedAction.Attack && inputAction == ReservedAction.Smash)
                {
                    AttackToSmashSpecialCombo(ref ctx, currentInput);
                    //ctx.Systems.BufferInput.ClearReservation(ref ctx); // リザーブのお掃除♪
                    return true;
                }

                if (inputAction == ReservedAction.Attack) GetAttackData(ref ctx);
                else if (inputAction == ReservedAction.Smash) GetSmashData(ref ctx);
                Debug.LogAssertion($"{ctx.myName}: {this}❗️ コンボが見つかりませんでした。 通常技へ移行します" +
                    $" 👉️ {ctx.currentAttackData} Frame:{GameDirector.Instance.currentTotalFrame}");
                return false;
            }

            return true;
        }



        void AttackToSmashSpecialCombo(ref CharacterContext ctx, InputDirectionCondition inputDirection)
        {
            var attackSet = ctx.MyAttackSet;

            if (ctx.state.isGrounded)
            {
                if (inputDirection == InputDirectionCondition.High)
                {
                    ctx.currentAttackData = attackSet.Ground.smashHi_Ground;
                    return;
                }

                if (inputDirection == InputDirectionCondition.Low)
                {
                    ctx.currentAttackData = attackSet.Ground.smashLw_Ground;
                    return;
                }

                // 上下入力以外
                ctx.currentAttackData = attackSet.Ground.initialSmash_Ground;
                return;

            }
            else
            {
                if (inputDirection == InputDirectionCondition.High)
                {
                    ctx.currentAttackData = attackSet.Air.smashHi_Air;
                    return;
                }

                if (inputDirection == InputDirectionCondition.Low)
                {
                    ctx.currentAttackData = attackSet.Air.smashLw_Air;
                    return;
                }

                // 上下入力以外
                ctx.currentAttackData = attackSet.Air.initialSmash_Air;
                return;
            }

        }



        // 方向キーの先行入力値を enum に変換するヘルパー関数
        InputDirectionCondition GetCurrentInputCondition(ref CharacterContext ctx, float inputX, float inputY)
        {
            var threshold = ctx.MyStats.battlePref.inputThreshold;

            float absX = Mathf.Abs(inputX);
            float absY = Mathf.Abs(inputY);

            // 横よりも縦の入力が強く、かつ閾値を超えている場合
            if (absY > absX && absY > threshold)
            {
                return inputY > 0 ? InputDirectionCondition.High : InputDirectionCondition.Low;
            }

            // 縦よりも横の入力が強く、かつ閾値を超えている場合
            if (absX > absY && absX > threshold)
            {
                // 向いている方向と入力方向が同じなら「前」、逆なら「後ろ」
                return inputX > 0 && ctx.charaCtx.characterDirection > 0 ?
                    InputDirectionCondition.Forward : InputDirectionCondition.Back;
            }

            // どちらでもなければニュートラル
            return InputDirectionCondition.Neutral;
        }


        bool IsCharDirEqualReservedDir(ref CharacterContext ctx, float horizontalInput)
        {
            var threshold = ctx.MyStats.battlePref.inputThreshold;
            if (horizontalInput > threshold && ctx.charaCtx.characterDirection > 0) return true;
            if (horizontalInput < -threshold && ctx.charaCtx.characterDirection < 0) return true;
            return false;
        }


        public void TryTurnToInputDirection(ref CharacterContext ctx)
        {
            float targetHInput;

            if (ctx.reservation.reservedAction == ReservedAction.Attack || ctx.reservation.reservedAction == ReservedAction.Smash)
            {
                // リザーブがあればリザーブの入力を優先
                targetHInput = ctx.reservation.reservedHInput;
            }
            else
            {
                // リザーブがなければ現在の入力を採用
                targetHInput = ctx.charaCtx.moveInput.x;
            }

            var threshold = ctx.MyStats.battlePref.inputThreshold;
            if (Mathf.Abs(targetHInput) > threshold)
            {
                int newDir = targetHInput > 0 ? 1 : -1;
                ctx.charaCtx.characterDirection = newDir;
                ctx.physics.localScale = new Vector3(newDir, 1, 1);
                ctx.Systems.myBeer.ChangeMyLocalScale(ctx.physics.localScale);
                Debug.Log("ゆいにゃん：ふにゃっ!!? ふにゃぁあぁああぁぁぁぁぁんッッ////!!!!");
            }
        }

        // End Of Class
    }

    // End Of Name Space
}


