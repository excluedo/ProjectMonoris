#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace MonorisEngine.Editor
{
    /// <summary>
    /// 🌸 アッサムティ・フォルダショートカット Window ☕
    /// </summary>
    public class AssamFolderJumperWindow : EditorWindow
    {
        [MenuItem("MonorisTools/🌸 フォルダジャンプツール ☕")]
        public static void ShowWindow()
        {
            var window = GetWindow<AssamFolderJumperWindow>("フォルダジャンプ");
            window.minSize = new Vector2(320, 420);
        }

        private void OnGUI()
        {
            EditorGUILayout.Space(12);

            // ヘッダーデザイン（パステルピンクの可愛いタイトル）
            GUIStyle headerStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 16,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(0.95f, 0.45f, 0.65f) }
            };
            EditorGUILayout.LabelField("🌸 Assam Jump Station ☕", headerStyle);
            EditorGUILayout.Space(4);

            EditorGUILayout.HelpBox("ワンクリックでお目当てのフォルダへバチコン移動しますのぜ！✨", MessageType.Info);
            EditorGUILayout.Space(10);

            // カラフルでキュートなボタン群
            DrawFolderButton("📦 Prefabs フォルダ", "Assets/ProjectMonoris/Prefabs", new Color(1.0f, 0.82f, 0.88f));
            DrawFolderButton("⚔️ SO : Battle フォルダ", "Assets/ProjectMonoris/ScriptableObjects/Battle", new Color(0.8f, 0.9f, 1.0f));
            DrawFolderButton("📊 SO : Stats フォルダ", "Assets/ProjectMonoris/ScriptableObjects/Stats", new Color(0.85f, 0.98f, 0.85f));
            DrawFolderButton("⚙️ SO : Preferences フォルダ", "Assets/ProjectMonoris/ScriptableObjects/Preferences", new Color(1.0f, 0.95f, 0.8f));
            DrawFolderButton("🎬 Timelines フォルダ", "Assets/ProjectMonoris/Timelines", new Color(0.95f, 0.85f, 1.0f));

            EditorGUILayout.Space(15);

            // フッターメッセージ
            GUIStyle footerStyle = new GUIStyle(EditorStyles.centeredGreyMiniLabel)
            {
                fontSize = 10
            };
            EditorGUILayout.LabelField("※フォルダパスが合わない場合はスクリプト内のパスを書き換えてね♡", footerStyle);
        }

        private void DrawFolderButton(string label, string path, Color btnColor)
        {
            GUI.backgroundColor = btnColor;
            if (GUILayout.Button(label, GUILayout.Height(45)))
            {
                JumpToFolder(path);
            }
            GUI.backgroundColor = Color.white;
            EditorGUILayout.Space(4);
        }

        private void JumpToFolder(string folderPath)
        {
            Object folder = AssetDatabase.LoadAssetAtPath<Object>(folderPath);
            if (folder != null)
            {
                Selection.activeObject = folder;
                EditorGUIUtility.PingObject(folder);
                Debug.Log($"🌸 フォルダへジャンプしました: {folderPath}");
            }
            else
            {
                Debug.LogWarning($"⚠️ フォルダが見つかりませんでした: {folderPath}\nプロジェクトのフォルダ構造に合わせてパスを微調整してくださいのぜ！");
            }
        }
    }
}
#endif
