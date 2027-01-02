using System.Collections.Generic;using UnityEngine;using UnityEngine.Playables;
using UnityEngine.Timeline;
using MonorisEngine.Core;
using MonorisEngine.Defines;
using MonorisEngine.TimelineExtensions;

namespace MonorisEngine.UI
{

    public class TimelineGhostActionSimulator : ITimelineGhost
    {

        // コンストラクタ
        public TimelineGhostActionSimulator()
        {

        }


#if UNITY_EDITOR

        // ====================================================================
        // 🔮 タイムライン・ゴーストアクションシミュレーター（EditMode完全同期）
        // ====================================================================
        public void DrawTimelineEditModeGizmos(
            MonoBeer.CharacterMonoBeer character, PlayableDirector playableDirector)
        {
            if (playableDirector == null || playableDirector.playableAsset == null) return;

            // コライダーおよび Stats の Nullガード!!
            var myCollider = character.GetMyCollider;
            var stats = character.GetMyStats;
            if (myCollider == null || stats == null) return;

            TimelineAsset timelineAsset = playableDirector.playableAsset as TimelineAsset;
            if (timelineAsset == null) return;

            double fps = timelineAsset.editorSettings.frameRate; // 基準FPS（通常60）
            double currentTime = playableDirector.time; //現在のシークバーの時間（秒）
            int currentTargetFrame = Mathf.RoundToInt((float)(currentTime * fps)); // 現在のシークフレーム数

            // 非再生Sceneビューで舞うための、ただ１つのGround（床）の定義
            Vector2 colSize = Vector2.zero;
            Vector2 colOffset = Vector2.zero;

            var transform = myCollider.transform;

            if (myCollider is BoxCollider2D boxCol)
            {
                colSize = boxCol.size;
                colOffset = boxCol.offset;
            }

            Vector3 position = transform.position;
            Vector3 startPos = new Vector3(position.x, position.y - (colSize.y * 0.5f) + colOffset.y);
            float groundY = startPos.y; // 永遠に続く床！！！

            // 疑似シミュレーション用の物理ステート
            Vector3 simulatedPos = startPos;
            Vector2 simulatedVelocity = Vector2.zero;

            // 向きの設定
            int direction = (character.facingDir == -1) ? -1 : 1;

            // 1フレーム（1/60秒）ごとのデルタタイム
            float dt = 1.0f / (float)fps;

            // タイムライン上のすべてのクリップ（バー）をキャッシュから安全に抽出
            var tracks = timelineAsset.GetOutputTracks();
            List<TimelineClip> attackClips = new List<TimelineClip>();
            foreach (TrackAsset track in tracks)
            {
                if (track is AttackTrack)
                {
                    foreach (TimelineClip clip in track.GetClips())
                    {
                        if (clip.asset is AttackPlayableAsset)
                        {
                            attackClips.Add(clip);
                        }
                    }
                }
            }



            // ----------------------------------------------------------------
            // 🎬 【再生クリップの特定！】
            //      現在のシークバーが指す 「currentTime」 に重なるクリップをサーチ
            // ----------------------------------------------------------------

            TimelineClip activeClipAtCurrentFrame = null;

            activeClipAtCurrentFrame = null;
            foreach (var clip in attackClips)
            {
                if (currentTime >= clip.start && currentTime <= clip.end)
                {
                    activeClipAtCurrentFrame = clip;
                    break;
                }
            }

            // もし今再生中のクリップが「空中攻撃（isAerialAttack）」なら、初期位置をよいしょっと2.0fだけ持ち上げる！
            if (activeClipAtCurrentFrame != null && activeClipAtCurrentFrame.asset is AttackPlayableAsset targetAsset)
            {
                if (targetAsset.targetAttackData != null && targetAsset.targetAttackData.isAerialAttack)
                {
                    simulatedPos.y += 2.0f; // 🌟 2メートル（身長より高い空中）からシミュレーションスタート！
                                            // ※ 足元の groundY は startPos.y のままにしておくことで、
                                            // 攻撃（空中クリップ）が終わった後、通常重力で滑らかに落下して元の地面にピタッと着地します！
                }
            }

            // ----------------------------------------------------------------
            // 🎬 【0フレーム目から現在のシークフレームまで、一瞬で時間を駆け抜ける疑似ループ！】
            // ----------------------------------------------------------------

            for (int f = 0; f < currentTargetFrame; f++)
            {
                double simTime = f * dt;

                // ※ このループの中では、純粋に「 simulatedPos 」の物理シミュレーション移動に専念させます
                TimelineClip loopActiveClip = null;

                // 現在のフレームに重なっているクリップを特定
                foreach (var clip in attackClips)
                {
                    if (simTime >= clip.start && simTime <= clip.end)
                    {
                        loopActiveClip = clip;
                        break;
                    }
                }

                if (loopActiveClip != null)
                {
                    var asset = loopActiveClip.asset as AttackPlayableAsset;
                    if (asset != null && asset.targetAttackSetting != null)
                    {
                        double stepStartTime = double.MaxValue;
                        double stepTotalDuration = 0;
                        AttackPlayableAsset startClipAsset = asset; // 初期値

                        // settingIndex が同じクリップがあれば時間を合算（Index全体で一度の踏み込み移動になる）
                        foreach (var clip in attackClips)
                        {
                            var a = clip.asset as AttackPlayableAsset;
                            if (a != null && a.settingIndex == asset.settingIndex)
                            {
                                if (clip.start < stepStartTime)
                                {
                                    stepStartTime = clip.start;
                                    startClipAsset = a;
                                }
                                stepTotalDuration += clip.duration;
                            }
                        }

                        // ⏱️ アクション中の「踏み込み速度（X）」と「重力・初速（Y）」の疑似演算
                        int stepFrame = Mathf.RoundToInt((float)((simTime - stepStartTime) * fps));
                        int totalStepFrames = Mathf.RoundToInt((float)(stepTotalDuration * fps));

                        // 移動停止フラグを加味
                        var startSetting = startClipAsset.targetAttackSetting;
                        float multiH = startSetting.horizontalMovePercentage / 100f;
                        float multiV = startSetting.verticalMovePercentage / 100f;


                        // X軸移動 : CalculateAttackMovingX　を1コマずつエミュレート
                        float D = startSetting.moveDistance;
                        float F = Mathf.Max(1, totalStepFrames);
                        float t = (float)stepFrame;
                        float R = Mathf.Clamp(startSetting.moveR, -1.0f, 1.0f);
                        float velX = (D / F) * (1.0f + R - (2.0f * R * t / F)) * direction;


                        // Y軸移動：初速（moveForce_Y）が設定されていれば、その瞬間に爆発的初速を与える
                        if (stepFrame == 0 && asset.targetAttackSetting.moveForce_Y != 0) // ヴァーティカルフリーズでなければ
                        {
                            simulatedVelocity.y = asset.targetAttackSetting.moveForce_Y;
                        }

                        if (simulatedPos.y > groundY) // 空中なら重力加算、着地中は重力リセット
                        {
                            if (multiV <= 0f)
                            {
                                // 0%（完全フリーズ）なら　Y軸速度を即座に０固定
                                simulatedVelocity.y = 0f;
                            }
                            else
                            {
                                // 重力計算
                                float g = simulatedVelocity.y >= 0 ? stats.gravityPref.risingGravity : stats.gravityPref.fallingGravity;
                                simulatedVelocity.y -= g * multiV * (float)dt;
                            }
                        }

                        // 実機同様、秒速へ変換
                        simulatedVelocity.x = velX * multiH * (float)fps;

                    }
                }
                else
                {
                    // クリップが無い時間帯は、速度を滑らかに減衰（Friction）させて静止させる
                    float fliction = simulatedPos.y > groundY ? stats.movingPref.jumpingFliction : stats.movingPref.fliction;
                    simulatedVelocity.x = Mathf.MoveTowards(simulatedVelocity.x, 0, fliction);

                    if (simulatedPos.y > groundY)
                    {
                        float g = simulatedVelocity.y >= 0 ? stats.gravityPref.risingGravity : stats.gravityPref.fallingGravity;
                        simulatedVelocity.y -= g * (float)dt;
                    }
                }

                // 物理座標の更新　（Velocity * dt）
                simulatedPos += (Vector3)simulatedVelocity * dt;

                // 🌟 【絶対の床（Ground）判定】足元が初期位置の床にめり込みそうなら、ぴたっと接地（着地）させる
                if (simulatedPos.y <= groundY)
                {
                    simulatedPos.y = groundY;
                    simulatedVelocity.y = 0; // 着地したらY速度は０へ
                }
            }




            // ----------------------------------------------------------------
            // 🎨 【描画フェーズ】確定した「未来予知座標」にゴーストとお絵描きを描く！
            // ----------------------------------------------------------------
            // 半透明とうふ君ゴーストの描画
            Color ghostColor = Color.cyan;
            ghostColor.a = 0.35f;
            Gizmos.color = ghostColor;

            // とうふ君の当たり判定サイズ（コライダー）に合わせてSceneビューにゴーストをドロー
            //Vector3 centerOffset = Vector3.up * (bounds.y / 2.0f); // ピポット調整
            Vector3 centerOffset = new Vector3(colOffset.x * direction, colOffset.y + (colSize.y * 0.5f), 0f);
            Gizmos.DrawWireCube(
                simulatedPos + centerOffset, new Vector3(colSize.x, colSize.y, 0f));
            ghostColor.a = 0.15f;
            Gizmos.color = ghostColor;
            Gizmos.DrawCube(
                simulatedPos + centerOffset, new Vector3(colSize.x, colSize.y, 0f)); // 中を塗りつぶす

            // キャラクターの進行方向を示す「未来予知ベクトル」も可視化
            Gizmos.color = Color.green;
            Gizmos.DrawRay(simulatedPos + centerOffset, Vector3.right * direction * 0.5f);

            // ゴーストの座標を原点とした、攻撃判定（hitboxList）のドロー
            if (activeClipAtCurrentFrame != null)
            {
                var activeAsset = activeClipAtCurrentFrame.asset as AttackPlayableAsset;

                if (activeAsset != null && activeAsset.targetAttackSetting != null)
                {
                    Color hitboxColor = Color.cyan;
                    if (activeAsset.targetAttackSetting.attribute == ThisClipAttribute.HitDuration) hitboxColor = Color.yellow;

                    hitboxColor.a = 0.5f;
                    Gizmos.color = hitboxColor;

                    Vector3 handOffset = centerOffset; // 見つからなかった場合のフォールバック

                    // 子オブジェクトから "hand" または "attackPoint" を検索
                    Transform handTransform = character.transform.Find("hand");
                    if (handTransform == null) handTransform = character.transform.Find("attackPoint");
                    if (handTransform == null)
                    {
                        foreach (var t in character.GetComponentsInChildren<Transform>())
                        {
                            if (t.name.ToLower().Contains("hand") || t.name.ToLower().Contains("attackpoint"))
                            {
                                handTransform = t;
                                break;
                            }
                        }
                    }

                    if (handTransform != null)
                    {
                        // とうふ君の本体（ルート）から見た hand のローカル座標を取得（向きも考慮）
                        Vector3 localPos = character.transform.InverseTransformPoint(handTransform.position);

                        // handに高さが付いている場合はその高さを加算・維持します！
                        float yOffset = localPos.y <= 0.1f ? centerOffset.y : localPos.y;

                        handOffset = new Vector3(localPos.x * direction, yOffset, 0f);
                    }

                    // 確定した hand の位置を、ゴーストのシミュレート位置（simulatedPos）へ足し算！
                    Vector3 simulatedAttackPoint = simulatedPos + handOffset;

                    if (activeAsset.targetAttackSetting.hitboxList != null)
                    {
                        foreach (var box in activeAsset.targetAttackSetting.hitboxList)
                        {
                            Vector3 finalOffset = new Vector3(box.offset.x * direction, box.offset.y, 0);
                            Vector3 checkPos = simulatedAttackPoint + finalOffset;

                            if (box.hitboxType == HitboxType.Circle)
                            {
                                Gizmos.DrawWireSphere(checkPos, box.hitboxSize.x);
                                hitboxColor.a = 0.2f;
                                Gizmos.color = hitboxColor;
                                Gizmos.DrawSphere(checkPos, box.hitboxSize.x); // 中を塗りつぶす
                            }
                            else if (box.hitboxType == HitboxType.Box)
                            {
                                Matrix4x4 defaultMatrix = Gizmos.matrix;
                                Gizmos.matrix = Matrix4x4.TRS(
                                    checkPos, Quaternion.Euler(0, 0, box.angle * direction), Vector3.one);

                                Gizmos.DrawWireCube(Vector3.zero, box.hitboxSize);
                                hitboxColor.a = 0.2f;
                                Gizmos.color = hitboxColor;
                                Gizmos.DrawCube(Vector3.zero, box.hitboxSize);

                                Gizmos.matrix = defaultMatrix; // 行列を戻す
                            }
                        }
                    }


                    var setting = activeAsset.targetAttackSetting;

                    // DysonPointの表示
                    if (setting.enableDyson)
                    {
                        Vector3 baseAttackPoint = simulatedAttackPoint != null ? simulatedAttackPoint : character.transform.position;

                        // 方向が 0 のときは右向きとして処理
                        int dir = direction == 0 ? 1 : direction;


                        // AttackPoint / キャラ位置と最終 Pivot の算出
                        Vector3 finalPivot = baseAttackPoint + new Vector3(
                            setting.dysonPivotOffset.x * dir, setting.dysonPivotOffset.y, 0
                            );


                        // ネオンマゼンタ（視認性の高い紫ピンク）
                        Color dysonColor = Color.magenta;
                        Gizmos.color = dysonColor;

                        // 1. AttackPoint から Pivot への接続線
                        Gizmos.DrawLine(baseAttackPoint, finalPivot);

                        // 2. 中心点マーカー
                        Gizmos.DrawSphere(finalPivot, 0.08f);       // 核心コア
                        Gizmos.DrawWireSphere(finalPivot, 0.25f);   // ターゲットフレーム

                        // 3. ターゲットサイト（十字マーカー）
                        float crossSize = 0.35f;
                        Gizmos.DrawLine(finalPivot + Vector3.left * crossSize, finalPivot + Vector3.right * crossSize);
                        Gizmos.DrawLine(finalPivot + Vector3.down * crossSize, finalPivot + Vector3.up * crossSize);

                        // 4. 減速アプローチ領域（2.0mのブレーキ判定円）
                        dysonColor.a = 0.2f;
                        Gizmos.color = dysonColor;
                        Gizmos.DrawWireSphere(finalPivot, 2.0f);

                    }


                    // 🎯 スナップ＆引き寄せターゲット（aerialSnapPivotOffset）のゴーストギズモ表示
                    if (setting.inwardPullForce > 0 || setting.aerialYSnapAmount > 0)
                    {
                        Vector3 baseAttackPoint = simulatedAttackPoint != null ? simulatedAttackPoint : character.transform.position;
                        int dir = direction == 0 ? 1 : direction;

                        // シミュレートされた AttackPoint からオフセット位置を算出
                        Vector3 finalSnapPivot = baseAttackPoint + new Vector3(
                            setting.aerialSnapPivotOffset.x * dir,
                            setting.aerialSnapPivotOffset.y,
                            0f
                        );

                        // 🌟 1. スナップ目標地点（シアンのターゲットリング＆核心コア）
                        Color snapColor = new Color(0.2f, 0.8f, 1f, 0.9f); // 鮮やかなシアン
                        Gizmos.color = snapColor;
                        Gizmos.DrawWireSphere(finalSnapPivot, 0.15f);   // ターゲットリング
                        Gizmos.DrawSphere(finalSnapPivot, 0.04f);       // 核心コア

                        // 🌟 2. 攻撃原点（AttackPoint）から目標地点への接続ガイドライン
                        snapColor.a = 0.4f;
                        Gizmos.color = snapColor;
                        Gizmos.DrawLine(baseAttackPoint, finalSnapPivot);

                        // 🌟 3. 引き寄せ・高度スナップのクロスヘア（黄色の十字マーカー）
                        Gizmos.color = Color.yellow;
                        float crossSize = 0.2f;
                        Gizmos.DrawLine(finalSnapPivot + Vector3.left * crossSize, finalSnapPivot + Vector3.right * crossSize);
                        Gizmos.DrawLine(finalSnapPivot + Vector3.down * crossSize, finalSnapPivot + Vector3.up * crossSize);
                    }
                }
            }
        }

#endif

        // End Of Class
    }

    // End Of Name Space
}
