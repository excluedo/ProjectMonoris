#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Timeline;
using UnityEditor.Timeline.Actions;
using UnityEngine;
using UnityEngine.Timeline;
using MonorisEngine.TimelineExtensions;
using MonorisEngine.Defines;

namespace MonorisEngine.EditorTools
{
    // 🌟 【大勝利の右クリックメニュー接着アトリビュート！】
    // Timeline上のトラックを右クリックした際、自動的にメニュー項目に追加されます。
    [MenuEntry("⚔️ アタックセット（3連クリップ）を全自動ビルド", 100)]
    public class AddAttackSetTrackAction : TrackAction
    {
        public override ActionValidity Validate(IEnumerable<TrackAsset> tracks)
        {
            foreach (var track in tracks)
            {
                // 🛡️ 接着バリア：対象が「AttackTrack」かつ、技データ「AttackData SO」がアタッチされている時のみ右クリックを有効化！
                if (track is AttackTrack attackTrack && attackTrack.targetAttackData != null)
                {
                    return ActionValidity.Valid;
                }
            }
            return ActionValidity.Invalid;
        }

        public override bool Execute(IEnumerable<TrackAsset> tracks)
        {
            double fps = 60.0; // 基準FPS

            foreach (var track in tracks)
            {
                if (track is AttackTrack attackTrack)
                {
                    TimelineAsset timelineAsset = attackTrack.timelineAsset;
                    if (timelineAsset != null)
                    {
                        fps = timelineAsset.editorSettings.frameRate; // タイムラインのFPSを取得
                    }

                    string attackName = string.IsNullOrEmpty(attackTrack.targetAttackData.attackName) ?
                        attackTrack.targetAttackData.name : attackTrack.targetAttackData.attackName;

                    // --------------------------------------------------------------
                    // 🚀 【3連クリップ・全自動ビルドシーケンス！】
                    // --------------------------------------------------------------
                    double trackEnd = attackTrack.end; // トラックの末尾に追加する

                    // 1. 「AttackStart」 クリップ (0F 〜 5F)
                    TimelineClip startClip = attackTrack.CreateClip<AttackPlayableAsset>(); // OnCreateClipが走り、SOも自動生成！
                    startClip.start = 0.0 + trackEnd;
                    startClip.duration = 5.0 / fps; // 10フレーム分の長さ
                    startClip.displayName = "⚔️ AttackStart";

                    var startAsset = startClip.asset as AttackPlayableAsset;
                    if (startAsset != null && startAsset.targetAttackSetting != null)
                    {
                        startAsset.targetAttackSetting.attribute = ThisClipAttribute.AttackStart; // 属性自動接着
                        startAsset.stepName = $"{attackName}_Start_Step";
                        EditorUtility.SetDirty(startAsset.targetAttackSetting);
                    }

                    // 2. 「HitDuration」 クリップ (5F 〜 10F)
                    TimelineClip hitClip = attackTrack.CreateClip<AttackPlayableAsset>();
                    hitClip.start = 5.0 / fps + trackEnd; // Startの直後に隙間なく接着
                    hitClip.duration = 5.0 / fps;
                    hitClip.displayName = "⚡ HitDuration";

                    var hitAsset = hitClip.asset as AttackPlayableAsset;
                    if (hitAsset != null && hitAsset.targetAttackSetting != null)
                    {
                        hitAsset.targetAttackSetting.attribute = ThisClipAttribute.HitDuration; // 属性自動接着
                        hitAsset.stepName = $"{attackName}_Hit_Step";
                        EditorUtility.SetDirty(hitAsset.targetAttackSetting);
                    }

                    // 3. 「AttackEnd」 クリップ (10F 〜 15F)
                    TimelineClip endClip = attackTrack.CreateClip<AttackPlayableAsset>();
                    endClip.start = 10.0 / fps + trackEnd; // Hitの直後に隙間なく接着
                    endClip.duration = 5.0 / fps;
                    endClip.displayName = "🛡️ AttackEnd";

                    var endAsset = endClip.asset as AttackPlayableAsset;
                    if (endAsset != null && endAsset.targetAttackSetting != null)
                    {
                        endAsset.targetAttackSetting.attribute = ThisClipAttribute.AttackEnd; // 属性自動接着 [1, Passage 206]
                        endAsset.stepName = $"{attackName}_End_Step";
                        EditorUtility.SetDirty(endAsset.targetAttackSetting);
                    }
                }
            }

            // 💾 変更内容をハードディスクに完全同期してセーブ！ [1, Passage 538]
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            TimelineEditor.Refresh(RefreshReason.ContentsModified); // 表示を即時更新 [1, Passage 538]

            Debug.Log($"✨ [アタックセット接着大勝利] 3つのクリップと、それぞれの個別AttackSetting(SO)の自動バインドに完全成功しました！");
            return true;
        }
    }
}
#endif