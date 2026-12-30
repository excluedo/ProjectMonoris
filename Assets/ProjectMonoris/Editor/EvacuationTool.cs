#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;
using MonorisEngine.TimelineExtensions;
using System.Collections.Generic;
using MonorisEngine.Defines;


namespace MonorisEngine.EditorTools
{
    public class EvacuationTool : EditorWindow
    {
        // 退避されたオブジェクトの「元の姿」を記録する静的キャッシュ辞書でありんす！ [5, Passage 905]
        private static Dictionary<int, EvacuatedInfo> evacRegistry = new Dictionary<int, EvacuatedInfo>();
        private static List<GameObject> evacuatedObjects = new List<GameObject>();

        private struct EvacuatedInfo
        {
            public Vector3 localPosition;
            public Quaternion localRotation;
            public Vector3 localScale;
            public Transform parent;
        }

        [MenuItem("MonorisEngine/🛠️ オブジェクト一時退避ツール")]
        public static void ShowWindow()
        {
            GetWindow<EvacuationTool>("一時退避ツール");
        }

        private void OnGUI()
        {
            GUILayout.Label("🌟 Sceneオブジェクト一時退避・復帰システム", EditorStyles.boldLabel);
            EditorGUILayout.Space(10);

            // 現在退避中のオブジェクト数を安全にカウント [5, Passage 905]
            int evacCount = evacuatedObjects.Count;
            EditorGUILayout.HelpBox($"現在、{evacCount} 個のオブジェクトがシェルターに退避中（実行時も完全沈黙）であります！", MessageType.Info);

            EditorGUILayout.Space(10);

            // 🚀 【退避ボタン】選択したオブジェクトを闇のフォルダへ隠蔽！
            if (GUILayout.Button("🚀 選択オブジェクトを一時退避（完全沈黙）", GUILayout.Height(40)))
            {
                EvacuateSelected();
            }

            EditorGUILayout.Space(5);

            // 🔄 【復帰ボタン】1クリックで元の世界線（座標・親子関係）へ完全引き戻し！
            if (GUILayout.Button("🔄 すべてのオブジェクトを元の場所に復帰", GUILayout.Height(40)))
            {
                ReturnAll();
            }

            EditorGUILayout.Space(20);
            GUILayout.Label("🧹 タイムライン自動生成アセットのクリーンアップ", EditorStyles.boldLabel);
            if (GUILayout.Button("🧹 未使用の自動生成AttackDataを一括HappyDelete！！！", GUILayout.Height(30)))
            {
                CleanupUnusedAttackSettings();
            }
        }

        private static void EvacuateSelected()
        {
            GameObject[] targets = Selection.gameObjects;
            if (targets.Length == 0)
            {
                Debug.LogWarning("⚠️ 退避させたいオブジェクトをSceneまたはヒエラルキーで選択してくださいまし！");
                return;
            }

            // 実行時も絶対にシーンスキャンに検知されない非アクティブなシェルターオブジェクトを動的生成！ [5, Passage 14, 905]
            GameObject shelter = GameObject.Find("=== EVACUATION_SHELTER ===");
            if (shelter == null)
            {
                shelter = new GameObject("=== EVACUATION_SHELTER ===");
                shelter.SetActive(false); // 👈 実行時もSceneビューでも完全沈黙させるための絶対結界！
            }

            Undo.RegisterCreatedObjectUndo(shelter, "Create Evacuation Shelter");

            foreach (var go in targets)
            {
                if (go == shelter || evacRegistry.ContainsKey(go.GetInstanceID())) continue;

                // 元の親子関係、座標、回転、スケールを完璧に記憶（キャッシュ） [5, Passage 905]
                EvacuatedInfo info = new EvacuatedInfo
                {
                    localPosition = go.transform.localPosition,
                    localRotation = go.transform.localRotation,
                    localScale = go.transform.localScale,
                    parent = go.transform.parent
                };

                // Ctrl+Z で元に戻せるようにUndoシステムにバインドするお行儀の良さ！ [5, Passage 905]
                Undo.RegisterFullObjectHierarchyUndo(go, "Evacuate Object");

                evacRegistry[go.GetInstanceID()] = info;
                evacuatedObjects.Add(go);

                // シェルターの親オブジェクトの下に移動させて、自動的に非アクティブ（沈黙）にする！
                go.transform.SetParent(shelter.transform, true);

                Debug.Log($"✨ [退避完了] {go.name} をシェルターへ転送＆完全沈黙させましたぞォォ！！！");
            }
        }

        private static void ReturnAll()
        {
            if (evacuatedObjects.Count == 0)
            {
                Debug.Log("⚠️ シェルターは空っぽ（退避中のオブジェクトなし）でありんす！");
                return;
            }

            foreach (var go in evacuatedObjects)
            {
                if (go == null) continue;

                int id = go.GetInstanceID();
                if (evacRegistry.TryGetValue(id, out var info))
                {
                    Undo.RegisterFullObjectHierarchyUndo(go, "Return Object");

                    // 1bitのズレもなく、元の親オブジェクト、元のローカル座標に完全同期して復元！ [5, Passage 905]
                    go.transform.SetParent(info.parent, true);
                    go.transform.localPosition = info.localPosition;
                    go.transform.localRotation = info.localRotation;
                    go.transform.localScale = info.localScale;

                    Debug.Log($"✨ [復帰完了] {go.name} が元の座標に完全同期して帰還しました！");
                }
            }

            evacRegistry.Clear();
            evacuatedObjects.Clear();

            // 用済みのシェルターオブジェクトを跡形もなくHappyDelete！ [5, Passage 364]
            GameObject shelter = GameObject.Find("=== EVACUATION_SHELTER ===");
            if (shelter != null)
            {
                DestroyImmediate(shelter);
            }
        }


        private static void CleanupUnusedAttackSettings()
        {
            // 1. 自動生成フォルダのパスを定義（System.IOの名前空間もバリア済み！） [User Query]
            string folderPath = "Assets/ProjectMonoris/ScriptableObjects/Battle/AutoGenerated";
            if (!Directory.Exists(folderPath)) return;

            // 2. プロジェクト内にあるすべての「AttackPlayableAsset」から、現在バインドされている「AttackSetting」をスキャン＆キャッシュ！
            HashSet<AttackSettingSO> usedSettings = new HashSet<AttackSettingSO>();
            string[] timelines = AssetDatabase.FindAssets("t:TimelineAsset");

            foreach (var guid in timelines)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var timeline = AssetDatabase.LoadAssetAtPath<UnityEngine.Timeline.TimelineAsset>(path);
                if (timeline == null) continue;

                foreach (var track in timeline.GetOutputTracks())
                {
                    if (track is AttackTrack)
                    {
                        foreach (var clip in track.GetClips())
                        {
                            if (clip.asset is AttackPlayableAsset attackAsset && attackAsset.targetAttackSetting != null)
                            {
                                usedSettings.Add(attackAsset.targetAttackSetting); // 現在使われているアセットを漏らさずマーク！
                            }
                        }
                    }
                }
            }

            // 3. 指定フォルダ以下の「すべてのサブフォルダ（SearchOption.AllDirectories）」内の.assetファイルを全走査！ [User Query]
            string[] files = Directory.GetFiles(folderPath, "*.asset", SearchOption.AllDirectories);
            int deletedCount = 0;

            foreach (var file in files)
            {
                var settingAsset = AssetDatabase.LoadAssetAtPath<AttackSettingSO>(file);
                if (settingAsset != null && !usedSettings.Contains(settingAsset))
                {
                    AssetDatabase.DeleteAsset(file); // お行儀よくゴミ箱へシュゥゥゥーーーッ！！！ [3, Passage 364]
                    deletedCount++;
                }
            }

            // 4. 【お行儀の極み】中身が空っぽになった「不要なサブフォルダ」も自動でお掃除！ [3, Passage 364, 5, Passage 905]
            string[] subDirs = Directory.GetDirectories(folderPath, "*", SearchOption.AllDirectories);
            foreach (var dir in subDirs)
            {
                if (Directory.Exists(dir) && Directory.GetFiles(dir).Length == 0 && Directory.GetDirectories(dir).Length == 0)
                {
                    // ディレクトリを物理削除し、メタファイルも一緒にHappyDelete！ [3, Passage 364]
                    string relativePath = dir.Replace(Application.dataPath, "Assets");
                    AssetDatabase.DeleteAsset(relativePath);
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"✨ [クリーンアップ完了] 未使用の自動生成ステップ設定(AttackSetting)を {deletedCount} 個、跡形もなくHappyDeleteしましたぞォォォ！！！ [3, Passage 364]");
        }


        // End Of Class
    }

    // End Of Name Space
}
#endif