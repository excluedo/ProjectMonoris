using UnityEngine;using UnityEngine.Playables;using UnityEngine.Timeline;
using System;
using System.Linq;
using System.Collections.Generic;
using MonorisEngine.Directors;
using MonorisEngine.Core;
using MonorisEngine.Logic;
using MonorisEngine.Logic.EnemyAI;
using MonorisEngine.Physics;
using MonorisEngine.Defines;
using MonorisEngine.States;
using MonorisEngine.TimelineExtensions;
using MonorisEngine.UI;



namespace MonorisEngine.Controllers
{

    public class CharacterController : IController
    {
        ICharacterMonoBeer myBeer;
        AssamState assamFamily;
        public bool isAIControl { get; set; }

        public bool isGearCounting; // ギア押下カウント中
        public int gearHoldCounter; // ギアボタン押下カウンター

        // コンストラクタ
        public CharacterController(ref CharacterContext ctx)
        {
            myBeer = ctx.Systems.myBeer;
        }


        // プレイヤー属性からエネミー属性へと変換の際、このメソッドでエネミークラスを生成してあげる
        public void CreateEnemyAI(ref CharacterContext ctx)
        {
            CreateSystems.CreateAISystems(ref ctx);
            isAIControl = ctx.isAI;
        }

        // プロパティ
        public ICharacterMonoBeer GetMonoBeer => myBeer;


        // ステート遷移
        void ExecuteCurrentState(ref CharacterContext ctx)
        {
            assamFamily = ctx.Systems.State.GetBaseState;
            assamFamily.Execute(ref ctx);
        }
        public void EnterRequestState(ref CharacterContext ctx, AssamState state)
        {
            state.Enter(ref ctx);
        }
        public void ExecuteRequestState(ref CharacterContext ctx, AssamState state)
        {
            state.Execute(ref ctx);
        }



        public void Tick(ref CharacterContext ctx)
        {
            BrewContext(ref ctx); // 入力やAIの意思決定をロード

            // ヒットストップ処理
            if (ctx.state.isHitStopping || ctx.battleCtx.isAttackerHitStop)
            {
                ExecuteHitReactionTick(ref ctx);

                PourGoldenDrop(ref ctx);
                ctx.Systems.BufferInput.CatchBufferInput(ref ctx);

                // アタッカーはステート遷移させずにここでカウント
                if (ctx.battleCtx.isAttackerHitStop)
                {
                    if (--ctx.battleCtx.attackerHitStopCounter <= 0)
                    {
                        ctx.battleCtx.isAttackerHitStop = false;
                        ctx.battleCtx.isAttackerHitStopEndFrame = true;
                    }
                }
                else
                {
                    // ヒットストップステートでカウントを進める
                    ExecuteCurrentState(ref ctx);
                }

                return;
            }

            UpdateTimelineTime(ref ctx); // タイムラインの時間を進める


            CheckGroundProcess(ref ctx); // 接地判定

            ExecuteCurrentState(ref ctx); // 状態遷移（HSM）の実行

            DesideNextVelocity(ref ctx); // 速度リクエストの合算

            DesideNextGravity(ref ctx); // 重力計算

            FutureSightResolver(ref ctx); // 未来予知（めり込み・衝突検知）

            CheckMyDirection(ref ctx); // キャラの向きを更新

            UpdatePhysics(ref ctx); // 実際の移動量を Rigidbody2D.MovePosition（モニタ―フレームレート補完関数）にて適用

            ExecuteHitReactionTick(ref ctx); // 通常時のヒットリアクションチェック

            PourGoldenDrop(ref ctx); // 終端処理

            if (ctx.LayerSetting.myLayer == GameDirector.PlayerLayer)
            {
                UpdateDebugDisplay(ref ctx); // デバッグ表示
            }

        }



        public void ResetAIControllerInput(ref CharacterContext ctx)
        {
            ctx.charaCtx.moveInput = Vector2.zero;
            ctx.charaCtx.scopeInput = Vector2.zero;
            ctx.charaCtx.isTiltMoveStick = false;
            ctx.charaCtx.isTiltScopeStick = false;
            ctx.charaCtx.isAttackPress = false;
            ctx.charaCtx.isAttackDown = false;
            ctx.charaCtx.isAttackRelease = false;
            ctx.charaCtx.isSmashPress = false;
            ctx.charaCtx.isSmashDown = false;
            ctx.charaCtx.isSmashRelease = false;
            ctx.charaCtx.isSpecialPress = false;
            ctx.charaCtx.isSpecialDown = false;
            ctx.charaCtx.isSpecialRelease = false;
            ctx.charaCtx.isGuardDown = false;
            ctx.charaCtx.isGuardPress = false;
            ctx.charaCtx.isGuardRelease = false;
            ctx.charaCtx.isFlareDown = false;
            ctx.charaCtx.isFlarePress = false;
            ctx.charaCtx.isFlareRelease = false;
            ctx.charaCtx.isDodgePress = false;
            ctx.charaCtx.isDodgeDown = false;
            ctx.charaCtx.isDodgeRelease = false;
            ctx.charaCtx.isJumpPress = false;
            ctx.charaCtx.isJumpDown = false;
            ctx.charaCtx.isJumpRelease = false;
            ctx.charaCtx.isGearDown = false;
            ctx.charaCtx.isGearPress = false;
            ctx.charaCtx.isGearRelease = false;
        }



        void UpdateTimelineTime(ref CharacterContext ctx)
        {
            var director = ctx.PlayableDirector;
            if (director.state != PlayState.Playing) return;

            // 現在再生中のクリップの情報をスキャンして取得
            TimelineClip activeClip = ctx.Systems.TimelineAnalizer.GetActiveClip(director);

            if (activeClip != null)
            {
                // クリップのアセットからリピート設定を抜く
                if (activeClip.asset is AttackPlayableAsset attackAsset && attackAsset.targetAttackSetting.enableRepeat)
                {
                    double nextTime = director.time + ctx.deltaTime;

                    // もし次の１コマが終了時間を超えてしまうなら
                    if (nextTime >= activeClip.end)
                    {
                        // 指定回数のリピートが終わるまで、時間を「クリップの開始位置」に強制巻き戻し
                        if (ctx.attack.repeatIndex < attackAsset.targetAttackSetting.repeatCount - 1)
                        {
                            ctx.attack.repeatIndex++; // リピート数をカウントアップ
                            director.time = activeClip.start; // ⏱️ 時をかけるアサッム！開始地点へワープ！
                            director.Evaluate(); // 強制再評価
                            return; // ワープした瞬間はここで処理を終える
                        }
                        else
                        {
                            // 指定回数ループしきったらカウントをリセットして次のクリップへ
                            ctx.attack.repeatIndex = 0;
                        }
                    }
                }
            }

            // 通常進行
            director.time += ctx.deltaTime; // タイムラインの時間を進める
            director.Evaluate(); // タイムラインを強制的に評価・更新

        }




        void BrewContext(ref CharacterContext ctx)
        {
            var input = GameDirector.Instance.input;

            // AIならば
            if (ctx.isAI && !ctx.state.isHitStopping)
            {
                if (ctx.MyAIBehavior != null) // AIのふるまいSOがアタッチされていれば
                {
                    if (ctx.MyAIBehavior.enemyPhases.Length > 0) // AI行動が1つでも設定されていれば
                    {
                        // AIの前フレームの入力をリセットする
                        ResetAIControllerInput(ref ctx);

                        // AIコントロールフラグが ON ならAI制御！
                        if (isAIControl)
                        {
                            if (ctx.AISystems.EnemyAI == null)
                            {
                                CreateSystems.CreateAISystems(ref ctx);
                            }

                            ctx.AISystems.EnemyAI.DecideNextAction(ref ctx);
                        }
                    }
                }
            }
            // コントローラ入力ならば
            else
            {
                ctx.charaCtx.moveInput = input.moveInput;
                ctx.charaCtx.scopeInput = input.scopeInput;
                ctx.charaCtx.isTiltMoveStick = ctx.Systems.Moving.IsTiltMoveStick(ref ctx);
                ctx.charaCtx.isTiltScopeStick = ctx.Systems.Scope.IsTiltScopeStick(ref ctx);
                ctx.charaCtx.isAttackDown = input.isAttackDown;
                ctx.charaCtx.isAttackPress = input.isAttackPress;
                ctx.charaCtx.isAttackRelease = input.isAttackRelease;
                ctx.charaCtx.isSmashDown = input.isSmashDown;
                ctx.charaCtx.isSmashPress = input.isSmashPress;
                ctx.charaCtx.isSmashRelease = input.isSmashRelease;
                ctx.charaCtx.isSpecialDown = input.isSpecialDown;
                ctx.charaCtx.isSpecialPress = input.isSpecialPress;
                ctx.charaCtx.isSpecialRelease = input.isSpecialRelease;
                ctx.charaCtx.isGuardDown = input.isGuardDown;
                ctx.charaCtx.isGuardPress = input.isGuardPress;
                ctx.charaCtx.isGuardRelease = input.isGuardRelease;
                ctx.charaCtx.isFlareDown = input.isFlareDown;
                ctx.charaCtx.isFlarePress = input.isFlarePress;
                ctx.charaCtx.isFlareRelease = input.isFlareRelease;
                ctx.charaCtx.isDodgeDown = input.isDodgeDown;
                ctx.charaCtx.isDodgePress = input.isDodgePress;
                ctx.charaCtx.isDodgeRelease = input.isDodgeRelease;
                ctx.charaCtx.isJumpDown = input.isJumpDown;
                ctx.charaCtx.isJumpPress = input.isJumpPress;
                ctx.charaCtx.isJumpRelease = input.isJumpRelease;
                ctx.charaCtx.isGearDown = input.isGearDown;
                ctx.charaCtx.isGearPress = input.isGearPress;
                ctx.charaCtx.isGearRelease = input.isGearRelease;

                /* Down = 押された瞬間
                 * Press = 押されている間
                　Release = 離した瞬間*/

                if (input.isJumpDown)
                    Debug.Log($"{ctx.myName}:　JumpDown  Frame:{GameDirector.Instance.currentTotalFrame}");
                if (input.isDodgeDown)
                    Debug.Log($"{ctx.myName}:　DodgeDown  Frame:{GameDirector.Instance.currentTotalFrame}");
                if (input.isAttackDown)
                    Debug.Log($"{ctx.myName}:　AttackDown  Frame:{GameDirector.Instance.currentTotalFrame}");
                if (input.isSmashDown)
                    Debug.Log($"{ctx.myName}:　SmashDown  Frame:{GameDirector.Instance.currentTotalFrame}");
                if (input.isFlareDown)
                    Debug.Log($"{ctx.myName}:　FlareDown  Frame:{GameDirector.Instance.currentTotalFrame}");

            }


            ctx.physics.position = ctx.Systems.myBeer.GetMyPosition;
            ctx.physics.localScale = ctx.Systems.myBeer.GetMyLocalScale();
            ctx.physics.mass = ctx.Systems.myBeer.GetMyMass();
            ctx.physics.myAABB = ctx.MyCollider.bounds; // AABBの更新

            ctx.physics.previousPosition = ctx.physics.position;

            // 攻撃中はここでフレームを進める。
            if (!ctx.state.isHitStopping || !ctx.battleCtx.isAttackerHitStop)
            {
                if (ctx.state.isAttacking || ctx.state.isAttackComboReception || ctx.state.isAttackFollowThrough)
                {
                    ctx.attack.currentFrame++;
                    ctx.attack.currentTotalFrames++;
                    ctx.attack.currentStepFrame++;
                    if (ctx.battleCtx.isDuringHitActive)
                        ctx.attack.currentHitDuration++;
                }
            }

            // 全スキルのクールダウンタイマーをマイナス
            foreach (var key in ctx.battleCtx.skillCoolMap.Keys.ToList())
            {
                ctx.battleCtx.skillCoolMap[key]--;
                if (ctx.battleCtx.skillCoolMap[key] <= 0) ctx.battleCtx.skillCoolMap.Remove(key);
            }

            // ギア押下カウンター
            ctx.charaCtx.isGearHold = false;
            ctx.charaCtx.isGearTap = false;

            if (ctx.charaCtx.isGearDown)
            {
                isGearCounting = true;
                gearHoldCounter = 0;
            }

            if (isGearCounting)
            {
                if (ctx.charaCtx.isGearPress)
                {
                    gearHoldCounter++;
                    if (gearHoldCounter >= 12)
                    {
                        ctx.charaCtx.isGearHold = true; // 12F到達の瞬間だけ true
                        isGearCounting = false; // 押しっぱなしでの再発火を防止
                    }
                }
                else
                {
                    ctx.charaCtx.isGearTap = true; // 短押し成立
                    isGearCounting = false;
                }
            }

        }


        void PourGoldenDrop(ref CharacterContext ctx)
        {
            ctx.battleCtx.isAttackerHitStopEndFrame = false; // アタッカー用ヒットストップ終了のお知らせ

            // ステート遷移フラグ等を折る
            ctx.charaCtx.hasStateTransitioned = false;
            ctx.charaCtx.isLv1Executed = false;
            ctx.charaCtx.isLv2Executed = false;

            ctx.physics.deltaNormal = (Vector2)ctx.physics.position - ctx.physics.previousPosition;

            ctx.charaCtx.isCharDirEqualInputDir = CheckCharaDirEqualInputDir(ref ctx);
            ctx.charaCtx.isCharDirIgnoreInputDir = CheckCharaDirIgnoreInputDir(ref ctx);
            ctx.charaCtx.justGroundingFrame = false;

            ctx.Systems.myBeer.ChangeMyLocalScale(ctx.physics.localScale);

            if (ctx.state.isGrounded)
            {
                CatchTheGround(ref ctx); // 地面にぴったんこ
            }


        }

        
        // 地面にぴったんこ
        void CatchTheGround(ref CharacterContext ctx)
        {
            // 上昇中、またはジャンプ中はキャッチしない
            if (ctx.physics.deltaNormal.y > 0.01f || ctx.actionCtx.isJumpOffering) return;

            // 法線が急変動したときは地面にぴったんこしない
            // 🌟 距離の2乗で比べることで、CPUの計算負荷を劇的に全置換（削減）！
            if ((ctx.physics.currentGroundNormal - ctx.physics.currentWorkingNormal).sqrMagnitude > 0.0001f)
                return;

            ////アイドルステートかつ平面ならぴったんこしない
            //if (ctx.state.isIdling && Mathf.Abs(ctx.physics.currentGroundNormal.x) < 0.01f)
            //    return;

            float dist = ctx.physics.myAABB.min.y - ctx.physics.currentGroundCollider.bounds.max.y;

            if (Math.Abs(dist) > 0.001f) // else 十分ぴったんこなら何もしない
                ctx.Systems.myBeer.ChangeMyPosition(new Vector2(0, -dist));
        }



        void CheckGroundProcess(ref CharacterContext ctx)
        {
            bool wasGrounded = ctx.state.isGrounded;

            //if (CheckLeaveTheGround() == false) // 離陸アクション中でなければ
            //{
            // 設置判定
            bool grounded = ctx.state.isGrounded = ctx.Systems.GroundAABB.FloorChecker(ref ctx);

            if (grounded)
            {
                Collider2D col = ctx.Systems.GroundAABB.GetClosestFloorCollider;
                ctx.physics.currentGroundCollider = col;
                ctx.physics.currentGroundTransform = col.transform;
                // IDと法線の同期（AABBなので法線は常に真上
                ctx.physics.currentGroundNormal = Vector2.up;
                ctx.physics.currentWorkingNormal = Vector2.up;
                ctx.state.isGrounded = true;

                if (!wasGrounded) ctx.charaCtx.justGroundingFrame = true; // 接地した瞬間のフレーム！
            }
            else
            {
                // 接地する床は無かった
                ctx.state.isGrounded = false;
            }
            //else
            //{
            //    // 離陸系アクション中
            //    ctx.state.isGrounded = false;
            //}

            if (wasGrounded && !ctx.state.isGrounded && !ctx.actionCtx.isJumpOffering)
            {
                ctx.actionCtx.coyoteFrameCounter = ctx.MyStats.jumpPref.coyoteTimeFrames;
                Debug.Log($"{ctx.myName} : {GetType().Name}<color=cyan>✨コヨーテお守り、ステート遷移前に授与完了！</color>");
            }
        }



        // スペシャル攻撃実行前フリーズ状態（GameDirectorから呼ばれる）
        public void PlaySpecialEnter(ref CharacterContext ctx)
        {
            ctx.Systems.SpecialEnter.Tick(ref ctx);
        }

        // スペシャル攻撃実行命令！（SpecialAttackStartLogicから呼ばれる）
        public void ExecuteSpecialRequest(CharacterContext ctx, SpecialAttackType type, AttackSet set)
        {
            //this.ctx = ctx;

            ////provideAttackData.ExecuteSpecialAttack(ref ctx, type, set);

            //return this.ctx;
        }



        /// <summary>
        /// キャラの向きとと入力の方向が同じかどうかの判定。
        /// 入力がない場合も false を返す。
        /// </summary>
        /// <returns>キャラクターの向きとスティック入力X軸の向きが同じなら true</returns>
        bool CheckCharaDirEqualInputDir(ref CharacterContext ctx)
        {
            var moveInput = GameDirector.Instance.input.moveInput;
            if (moveInput.x >= 0.2f && ctx.charaCtx.characterDirection >= 0) return true;
            if (moveInput.x <= -0.2f && ctx.charaCtx.characterDirection == -1) return true;
            return false;
        }

        /// <summary>
        /// キャラの向きとと入力の方向が逆かどうかの判定。
        /// 入力がない場合も false を返す。
        /// </summary>
        /// <returns>キャラクターの向きとスティック入力X軸の向きが逆なら true</returns>
        bool CheckCharaDirIgnoreInputDir(ref CharacterContext ctx)
        {
            var moveInput = GameDirector.Instance.input.moveInput;
            if (moveInput.x >= 0.2f && ctx.charaCtx.characterDirection == -1) return true;
            if (moveInput.x <= -0.2f && ctx.charaCtx.characterDirection >= 0) return true;
            return false;
        }




        public void ShadingPrefab(ref CharacterContext ctx, GameObject _prefab, Vector2 position, int facingDir)
        {
            ctx.Systems.myBeer.ShadingPrefab(_prefab, position, facingDir);
        }

        public void CreateExclamationMark(ref CharacterContext ctx, Vector2 position, int facingDir)
        {
            ctx.Systems.myBeer.CreateExclamationMark(position, facingDir);
        }






        // ※※※　現在はGameDirectorでフリーズかけているけど仕様によってはこっち使うかも？？
        //AssamTea HandleSpecialEnterFreezing(AssamTea ctx)
        //{
        //    this.ctx = ctx;

        //    if (GameDirector.Instance.isSpecialReserved)
        //    {
        //        _gravity.PushGravityRequest(this.ctx, 0);
        //        _moving.PushVelocityRequest(this.ctx, Vector2.zero, VelocityMode.Set);

        //        return this.ctx;
        //    }
        //    else
        //    {
        //        return this.ctx;
        //    }
        //}


        void DesideNextVelocity(ref CharacterContext ctx)
        {
            // VelocityQueueの中身を抽出してガッチャンコし、CurrentVelocityを更新
            ctx.Systems.Moving.ConbineVelocityQueue(ref ctx);

            // ホライゾンタルマルチ適用
            ctx.physics.currentVelocity.x *= Mathf.Clamp01(ctx.actionCtx.horizontalMovePercentage);
            // バーティカルマルチ適用
            ctx.physics.currentVelocity.y *= Mathf.Clamp01(ctx.actionCtx.verticalMovePercentage);

            //// 接地中であれば
            //if (ctx.state.isGrounded && !ctx.actionCtx.isJumpOffering && ctx.physics.currentVelocity.y <= 0.0001f)
            //    ctx.physics.currentVelocity.y = 0;

        }

        void DesideNextGravity(ref CharacterContext ctx)
        {
            // GravityRequestがあれば適用
            bool hasRequest = ctx.Systems.Gravity.ApplyGravityRequest(ref ctx);

            // なければ通常重力
            if (hasRequest == false)
                ctx.Systems.Gravity.ApplyCollectGravity(ref ctx);

            // バーティカルマルチ適用
            ctx.physics.currentGravity *= ctx.actionCtx.verticalMovePercentage;

        }


        void FutureSightResolver(ref CharacterContext ctx)
        {
            // 障害物を加味して次の速度を変更し、ctx.physics.movingThisFrameに格納
            ctx.Systems.Caster.CastAndResolvePath(ref ctx);
        }



        void  CheckMyDirection(ref CharacterContext ctx)
        {
            // ドッジ中は向きを変えない
            if (ctx.actionCtx.isDodgeOffering) return;

            // Sumo中は向きを変えない
            if (ctx.state.isSumoOffering) return;

            // ブレイク中は向きを変えない
            if (ctx.battleCtx.isBroken) return;

            if (ctx.MySprite.transform.localScale != ctx.physics.localScale)
                ctx.Systems.myBeer.ChangeMyLocalScale(ctx.physics.localScale);
        }

        // 物理演算の実行。
        //
        // 🍙🍙🍙🍙🍙🍙＊＊＊＊＊物理演算の実行。じゃないがあああ！！！！
        //                      ここでVelocityQueueをガッチャンコするのですよ！！！！！！
        //                      忘れないでくださあああああああああああああい！！！！！！！！！
        //
        //  ↑完了しました。
        //
        void UpdatePhysics(ref CharacterContext ctx)
        {
            // 現在速度
            Vector2 velocity = ctx.physics.currentVelocity;
            // 実際の移動量
            Vector2 moveAmount = ctx.physics.movingThisFrame;
            // 現在重力
            float gravity = ctx.physics.currentGravity;

            // 速度計算
            float nextVY = velocity.y - gravity * ctx.deltaTime;

            // 落下速度が無限にマイナス加算されるのを防ぐため、秒速-３０mを終端速度とする
            nextVY = Mathf.Max(nextVY, -30f);

            ctx.physics.currentVelocity = new Vector2(velocity.x, nextVY);

            // 実体の移動
            ctx.Systems.myBeer.ChangeMyPosition(moveAmount);
        }



        void ExecuteHitReactionTick(ref CharacterContext ctx)
        {
            // ヒット時のノックバック・フラッシュ・シェイク
            ctx.Systems.HitReaction.Tick(ref ctx);

            // ブレイク状態でのフレームカウント
            ctx.Systems.Health.Tick(ref ctx);
        }


        public void StopDyson(ref CharacterContext ctx)
        {
            ctx.battleCtx.isApplyDysonForce = false;
            ctx.physics.currentVelocity *= 0.1f; // 慣性を優しくオフ！
        }


       


        void UpdateDebugDisplay(ref CharacterContext ctx)
        {
            // プレイヤー版デバッグディスプレイ
            GameDirector.Instance.UpdateDebugDisplay(ref ctx);
        }

    }

}
