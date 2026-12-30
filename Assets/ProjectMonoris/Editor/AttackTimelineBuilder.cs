#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.Timeline;
using UnityEngine.Playables;
using MonorisEngine.TimelineExtensions;
using MonorisEngine.MonoBeer;
using MonorisEngine.Defines;
using System.IO; // 👈 名前空間バリア！

namespace MonorisEngine.EditorTools
{
    public class AttackTimelineBuilder : EditorWindow
    {
        private CharacterMonoBeer characterTarget;
        private AttackDataSO targetAttackData;
        private string timelineName = "T_NewAttackCombo";

        [MenuItem("MonorisEngine/🛠️ アタックタイムラインお仕立て屋さん")]
        public static void ShowWindow()
        {
            GetWindow<AttackTimelineBuilder>("お仕立て屋さん");
        }

        private void OnGUI()
        {
            GUILayout.Label("🌟 アタックタイムライン全自動お仕立てシステム", EditorStyles.boldLabel);
            EditorGUILayout.Space(10);

            characterTarget = (CharacterMonoBeer)EditorGUILayout.ObjectField("👶 とうふ君 (CharacterMonoBeer)", characterTarget, typeof(CharacterMonoBeer), true);
            targetAttackData = (AttackDataSO)EditorGUILayout.ObjectField("⚔️ 技データ (AttackData SO)", targetAttackData, typeof(AttackDataSO), false);
            timelineName = EditorGUILayout.TextField("📝 タイムラインファイル名", timelineName);

            EditorGUILayout.Space(20);

            // 🛡️ 【アタッチ忘れを100%パージする、大勝利のボタンガード！】
            EditorGUI.BeginDisabledGroup(characterTarget == null || targetAttackData == null);

            if (GUILayout.Button("⚔️ タイムライン＆全アセットを全自動接着爆誕！！", GUILayout.Height(40)))
            {
                BuildAttackTimeline();
            }

            EditorGUI.EndDisabledGroup();

            if (characterTarget == null || targetAttackData == null)
            {
                EditorGUILayout.HelpBox("⚠️ とうふ君(ヒエラルキー)と、あらかじめ作成したAttackDataのSOアセットを両方アタッチしてください。", MessageType.Warning);
            }
        }

        private void BuildAttackTimeline()
        {
            // 1. タイムラインファイルを保存するフォルダパスをビルド [User Query, 5, Passage 905]
            string folderPath = "Assets/ProjectMonoris/Timelines";
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string fullPath = $"{folderPath}/{timelineName}.playable";

            // 既に存在する場合は上書き警告を出すお行儀の良さ
            if (File.Exists(fullPath))
            {
                if (!EditorUtility.DisplayDialog("⚠️ 上書き確認", $"既に {timelineName} が存在します。上書きしてよろしいですか？", "OK！", "Cancel"))
                {
                    return;
                }
            }

            // 2. タイムラインアセットを CreateInstance してデータベースに保存！
            TimelineAsset timeline = ScriptableObject.CreateInstance<TimelineAsset>();
            AssetDatabase.CreateAsset(timeline, fullPath);

            // 3. とうふ君が持っている PlayableDirector に、出来立ての脚本（Timeline）をバインド！
            var director = characterTarget.GetComponent<PlayableDirector>();
            if (director == null)
            {
                director = characterTarget.gameObject.AddComponent<PlayableDirector>();
            }
            director.playableAsset = timeline;

            // 4. タイムラインの中に「AttackTrack（線路）」を全自動ビルド！
            AttackTrack track = timeline.CreateTrack<AttackTrack>(null, "⚔️ AttackTrack");
            track.targetAttackData = targetAttackData; // 👈 あらかじめ作成した本物の技データ(SO)をここでガッチャンコ！

            // アタックデータ内にタイムラインもアタッチ
            track.targetAttackData.timeline演出 = timeline;

            // 5. 線路と、シーン内のとうふ君を全自動でバインド！
            director.SetGenericBinding(track, characterTarget);

            // 6. 最初のステップ用の「クリップ（バー）」をタイムラインに1つ自動配置！
            TimelineClip clip = track.CreateClip<AttackPlayableAsset>();
            clip.start = 0;
            clip.duration = 10.0 / 60.0;

            // ※ クリップの生成と同時に、トラック側の OnCreateClip(clip) が自動で走り、
            // 内部で新しく切り離された「AttackSetting (SO)」が指定の技名フォルダに
            // 絶対に重複しないGUIDファイル名で自動生成されて、クリップにペタッとバインド（接着）されます！ 

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            // タイムラインエディタウィンドウを自動的に開いて、今作ったものを選択状態にする親切設計！
            Selection.activeObject = timeline;
            Debug.Log($"✨ タイムライン『{timelineName}』が、とうふ君と『{targetAttackData.attackName}』を抱きしめた状態で爆誕しました！！");


        }
    }
}
#endif