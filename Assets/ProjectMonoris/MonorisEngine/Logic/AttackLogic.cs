using UnityEngine;using UnityEngine.Playables;using UnityEngine.Timeline;
using System.Collections.Generic;
using MonorisEngine.Directors;
using MonorisEngine.Core;
using MonorisEngine.Defines;
using MonorisEngine.TimelineExtensions;


namespace MonorisEngine.Logic
{

    public class AttackLogic : IAttackLogic
    {

        private static readonly Dictionary<
            TimelineAsset, (List<AttackSettingSO> settings, int totalFrames, int cancelableFrame)>
            _timelineParameterCache =
            new Dictionary<TimelineAsset, (List<AttackSettingSO> settings, int totalFrames, int cancelableFrame)>();

        Collider2D[] hitResults;
        ContactFilter2D attackFilter;
        List<Collider2D> alreadyHitEnemies;

        Vector2 attackPosition;
        PrefabShadeSetting[] shadeSettings;
        List<ShadingPrefabData> prefabDataList;

        bool isShadingPrefab;

        int counter_AttackStart;
        int counter_HitDuration;
        int counter_AttackEnd;



        public AttackLogic(LayerMask myLayer)
        {
            attackFilter.useLayerMask = true;
            attackFilter.useTriggers = false; // Collide2Dのトリガー属性のものには攻撃しない（アイテムとかに当たらないように)
            var _inst = GameDirector.Instance;

            // 自分が攻撃するレイヤー
            bool isPlayer = (GameDirector.Instance.playerLayer.value & myLayer.value) != 0;
            LayerMask targetLayer = isPlayer ? _inst.enemyHitBoxLayer : _inst.playerHitBoxLayer;
            attackFilter.SetLayerMask(targetLayer);

            hitResults = new Collider2D[30];
            alreadyHitEnemies = new List<Collider2D>();
            prefabDataList = new List<ShadingPrefabData>();
        }


        public void ChangeMyTargetLayer(bool isPlayer, string gameObjectName)
        {
            var inst = GameDirector.Instance;
            // 自分が攻撃するレイヤーをチェンジ！
            LayerMask targetLayer = isPlayer ? inst.enemyHitBoxLayer : inst.playerHitBoxLayer;
            attackFilter.SetLayerMask(targetLayer);

            // ここからデバッグログ用
            List<string> layerNames = new List<string>();
            for (int i = 0; i < 32; i++)
            {
                // i番目のビットが立っているかチェック！
                if ((attackFilter.layerMask.value & (1 << i)) != 0)
                {
                    layerNames.Add(LayerMask.LayerToName(i));
                }
            }

            string resultNames = layerNames.Count > 0 ? string.Join(", ", layerNames) : "なし(Nothing)";
            Debug.Log($"<color=yellow>{gameObjectName}: [AttackFilter] 設定された対象レイヤー【{resultNames}】（MaskValue : {targetLayer.value})</color>");
        }


        public bool TryAttack(ref CharacterContext ctx)
        {
            // まず入力からAttackDataをゲット
            ctx.Systems.AttackHandler.GetAttackData(ref ctx);

            if (ctx.currentAttackData == null)
            {
                Debug.LogError($"⚠️ {ctx.myName}: {this} GetAttackData での AttackData の取得に失敗しました。");
                return false;
            }

            // 攻撃不能の状態異常やスタミナ不足などで
            // 攻撃ができなければここに記述


            return true; // 全ての条件をクリア！

        }


        public void AttackInitialization(ref CharacterContext ctx)
        {
            var data = ctx.currentAttackData;

            if (data == null)
            {
                Debug.LogError($"⚠️ {ctx.myName}: AttackData が Null です。");
                ctx.state.isAttacking = false;
                return;
            }

            if (ctx.battleCtx.skillCoolMap.ContainsKey(data))
            {
                Debug.Log($"{ctx.myName}: クールタイム中のため、{data} は発動できません。");
                ctx.state.isAttacking = false;
                return;
            }

            // 技のクールダウンタイマーをセット（初めて使う技なら Dictionary が自動登録してくれる）
            ctx.battleCtx.skillCoolMap[data] = data.coolDownTime;


            if (data.timeline演出 == null)
            {
                Debug.LogError($"⚠️ {ctx.myName}: 技『{ctx.currentAttackData?.attackName}』の Timeline演出 または クリップが未設定です！");
                ctx.state.isAttacking = false;
                return;
            }
            

            List<AttackSettingSO> settings = null;
            int totalFrames = 0;
            int cancelableFrame = 0;


            // ダッシュ攻撃ならば
            if (ctx.actionCtx.isDodgeOffering || ctx.state.isDashOffering)
            {
                // スティック入力があれば入力方向に向きを更新
                if (Mathf.Abs(ctx.charaCtx.moveInput.x) > ctx.MyStats.battlePref.inputThreshold)
                {
                    ctx.charaCtx.characterDirection = ctx.charaCtx.moveInput.x > 0.2f ? 1 : -1;
                    ctx.Systems.myBeer.ChangeMyLocalScale(new Vector2(ctx.charaCtx.characterDirection, 1));
                }
            }


#if UNITY_EDITOR
            // 辞書に技をキャッシュせず、毎回攻擊を組み立てる（Timelineウィンドウの変更を直ちに反映させる！）
            (settings, totalFrames) = ctx.Systems.TimelineAnalizer.ExtractSettingsFromTimeline(
                ref ctx, ctx.PlayableDirector);
            cancelableFrame = ctx.currentAttackData.cancelableFrame;
            ctx.attack.settings = settings.ToArray();
            ctx.currentAttackData.reach = CalculateEffectiveReach(ref ctx);

#else

                totalFrames = data.totalFrames;
                cancelableFrame = data.cancelableFrame;

#endif

            if (ctx.currentAttackData.cancelableFrame <= 0)
            {
                ctx.currentAttackData.cancelableFrame = totalFrames;
            }

            // 組み立てられたsettings（リスト）をCTXへ流し込む
            ctx.attack.settings = settings.ToArray();
            ctx.attack.totalAttackFrames = totalFrames;

            ctx.state.isHitStopping = false;
            ctx.battleCtx.isDuringHitActive = false;

            alreadyHitEnemies.Clear(); // 新しくアタックを開始する瞬間、敵のヒット記憶を  HappyDelete !!!

            ctx.actionCtx.verticalMovePercentage = settings[0].verticalMovePercentage / 100.0f; // バーティカルフリィィィズ!!!◀では無くなった。
            ctx.actionCtx.horizontalMovePercentage = settings[0].horizontalMovePercentage / 100.0f;

            ctx.attack.repeatIndex = 0;

            var atk = ctx.currentAttackData;
            if (atk.hitStartFrame == 0 && atk.cancelableFrame == 0 )
            {
                Debug.LogError($"{ctx.myName}: スキル '{atk.name}' の解析データが初期値のままです！" +
                    $"AttackStudio等でAnalyzerを通してください。");
            }


            // 全リピート攻撃で一度の踏込移動
            if (ctx.attack.settings[ctx.attack.hitIndex].isLinearContinuousMove)
                ctx.attack.totalStepFrames =
                    ctx.attack.settings[ctx.attack.hitIndex].StepFrames * ctx.attack.settings[ctx.attack.hitIndex].repeatCount;
            // リピート毎に踏込移動
            else ctx.attack.totalStepFrames = ctx.attack.settings[ctx.attack.hitIndex].StepFrames;

            Debug.Log($"{data.attackName} is in active !!");
            Debug.Log($"✨ <color=yellow>【AssamTea-Brew-Success】</color> 技名: {data.attackName} | " +
          $"総ステップ数: {ctx.attack.settings.Length}個 | " +
          $"総フレーム数: {ctx.attack.totalAttackFrames}f | " +
          $"キャンセル可能F: {ctx.currentAttackData.cancelableFrame}f");

            // 👣 【おまけのステップ内訳スキャン】
            for (int k = 0; k < ctx.attack.settings.Length; k++)
            {
                var step = ctx.attack.settings[k];
                Debug.Log($"  ↳ 🧱 属性: {step.attribute} | ステップ[{k}]: F数: {step.StepFrames}f | 判定F: {step.hitStartFrame}f〜 | " +
                $"HitDuration: {step.hitDuration} | ダメージ: {step.damage}");
            }

            // 前回のDyson記録をリセット
            ctx.Systems.Damage.ClearDysonTargetList();
        }


        EffectiveReach CalculateEffectiveReach(ref CharacterContext ctx)
        {
            // リーチ計算用
            float totalAdvanceDistance = 0f;
            float attackingMove = 0f;
            int attackingFrames = 0;
            int hitStartFrame = 0;
            float reach_Xmax = float.MinValue;
            float reach_Xmin = float.MaxValue;
            float reach_Ymax = float.MinValue;
            float reach_Ymin = float.MaxValue;
            Vector2 attackPoint = ctx.MyAttackPoint.localPosition;
            EffectiveReach effectiveReach = new EffectiveReach { Xmax = 0, Xmin = 0, Ymax = 0, Ymin = 0 };

            // AttackStart▶HitDuration▶AttackEnd の正当性チェック用
            counter_AttackStart = 0;
            counter_HitDuration = 0;
            counter_AttackEnd = 0;


            foreach (var step in ctx.attack.settings)
            {
                if (step.attribute == ThisClipAttribute.AttackStart)
                {
                    counter_AttackStart++;
                    hitStartFrame += step.TotalClipFrames;
                    attackingFrames += step.TotalClipFrames;
                    attackingMove = step.moveDistance;

                    if (!CheckLegitimacy()) return LegitimacyAlert(ref ctx); // AttackStart▶HitDuration▶AttackEnd の正当性チェック
                }
                else if (step.attribute == ThisClipAttribute.HitDuration)
                {
                    counter_HitDuration++;
                    attackingFrames += step.TotalClipFrames;

                    if (!CheckLegitimacy()) return LegitimacyAlert(ref ctx); // AttackStart▶HitDuration▶AttackEnd の正当性チェック

                    // 攻擊範囲の設定が無ければ射程０でリターン
                    // （つまりステップの１撃目の攻撃判定を作り忘れたら、２撃目があっても射程０になるってことだから注意しようね。） 
                    if (step.hitboxList.Count == 0)
                    {
                        // 一応明示的に０にしてリターンしちゃいます
                        return new EffectiveReach { Xmax = 0, Xmin = 0, Ymax = 0, Ymin = 0 };
                    }

                    foreach (var _hitBox in step.hitboxList)
                    {
                        float Xmax = float.MinValue;
                        float Xmin = float.MaxValue;
                        float Ymax = float.MinValue;
                        float Ymin = float.MaxValue;

                        if (_hitBox.hitboxType == HitboxType.Box) // （Box の回転までは考慮にいれなくて良いかなと判断しました。）
                        {
                            // 攻擊のリーチを算出
                            Xmax = attackPoint.x + _hitBox.offset.x + _hitBox.hitboxSize.x;
                            Xmin = attackPoint.x + _hitBox.offset.x;
                            Ymax = attackPoint.y + _hitBox.offset.y + (_hitBox.hitboxSize.y * 0.5f);
                            Ymin = attackPoint.y + _hitBox.offset.y - (_hitBox.hitboxSize.y * 0.5f);
                        }
                        else if (_hitBox.hitboxType == HitboxType.Circle)
                        {
                            // 攻擊のリーチを算出
                            Xmax = attackPoint.x + _hitBox.offset.x + _hitBox.hitboxSize.x;
                            Xmin = attackPoint.x + _hitBox.offset.x - _hitBox.hitboxSize.x;
                            Ymax = attackPoint.y + _hitBox.offset.y + _hitBox.hitboxSize.y;
                            Ymin = attackPoint.y + _hitBox.offset.y - _hitBox.hitboxSize.y;
                        }

                        // 現在の取得値よりリーチが広ければ、リーチを更新（hitBoxが1つだけならここはいらないんだけどね）
                        reach_Xmax = reach_Xmax < Xmax ? Xmax : reach_Xmax;
                        reach_Xmin = reach_Xmin > Xmin ? Xmin : reach_Xmin;
                        reach_Ymax = reach_Ymax < Ymax ? Ymax : reach_Ymax;
                        reach_Ymin = reach_Ymin > Ymin ? Ymin : reach_Ymin;
                    }

                    // 念のため初期値だったら０に変更しときます。
                    if (reach_Xmax == float.MinValue) reach_Xmax = 0;
                    if (reach_Xmin == float.MaxValue) reach_Xmin = 0;
                    if (reach_Ymax == float.MinValue) reach_Ymax = 0;
                    if (reach_Ymin == float.MaxValue) reach_Ymin = 0;

                }
                else if (step.attribute == ThisClipAttribute.AttackEnd)
                {
                    counter_AttackEnd++;
                    attackingFrames += step.TotalClipFrames;

                    if (!CheckLegitimacy()) return LegitimacyAlert(ref ctx); // AttackStart▶HitDuration▶AttackEnd の正当性チェック

                    // AttackStart から HitDuration までの間に移動した距離を加算
                    totalAdvanceDistance += attackingMove / attackingFrames * hitStartFrame;

                    // リーチを組み立ててリターン！（ステップの初撃のリーチだけを参照するってことです）
                    effectiveReach = new EffectiveReach
                    {
                        Xmax = totalAdvanceDistance + reach_Xmax,
                        Xmin = totalAdvanceDistance + reach_Xmin,
                        Ymax = reach_Ymax,
                        Ymin = reach_Ymin
                    };

                    return effectiveReach;

                }
                else
                {
                    // 総移動距離を更新
                    totalAdvanceDistance += step.moveDistance;
                }

            }

            return effectiveReach;
        }

        bool CheckLegitimacy() // 正当性チェック
        {
            // AttackStart -> HitDuration -> AttackEnd の流れになっているかどうかチェキ！
            if (counter_AttackStart > 1 || counter_HitDuration > 1 || counter_AttackEnd > 1) return false;
            if (counter_AttackStart == 0 && counter_HitDuration > 0) return false;
            if (counter_AttackStart == 0 && counter_AttackEnd > 0) return false;
            if (counter_AttackStart == 1 && counter_HitDuration == 0 && counter_AttackEnd == 1) return false;

            return true;
        }

        EffectiveReach LegitimacyAlert(ref CharacterContext ctx)
        {
            Debug.LogWarning($"⚠️ {ctx.myName}: [AnalyzeAndBuildLogic] " +
                        $"AttackStart▶HitDuration▶AttackEnd の並びが適切でない為、射程計算ができませんでした。 ");

            return new EffectiveReach { Xmax = 0, Xmin = 0, Ymax = 0, Ymin = 0 };
        }



        public float CalculateAttackMovingX(ref CharacterContext ctx)
        {
            var data = ctx.currentAttackData;
            if (data == null) return 0f;

            // フレームのズレがあればバックファイア（リコイル）しちゃうので一応防止
            if (ctx.attack.currentStepFrame >= ctx.attack.totalStepFrames) return 0f;

            var stats = ctx.MyStats;
            var setting = ctx.attack.settings[ctx.attack.hitIndex];

            float nextX;

            int facingDir = ctx.charaCtx.characterDirection;

            float D = setting.moveDistance;
            float F = Mathf.Max(1, ctx.attack.totalStepFrames);
            float t = (float)ctx.attack.currentStepFrame;
            float R = Mathf.Clamp(setting.moveR, -1.0f, 1.0f);

            float velocityX = (D / F) * (1.0f + R - (2.0f * R * t / F));

            float weak = stats.battlePref.weakMoveMult;
            float normal = stats.battlePref.defaultMoveMult;
            float strong = stats.battlePref.strongMoveMult;

            if (setting.originalMovingMult)
            {
                weak = setting.weakMovingMult;
                normal = setting.normalMovingMult;
                strong = setting.strongMovingMult;
            }

            if (setting.stopInputMultiple)
            {
                nextX = velocityX * facingDir * normal;
            }
            else if (Mathf.Abs(ctx.charaCtx.moveInput.x) < 0.5f)
            {
                nextX = velocityX * facingDir * normal;
            }
            else if (Mathf.Sign(ctx.charaCtx.moveInput.x) == facingDir)
            {
                nextX = velocityX * facingDir * strong;
            }
            else
            {
                nextX = velocityX * facingDir * weak;
            }

            if (!float.IsFinite(nextX)) nextX = 0.0f;

            return nextX * ctx.attack.secPerFrame * ctx.actionCtx.horizontalMovePercentage;
        }



        public void HandleDuringHitActive(ref CharacterContext ctx)
        {

            // hitDulation（攻撃判定持続時間）中の処理
            ExecuteHitCheck(ref ctx, ctx.attack.currentHitDuration == 1);

        }



        // *******とりまここはあとまわし
        public void HandleShadingPrefab(ref CharacterContext ctx)
        {
            if (ctx.attack.settings[ctx.attack.hitIndex].isShadingPrefab)
            {
                MakeShadingPrefabList();
                ctx = ShadingPrefab(ctx);
            }
        }


        /// <summary>
        /// アタック終了処理
        /// </summary>
        public void FinalizeAttack(ref CharacterContext ctx)
        {
            StopAttackSequence(ref ctx);
            ResetCombatPosture(ref ctx);
            ctx.PlayableDirector.Stop();

            ctx.Systems.Broadcaster.BroadcastActionFinalize(ref ctx, ActionType.Attack);
        }




        void ExecuteHitCheck(ref CharacterContext ctx, bool isNewAttack)
        {
            if (ctx.currentAttackData == null) return;
            if (isNewAttack) alreadyHitEnemies.Clear();

            TakeDamageAllEnemies(ref ctx, ctx.attack.settings[ctx.attack.hitIndex]);

        }





        void TakeDamageAllEnemies(ref CharacterContext ctx, AttackSettingSO setting)
        {
            int i = 0;
            float maxPhysicallDamage = 0; // 今回の判定で最も重い実ダメージを記録
            int maxHitStop = 0; // 今回の判定で最も重いヒットストップを記録（ジャスガを喰らったら固定値が入る）
            bool whoGotJustGuard = false; // ターゲットの誰かからジャストガードを喰らったら true にする
            bool whoGotParry = false; // ターゲットの誰かからパリィを喰らったら true にする

            if (setting.hitboxList == null)
            {
                Debug.LogError($"⚠️{ctx.MyCollider.name}:HitboxList が null です。");
                return;
            }
            Vector2[] checkPosses = new Vector2[setting.hitboxList.Count];

            Debug.Log($"{ctx.MyCollider.name} : 攻撃判定ロジックスタート。");


            int totalHitEnemiesCount = 0;

            foreach (var hitbox in setting.hitboxList)
            {
                if (hitbox.hitboxType != HitboxType.None)
                {
                    // オフセットを向きに合わせて計算（x軸だけ反転）
                    Vector2 finalOffset = new Vector2
                        (hitbox.offset.x * ctx.charaCtx.characterDirection, hitbox.offset.y);
                    checkPosses[i] = (Vector2)ctx.MyAttackPoint.position + finalOffset;
                }
                else
                {
                    i++;
                    continue;
                }


                int hitCount = 0;

                if (hitbox.hitboxType == HitboxType.Circle)
                {
                    hitCount = Physics2D.OverlapCircle
                   (
                       checkPosses[i],
                       hitbox.hitboxSize.x,
                       attackFilter,
                       hitResults
                   );
                }
                else if (hitbox.hitboxType == HitboxType.Box)
                {
                    int direction = ctx.charaCtx.characterDirection;

                    hitCount = Physics2D.OverlapBox
                    (
                        checkPosses[i],
                        hitbox.hitboxSize,
                        hitbox.angle * direction,
                        attackFilter,
                        hitResults
                    );
                }

                if (hitCount > 0)
                {
                    for (int k = 0; k < hitCount; k++)
                    {
                        Collider2D enemyCollider = hitResults[k];
                        if (!alreadyHitEnemies.Contains(enemyCollider))
                        {
                            var enemyBeer = GameDirector.Instance.GetActiveCharacter(enemyCollider);

                            // 相手のお茶をいただきます  ( ^^) _旦~~  (^^*)
                            ref CharacterContext enemyCtx = ref enemyBeer.GetContext;

                            if (enemyCtx.battleCtx.isInvincible) break; // 無敵中ならスカ

                            if (totalHitEnemiesCount < hitResults.Length)
                            {
                                // ボコられたエネミーをマーク（一撃で多段HITにならないように＆下記ループで利用）
                                alreadyHitEnemies.Add(enemyCollider);
                                totalHitEnemiesCount++;
                            }

                            // 被害者リストに追加
                            alreadyHitEnemies.Add(enemyCollider);

                            // ダメージ情報を生成
                            DamagedNotification notify =
                               ctx.Systems.Damage.CreateDamageNotification(ref ctx, ref enemyCtx);

                            // 相手にダメージ情報をもたせる
                            enemyCtx.battleCtx.damagedNotification = notify;

                            // ジャストガードされた場合、ヒットストップ時間を相手のジャスガストップフレーム数に固定する
                            if (enemyCtx.battleCtx.isSuccessJustGuard)
                            {
                                if (!whoGotJustGuard)
                                {
                                    whoGotJustGuard = true;
                                    maxHitStop = enemyCtx.MyStats.guardData.justGuardSuccesStopFrames;
                                }
                                else
                                {
                                    // 複数の相手から同時にジャスガを喰らっていた場合、最大のジャスガストップを記録
                                    var justGStop = enemyCtx.MyStats.guardData.justGuardSuccesStopFrames;
                                    if (maxHitStop < justGStop) maxHitStop = justGStop;
                                }
                            }

                            // パリィされた場合、ヒットストップ時間を相手のパリィストップフレーム数に肯定する
                            if (enemyCtx.battleCtx.isSuccessParry)
                            {
                                if (!whoGotParry)
                                {
                                    whoGotParry = true;
                                    maxHitStop = enemyCtx.currentAttackData.parryData.parrySuccesStopFrames;
                                }
                                else
                                {
                                    // 複数の相手から同時にパリィを喰らっていた場合、最大のパリィストップを記録
                                    var parryStop = enemyCtx.currentAttackData.parryData.parrySuccesStopFrames;
                                    if (maxHitStop < parryStop) maxHitStop = parryStop;
                                }
                            }

                            // 最も重い実ダメージを記録
                            if (notify.damage > maxPhysicallDamage)
                            {
                                maxPhysicallDamage = notify.damage;
                            }
                        }
                    }
                }

                i++;
            }


            if (totalHitEnemiesCount > 0)
            {
                float damageMultiplier = Mathf.Max(0.5f, maxPhysicallDamage / 10f); // ダメージ量により各値をバイアス
                
                if (!whoGotJustGuard) // ジャストガードされていなければ
                {
                    // みんなで共有♡するヒットストップ時間
                    maxHitStop = Mathf.Clamp(Mathf.RoundToInt(GameDirector.Instance.baseHitStop * damageMultiplier), 0, 32);
                }

                // hirResults でループを回してコンテキストのダメージリアクション情報を更新し、各自実行！
                for (int e = 0; e < totalHitEnemiesCount; e++)
                {
                    Collider2D enemyCollider = hitResults[e];
                    ICharacterMonoBeer enemyBeer = GameDirector.Instance.GetActiveCharacter(enemyCollider);
                    ref CharacterContext enemyCtx = ref enemyBeer.GetContext;

                    // ヒットリアクション情報を生成
                    HitReactionRequest notify = 
                        ctx.Systems.Damage.CreateHitReaction(ref ctx, ref enemyCtx, maxHitStop);

                    // ヒットリアクションにダメージ倍率ボーナスを追加
                    notify.shakeIntensity *= damageMultiplier;
                    notify.shakeFrames = Mathf.RoundToInt(notify.shakeFrames * damageMultiplier);
                    notify.flashFrames = Mathf.RoundToInt(notify.flashFrames * (damageMultiplier * 0.5f + 0.2f));

                    enemyCtx.battleCtx.damagedNotification.HitReaction = notify; // 被害対象者に持たせる
                    var notification = enemyCtx.battleCtx.damagedNotification;
                    float damage = notification.damage;

                    // 攻撃ヒット通知を発信します　📢<DamageIventsComeHere!!!
                    // 受信者：CharacterHealth, HandleHitReaction, 
                    Debug.Log($"{enemyCollider.name}に攻撃[Damage:{damage}]が命中！Broadcastします。📢");
                    enemyCtx.Systems.Broadcaster.BroadcastDamageNotification(ref enemyCtx, ref notification);

                    // 攻撃したキャラがプレイヤーなら必殺ゲージを増やす。
                    // そして　Logical & Physical DPS計測⏲️
                    if (ctx.LayerSetting.myLayer == GameDirector.PlayerLayer)
                        GameDirector.Instance.BattleUI.OnHitEnemy
                            (ctx.attack.settings[ctx.attack.hitIndex].specialGaugeGain, totalHitEnemiesCount, notification.damage);

                }


                // 攻擊したプレイヤー自身にも、同じ最大値のヒットストップを与える
                if (maxHitStop > 0)
                {
                    ctx.battleCtx.isAttackerHitStop = true;
                    ctx.battleCtx.attackerHitStopCounter = maxHitStop;
                    //ctx.battleCtx.damagedNotification.HitReaction.hitStopFrames = maxHitStop;
                    Debug.Log($"{ctx.myName} : ヒットストップフレーム数＝{maxHitStop}");
                    //ctx.Systems.Controller.BroadcastStation(ref ctx, ref ctx.battleCtx.damagedNotification);
                }

            }

            return;
        }




        /// <summary>
        /// リピート攻撃を実行。リピート終了の場合、次のステップがあれば移行。
        /// </summary>
        /// <returns>(return Nullable float) 次のステップがあれば踏込移動Y、無ければnullを返す。</returns>
        public float? ToNextStepIfExist(ref CharacterContext ctx)
        {
            var data = ctx.currentAttackData;

            // 同じ攻撃の次のステップがあれば次のステップへ
            if (ctx.attack.hitIndex < ctx.attack.settings.Length)
            {
                alreadyHitEnemies.Clear(); // 敵の被弾記憶を消さないと攻撃があたらんですばい＼(^o^)／

                var setting = ctx.attack.settings[ctx.attack.hitIndex];

                float vY = setting.moveForce_Y;

                // 全リピートで一度の踏込移動の場合
                if (setting.isLinearContinuousMove)
                    ctx.attack.totalStepFrames = setting.StepFrames * setting.repeatCount;
                // リピート１回ごとの踏込移動の場合
                else ctx.attack.totalStepFrames = setting.StepFrames;

                //isEndOfAttackMoving = false;
                ctx.attack.currentFrame = 0;
                ctx.attack.currentStepFrame = 0;

                // 速度にバイアス
                ctx.actionCtx.verticalMovePercentage = ctx.attack.settings[ctx.attack.hitIndex].verticalMovePercentage / 100.0f;
                ctx.actionCtx.horizontalMovePercentage = ctx.attack.settings[ctx.attack.hitIndex].horizontalMovePercentage / 100.0f;

                return vY;
            }

            // 攻撃の終了に伴い Wazamae 状態を解除する
            ctx.battleCtx.Wazamae = false;

            return null;
        }




        //**** あとでつくりまーすたぶん
        private void MakeShadingPrefabList()
        {


            //int length = setting.prefabShadeSettings.Length;

            //if (length == 0) return;

            //foreach (var _setting in setting.prefabShadeSettings)
            //{
            //    if (_setting.shadingFrame == currentStepFrame)
            //    {
            //        isShadingPrefab = true;

            //        for (int i = 0; i < _setting.setSum; i++)
            //        {
            //            Vector2 finalPos = _setting.point;

            //            if (_setting.shadePointType == ShadePoint.Random)
            //            {
            //                float radius = _setting.randomPointSize;
            //                finalPos = _setting.point + (Random.insideUnitCircle * radius);
            //            }

            //            prefabDataList.Add(new ShadingPrefabData
            //            {
            //                prefab = _setting.shadePrefab,
            //                position = finalPos
            //            });
            //        }
            //    }
            //}
        }



        private CharacterContext ShadingPrefab(CharacterContext ctx)
        {
            foreach (var data in prefabDataList)
            {
                //HandleShadinPrefab(data.prefab, data.position, ctx.state.characterDirection);



                //***************** うっすいMonobeerを作ってから看板を持たせ、上記プレハブ生成を実行させるべし！！！！！！！


            }

            //ClearShadingPrefabDatas();  // ほりゅう。
            return ctx;
        }



        void StopAttackSequence(ref CharacterContext ctx)
        {
            ctx.currentAttackData = null;
            ctx.attack.settings = null;
            ctx.state.isAttacking = false;
            ctx.battleCtx.isDuringHitActive = false;
            ctx.state.isAttackStartup = false;
            ctx.state.isAttackMoving = false;
            ctx.state.isAttackFollowThrough = false;

            //// ダイソン終了
            //ctx.battleCtx.isEndOfDyson = true;

            ctx.attack.totalStepFrames = 0;
            ctx.battleCtx.canPassThroughEnemies = false;
            ctx.battleCtx.isInvincible = false;

            ctx.Systems.Damage.ContinuousDysonVaccum();
        }


        void ResetCombatPosture(ref CharacterContext ctx)
        {
            ctx.actionCtx.verticalMovePercentage = 1f;
            ctx.physics.mass = ctx.MyStats.battlePref.normalMass;

        }

        // End Of Class
    }

    // End Of Name Space
}
