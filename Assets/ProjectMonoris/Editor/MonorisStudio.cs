// ==========================================// FILE: MonorisStudio.cs (v6)// PATH: Assets\ProjectMonoris\Editor\MonorisStudio.cs
// ==========================================

#if UNITY_EDITOR

using UnityEngine;
using UnityEditor;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using UnityEngine.Timeline;
using UnityEngine.Playables;
using System.IO;
using System.Collections.Generic;
using MonorisEngine.Directors;
using MonorisEngine.Defines;
using MonorisEngine.TimelineExtensions;
using MonorisEngine.MonoBeer;
using System.Linq;

namespace MonorisEngine.EditorTools
{
    public class MonorisStudio : OdinMenuEditorWindow
    {
        private CreateNewAttackData createNewData;
        private CharacterSelectionHub characterHub;
        private CleanupToolView cleanupTool;

        private bool isAutoLoopEnabled = true;
        private static double lastEditorTime = 0;

        private static CharacterMonoBeer cachedTargetPlayer;
        private static CharacterMonoBeer cachedTargetScarecrow;
        private AttackDataSO lastBoundAttackData;

        private static GameDirector SafeGameDirector => 
            Object.FindAnyObjectByType<GameDirector>(FindObjectsInactive.Include);

        public CharacterSelectionHub CharacterHub => characterHub;
        public static string GetCharacterIcon(CharacterMonoBeer chara)
        {
            if (chara == null) return "❓";

            string name = chara.name;
            string path = AssetDatabase.GetAssetPath(chara);

            if (name.Contains("Ghost") || path.Contains("Enemy"))
            {
                return "👾";
            }
            if (name.Contains("Player") || path.Contains("Player"))
            {
                return "🏃";
            }

            return "👤";
        }

        public static void SetCachedTargets(CharacterMonoBeer player, CharacterMonoBeer scarecrow)
        {
            cachedTargetPlayer = player;
            cachedTargetScarecrow = scarecrow;
        }

        [MenuItem("MonorisEngine/👑 AttackStudio")]
        private static void OpenWindow()
        {
            var window = GetWindow<MonorisStudio>("AttackStudio");
            Rect mainPos = EditorGUIUtility.GetMainWindowPosition();
            float w = 950;
            float h = 700;
            window.position = new Rect(
                mainPos.x + (mainPos.width - w) * 0.5f,
                mainPos.y + (mainPos.height - h) * 0.5f,
                w,
                h
            );
            window.Show();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            lastEditorTime = EditorApplication.timeSinceStartup;
            EditorApplication.update -= OnEditorUpdate;
            EditorApplication.update += OnEditorUpdate;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            EditorApplication.update -= OnEditorUpdate;
        }

        private void OnEditorUpdate()
        {
            if (!isAutoLoopEnabled) return;
            if (Application.isPlaying) return;

            // 🌟【自己復旧プロトコル】コンパイル等で static キャッシュが切れためシーンから自動再検索！
            if (cachedTargetScarecrow == null)
            {
                var allCharas = Object.FindObjectsByType<CharacterMonoBeer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
                foreach (var c in allCharas)
                {
                    if (c.name.Contains("GhostPreview"))
                    {
                        cachedTargetScarecrow = c;
                        break;
                    }
                }
            }

            if (cachedTargetScarecrow == null) return;

            double currentTime = EditorApplication.timeSinceStartup;
            double deltaTime = currentTime - lastEditorTime;
            lastEditorTime = currentTime;

            if (deltaTime <= 0 || deltaTime > 0.1)
            {
                deltaTime = 1.0 / 60.0;
            }

            var scarecrowDirector = cachedTargetScarecrow.GetComponent<PlayableDirector>();
            if (scarecrowDirector != null && scarecrowDirector.playableAsset != null && scarecrowDirector.duration > 0)
            {
                if (!scarecrowDirector.playableGraph.IsValid())
                {
                    scarecrowDirector.RebuildGraph();
                }

                // AnimatorのCullingModeをAlwaysAnimateに強制（画面外でもアニメーション評価させる)
                var animator = cachedTargetScarecrow.GetComponentInChildren<Animation>();
                if (animator != null && animator.cullingType != AnimationCullingType.AlwaysAnimate)
                {
                    animator.cullingType = (AnimationCullingType)AnimatorCullingMode.AlwaysAnimate;
                }

                scarecrowDirector.time += deltaTime;
                if (scarecrowDirector.time >= scarecrowDirector.duration)
                {
                    scarecrowDirector.time %= scarecrowDirector.duration;
                }

                scarecrowDirector.Evaluate();
                SceneView.RepaintAll();
            }
        }

        protected override OdinMenuTree BuildMenuTree()
        {
            var tree = new OdinMenuTree();
            tree.Config.DrawSearchToolbar = true;

            // 1. ✨ 新規技お仕立て (Top position)
            createNewData = new CreateNewAttackData();
            tree.Add("1. ✨ 新規技お仕立て", createNewData);

            // 2. ⚔️ 技データ一括管理 (Parent Hub)
            if (characterHub == null)
            {
                characterHub = new CharacterSelectionHub(this);
            }
            tree.Add("2. ⚔️ 技データ一括管理", characterHub);

            // Add Category Nodes
            tree.Add("2. ⚔️ 技データ一括管理/01. 🗡️ 地上アタック", new CategoryView("01. 🗡️ 地上アタック", this));
            tree.Add("2. ⚔️ 技データ一括管理/02. 🌪️ 空中アタック", new CategoryView("02. 🌪️ 空中アタック", this));
            tree.Add("2. ⚔️ 技データ一括管理/03. 🔨 地上スマッシュ", new CategoryView("03. 🔨 地上スマッシュ", this));
            tree.Add("2. ⚔️ 技データ一括管理/04. 🌀 空中スマッシュ", new CategoryView("04. 🌀 空中スマッシュ", this));
            tree.Add("2. ⚔️ 技データ一括管理/05. ⚡ 地上溜めスマッシュ(ZZ)", new CategoryView("05. ⚡ 地上溜めスマッシュ(ZZ)", this));
            tree.Add("2. ⚔️ 技データ一括管理/06. ⚡ 空中溜めスマッシュ(ZZ)", new CategoryView("06. ⚡ 空中溜めスマッシュ(ZZ)", this));
            tree.Add("2. ⚔️ 技データ一括管理/07. ✨ 地上必殺技", new CategoryView("07. ✨ 地上必殺技", this));
            tree.Add("2. ⚔️ 技データ一括管理/08. 🌌 空中必殺技", new CategoryView("08. 🌌 空中必殺技", this));
            tree.Add("2. ⚔️ 技データ一括管理/09. 📁 自動生成(AutoGenerated)", new CategoryView("09. 📁 自動生成(AutoGenerated)", this));
            tree.Add("2. ⚔️ 技データ一括管理/10. 📦 その他", new CategoryView("10. 📦 その他", this));

            string path = "Assets/ProjectMonoris/ScriptableObjects/Battle";
            if (Directory.Exists(path))
            {
                string[] guids = AssetDatabase.FindAssets("t:AttackDataSO", new[] { path });
                foreach (var guid in guids)
                {
                    string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                    AttackDataSO attack = AssetDatabase.LoadAssetAtPath<AttackDataSO>(assetPath);
                    if (attack == null) continue;

                    // Filter by owner character if filter is active
                    if (characterHub != null && characterHub.SelectedCharacterFilter != null)
                    {
                        if (attack.ownerCharacter != characterHub.SelectedCharacterFilter)
                        {
                            continue;
                        }
                    }

                    string name = string.IsNullOrEmpty(attack.attackName) ? attack.name : attack.attackName;
                    string category = "2. ⚔️ 技データ一括管理/10. 📦 その他";

                    if (assetPath.Contains("AutoGenerated"))
                    {
                        category = "2. ⚔️ 技データ一括管理/09. 📁 自動生成(AutoGenerated)";
                    }
                    else if (name.StartsWith("Attack"))
                    {
                        if (name.Contains("Air")) category = "2. ⚔️ 技データ一括管理/02. 🌪️ 空中アタック";
                        else category = "2. ⚔️ 技データ一括管理/01. 🗡️ 地上アタック";
                    }
                    else if (name.StartsWith("Smash"))
                    {
                        bool isZZ = name.Contains("ZZ");
                        bool isAir = name.Contains("Air");
                        if (isZZ && isAir) category = "2. ⚔️ 技データ一括管理/06. ⚡ 空中溜めスマッシュ(ZZ)";
                        else if (isZZ && !isAir) category = "2. ⚔️ 技データ一括管理/05. ⚡ 地上溜めスマッシュ(ZZ)";
                        else if (!isZZ && isAir) category = "2. ⚔️ 技データ一括管理/04. 🌀 空中スマッシュ";
                        else category = "2. ⚔️ 技データ一括管理/03. 🔨 地上スマッシュ";
                    }
                    else if (name.StartsWith("Special"))
                    {
                        if (name.Contains("Air")) category = "2. ⚔️ 技データ一括管理/08. 🌌 空中必殺技";
                        else category = "2. ⚔️ 技データ一括管理/07. ✨ 地上必殺技";
                    }

                    tree.Add($"{category}/{name}", attack);
                }
            }

            // 3. 🧹 クリーンアップ
            cleanupTool = new CleanupToolView();
            tree.Add("3. 🧹 クリーンアップ", cleanupTool);

            return tree;
        }

        protected override void OnBeginDrawEditors()
        {
            var selected = this.MenuTree?.Selection?.SelectedValue;

            bool isAttackRelated = (selected is AttackDataSO) || (selected is CharacterSelectionHub) || (selected is CategoryView);

            // Auto-bind Timeline when an AttackData is selected
            if (selected is AttackDataSO attackData)
            {
                if (lastBoundAttackData != attackData)
                {
                    BindTimelineToPreviewCharacters(attackData);
                    lastBoundAttackData = attackData;
                }
            }

            SirenixEditorGUI.BeginHorizontalToolbar();
            {
                if (isAttackRelated)
                {
                    // Toggle L1 Category Nodes under 2. ⚔️ 技データ一括管理
                    if (SirenixEditorGUI.ToolbarButton("📂 カテゴリを展開"))
                    {
                        if (this.MenuTree != null)
                        {
                            foreach (var menuItem in this.MenuTree.EnumerateTree())
                            {
                                if (menuItem.Value is CharacterSelectionHub)
                                {
                                    menuItem.Toggled = true; // 2. ⚔️ 技データ一括管理を展開して 01~10 カテゴリ行を表示！
                                }
                                if (menuItem.Value is CategoryView)
                                {
                                    menuItem.Toggled = false; // 各カテゴリ内の技一覧は畳んだままスッキリ保持
                                }
                            }
                        }
                    }
                    if (SirenixEditorGUI.ToolbarButton("📁 カテゴリを畳む"))
                    {
                        if (this.MenuTree != null)
                        {
                            foreach (var menuItem in this.MenuTree.EnumerateTree())
                            {
                                if (menuItem.Value is CharacterSelectionHub)
                                {
                                    menuItem.Toggled = false; // 2. ⚔️ 技データ一括管理ノードごとシュッ！と一瞬で折りたたむ
                                }
                                if (menuItem.Value is CategoryView)
                                {
                                    menuItem.Toggled = false;
                                }
                            }
                        }
                    }

                    GUILayout.Space(15);
                }

                if (selected is AttackDataSO data)
                {
                    // 1. [ Owner Character with dynamic icon ]
                    string ownerName = data.ownerCharacter != null ? data.ownerCharacter.name : "未割り当て";
                    string ownerIcon = GetCharacterIcon(data.ownerCharacter);
                    if (SirenixEditorGUI.ToolbarButton($"{ownerIcon} {ownerName}"))
                    {
                        if (data.ownerCharacter != null)
                        {
                            Selection.activeObject = data.ownerCharacter;
                            EditorGUIUtility.PingObject(data.ownerCharacter);
                        }
                    }

                    // 2. [ Attack Name ]
                    if (SirenixEditorGUI.ToolbarButton($"⚔️ {data.attackName}"))
                    {
                        Selection.activeObject = data;
                        EditorGUIUtility.PingObject(data);
                    }
                }

                GUILayout.FlexibleSpace();

                if (isAttackRelated)
                {
                    // 3. [ 👻: ON / OFF ]
                    string loopBtnText = isAutoLoopEnabled ? "👻: ON" : "👻: OFF";
                    if (SirenixEditorGUI.ToolbarButton(loopBtnText))
                    {
                        isAutoLoopEnabled = !isAutoLoopEnabled;
                    }
                }

                // 4. [ 🗑️ HappyDelete ]
                if (selected is AttackDataSO attackDataToDelete)
                {
                    if (SirenixEditorGUI.ToolbarButton("🗑️ HappyDelete"))
                    {
                        string path = AssetDatabase.GetAssetPath(attackDataToDelete);
                        if (EditorUtility.DisplayDialog("⚠️ 削除確認", $"本当に 『{attackDataToDelete.attackName}』 を削除しますか？", "HappyDelete！", "キャンセル"))
                        {
                            AssetDatabase.DeleteAsset(path);
                            AssetDatabase.SaveAssets();
                            AssetDatabase.Refresh();
                        }
                    }
                }
            }
            SirenixEditorGUI.EndHorizontalToolbar();
        }

        public void SelectAttackInTree(AttackDataSO attack)
        {
            if (this.MenuTree == null || attack == null) return;
            foreach (var item in this.MenuTree.EnumerateTree())
            {
                if (item.Value?.ToString() == attack?.ToString())
                {
                    item.Select(); // Fixed CS0411!
                    Selection.activeObject = attack;
                    EditorGUIUtility.PingObject(attack);
                    BindTimelineToPreviewCharacters(attack);
                    break;
                }
            }
        }

        public static void BindTimelineToPreviewCharacters(AttackDataSO attackData)
        {
            if (attackData == null) return;

            var allCharas = Object.FindObjectsByType<CharacterMonoBeer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            if (allCharas == null || allCharas.Length == 0) return;

            if (cachedTargetPlayer == null)
            {
                foreach (var c in allCharas)
                {
                    if (c.name.Contains("Player") || c.name.Contains("とうふ") || (SafeGameDirector != null && c.gameObject.layer == GameDirector.PlayerLayer))
                    {
                        cachedTargetPlayer = c;
                        break;
                    }
                }
                if (cachedTargetPlayer == null && allCharas.Length > 0) cachedTargetPlayer = allCharas[0];
            }

            if (cachedTargetScarecrow == null)
            {
                foreach (var c in allCharas)
                {
                    if (c != cachedTargetPlayer && (c.name.Contains("Scarecrow") || c.name.Contains("Enemy") || c.name.Contains("Ghost") || (SafeGameDirector != null && c.gameObject.layer == GameDirector.EnemyLayer)))
                    {
                        cachedTargetScarecrow = c;
                        break;
                    }
                }
                if (cachedTargetScarecrow == null)
                {
                    foreach (var c in allCharas)
                    {
                        if (c != cachedTargetPlayer) { cachedTargetScarecrow = c; break; }
                    }
                }
            }

            if (attackData.timeline演出 != null)
            {
                if (cachedTargetPlayer != null)
                {
                    var director = cachedTargetPlayer.GetComponent<PlayableDirector>();
                    if (director == null) director = cachedTargetPlayer.gameObject.AddComponent<PlayableDirector>();

                    director.playableAsset = attackData.timeline演出;
                    director.time = 0;
                    foreach (var track in attackData.timeline演出.GetOutputTracks())
                    {
                        if (track is AttackTrack)
                        {
                            director.SetGenericBinding(track, cachedTargetPlayer);
                        }
                    }
                    director.RebuildGraph();
                    EditorUtility.SetDirty(director);
                }

                if (cachedTargetScarecrow != null)
                {
                    var scarecrowDirector = cachedTargetScarecrow.GetComponent<PlayableDirector>();
                    if (scarecrowDirector == null) scarecrowDirector = cachedTargetScarecrow.gameObject.AddComponent<PlayableDirector>();
                    scarecrowDirector.playableAsset = attackData.timeline演出;
                    scarecrowDirector.time = 0;
                    foreach (var track in attackData.timeline演出.GetOutputTracks())
                    {
                        if (track is AttackTrack)
                        {
                            scarecrowDirector.SetGenericBinding(track, cachedTargetScarecrow);
                        }
                    }
                    scarecrowDirector.RebuildGraph();
                    EditorUtility.SetDirty(scarecrowDirector);
                }

                // 🌟 シーン上の Player Preview をアクティブ選択して Timeline シークバーを操作可能にする
                if (cachedTargetPlayer != null)
                {
                    Selection.activeGameObject = cachedTargetPlayer.gameObject;
                    EditorGUIUtility.PingObject(cachedTargetPlayer.gameObject);
                }
                else
                {
                    Selection.activeObject = attackData.timeline演出;
                    EditorGUIUtility.PingObject(attackData.timeline演出);
                }

                EditorApplication.ExecuteMenuItem("Window/Sequencing/Timeline");
            }

            Debug.Log($"✨ [ツインバインド全自動大勝利！] 左『{cachedTargetPlayer?.name}』(シークバー手動連動) ＆ 右『{cachedTargetScarecrow?.name}』(ゴーストオートループ再生) に『{attackData.attackName}』を自動セット完了いたしましたぞォォ！！！");
        }


        protected override void OnDestroy()
        {
            base.OnDestroy();
            EditorApplication.update -= OnEditorUpdate;
            if (createNewData != null)
            {
                createNewData.DestroyCreatedInstance();
            }
        }
    }

    public class CategoryView
    {
        private string categoryName;
        private MonorisStudio studio;

        public CategoryView(string categoryName, MonorisStudio studio)
        {
            this.categoryName = categoryName;
            this.studio = studio;
        }

        [OnInspectorGUI]
        private void DrawGUI()
        {
            GUILayout.Label($"⚔️ {categoryName} 登録技一覧", EditorStyles.boldLabel);

            SirenixEditorGUI.BeginHorizontalToolbar();
            {
                if (SirenixEditorGUI.ToolbarButton("⚔️ 技を展開"))
                {
                    if (studio != null && studio.MenuTree != null)
                    {
                        foreach (var item in studio.MenuTree.EnumerateTree())
                        {
                            if (item.GetFullPath().Contains(categoryName) && item.ChildMenuItems.Count > 0)
                            {
                                item.Toggled = true;
                            }
                        }
                    }
                }
                if (SirenixEditorGUI.ToolbarButton("🗡️ 技を畳む"))
                {
                    if (studio != null && studio.MenuTree != null)
                    {
                        foreach (var item in studio.MenuTree.EnumerateTree())
                        {
                            if (item.GetFullPath().Contains(categoryName) && item.ChildMenuItems.Count > 0)
                            {
                                item.Toggled = false;
                            }
                        }
                    }
                }
            }
            SirenixEditorGUI.EndHorizontalToolbar();

            EditorGUILayout.Space(15);

            string path = "Assets/ProjectMonoris/ScriptableObjects/Battle";
            if (!Directory.Exists(path)) return;

            string[] guids = AssetDatabase.FindAssets("t:AttackDataSO", new[] { path });
            List<AttackDataSO> categoryAttacks = new List<AttackDataSO>();

            foreach (var g in guids)
            {
                string p = AssetDatabase.GUIDToAssetPath(g);
                var a = AssetDatabase.LoadAssetAtPath<AttackDataSO>(p);
                if (a == null) continue;

                if (studio.CharacterHub != null && studio.CharacterHub.SelectedCharacterFilter != null)
                {
                    if (a.ownerCharacter != studio.CharacterHub.SelectedCharacterFilter) continue;
                }

                string n = string.IsNullOrEmpty(a.attackName) ? a.name : a.attackName;
                bool match = false;

                if (categoryName.Contains("01. 🗡️ 地上アタック") && n.StartsWith("Attack") && !n.Contains("Air")) match = true;
                else if (categoryName.Contains("02. 🌪️ 空中アタック") && n.StartsWith("Attack") && n.Contains("Air")) match = true;
                else if (categoryName.Contains("03. 🔨 地上スマッシュ") && n.StartsWith("Smash") && !n.Contains("ZZ") && !n.Contains("Air")) match = true;
                else if (categoryName.Contains("04. 🌀 空中スマッシュ") && n.StartsWith("Smash") && !n.Contains("ZZ") && n.Contains("Air")) match = true;
                else if (categoryName.Contains("05. ⚡ 地上溜めスマッシュ(ZZ)") && n.StartsWith("Smash") && n.Contains("ZZ") && !n.Contains("Air")) match = true;
                else if (categoryName.Contains("06. ⚡ 空中溜めスマッシュ(ZZ)") && n.StartsWith("Smash") && n.Contains("ZZ") && n.Contains("Air")) match = true;
                else if (categoryName.Contains("07. ✨ 地上必殺技") && n.StartsWith("Special") && !n.Contains("Air")) match = true;
                else if (categoryName.Contains("08. 🌌 空中必殺技") && n.StartsWith("Special") && n.Contains("Air")) match = true;
                else if (categoryName.Contains("09. 📁 自動生成(AutoGenerated)") && p.Contains("AutoGenerated")) match = true;
                else if (categoryName.Contains("10. 📦 その他") && !n.StartsWith("Attack") && !n.StartsWith("Smash") && !n.StartsWith("Special") && !p.Contains("AutoGenerated")) match = true;

                if (match) categoryAttacks.Add(a);
            }

            if (categoryAttacks.Count == 0)
            {
                EditorGUILayout.HelpBox("このカテゴリに該当する技データ(SO)はありません。", MessageType.Info);
                return;
            }

            float viewWidth = EditorGUIUtility.currentViewWidth - 280;
            if (viewWidth < 200) viewWidth = 400;
            float btnWidth = 170;
            int maxCols = Mathf.Max(1, Mathf.FloorToInt(viewWidth / btnWidth));

            int col = 0;
            EditorGUILayout.BeginHorizontal();
            foreach (var att in categoryAttacks)
            {
                if (GUILayout.Button($"⚔️ {att.attackName}", GUILayout.Height(28), GUILayout.Width(btnWidth)))
                {
                    if (studio != null) studio.SelectAttackInTree(att);
                }
                col++;
                if (col >= maxCols)
                {
                    col = 0;
                    EditorGUILayout.EndHorizontal();
                    EditorGUILayout.BeginHorizontal();
                }
            }
            EditorGUILayout.EndHorizontal();
        }
    }

    public class CharacterSelectionHub
    {
        private MonorisStudio studio;
        public CharacterMonoBeer SelectedCharacterFilter { get; private set; }

        private static GameDirector SafeGameDirector =>
            Object.FindAnyObjectByType<GameDirector>(FindObjectsInactive.Include);

        public CharacterSelectionHub(MonorisStudio studioWindow)
        {
            this.studio = studioWindow;
        }

        [OnInspectorGUI]
        private void DrawHubGUI()
        {
            GUILayout.Label("⚔️ 所有キャラクター別 技フィルター ＆ シーン自動召喚ハブ", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Prefabs フォルダ内のキャラクターを選択すると、シーン上にプレハブ2体を自動召喚＆足元接地し、技リストを絞り込みます！", MessageType.Info);
            EditorGUILayout.Space(10);

            string prefabsFolder = "Assets/ProjectMonoris/Prefabs";
            string[] targetSubFolders = new string[] { "Player", "Enemy", "PlayerPlacement", "EnemyPlacement" };

            if (!Directory.Exists(prefabsFolder))
            {
                EditorGUILayout.HelpBox($"フォルダ '{prefabsFolder}' が見つかりません。", MessageType.Warning);
                return;
            }

            SirenixEditorGUI.BeginHorizontalToolbar();
            {
                if (GUILayout.Button("🌐 全キャラクターの技を表示 (フィルター解除)", GUILayout.Height(30)))
                {
                    SelectedCharacterFilter = null;
                    if (studio != null) studio.ForceMenuTreeRebuild();
                }
            }
            SirenixEditorGUI.EndHorizontalToolbar();

            EditorGUILayout.Space(10);

            foreach (var subFolder in targetSubFolders)
            {
                string fullSubPath = Path.Combine(prefabsFolder, subFolder);
                if (!Directory.Exists(fullSubPath)) continue;

                string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { fullSubPath });
                if (guids.Length == 0) continue;

                // フォルダ名に応じてアイコンを判定
                string folderIcon = "📁";
                string charIcon = "👤";
                if (subFolder.Contains("Player"))
                {
                    folderIcon = "🦸 プレイヤー族";
                    charIcon = "🏃";
                }
                else if (subFolder.Contains("Enemy"))
                {
                    folderIcon = "👹 エネミー族";
                    charIcon = "👾";
                }

                GUILayout.Label($"{folderIcon}({subFolder})", EditorStyles.boldLabel);
                SirenixEditorGUI.BeginIndentedVertical();

                foreach (var guid in guids)
                {
                    string p = AssetDatabase.GUIDToAssetPath(guid);
                    GameObject prefabObj = AssetDatabase.LoadAssetAtPath<GameObject>(p);
                    if (prefabObj == null) continue;

                    var charaBeer = prefabObj.GetComponent<CharacterMonoBeer>();
                    if (charaBeer == null) continue;

                    bool isSelected = (SelectedCharacterFilter == charaBeer);
                    GUI.backgroundColor = isSelected ? Color.green : Color.white;

                    if (GUILayout.Button($"{charIcon} {prefabObj.name}", GUILayout.Height(30)))
                    {
                        SelectedCharacterFilter = charaBeer;
                        SpawnAndGroundPreviewCharacters(prefabObj, subFolder);
                        if (studio != null) studio.ForceMenuTreeRebuild();
                    }

                    GUI.backgroundColor = Color.white;
                }

                SirenixEditorGUI.EndIndentedVertical();
                EditorGUILayout.Space(5);
            }

            // Display Category Attack List on Right Side for quick selection
            DrawCategoryAttackGrid();
        }

        private void DrawCategoryAttackGrid()
        {
            EditorGUILayout.Space(15);
            GUILayout.Label("⚔️ カテゴリ別・登録技一覧 (ワンクリック選択)", EditorStyles.boldLabel);

            string path = "Assets/ProjectMonoris/ScriptableObjects/Battle";
            if (!Directory.Exists(path)) return;

            string[] guids = AssetDatabase.FindAssets("t:AttackDataSO", new[] { path });
            List<AttackDataSO> attacks = new List<AttackDataSO>();
            foreach (var g in guids)
            {
                string p = AssetDatabase.GUIDToAssetPath(g);
                var a = AssetDatabase.LoadAssetAtPath<AttackDataSO>(p);
                if (a != null)
                {
                    if (SelectedCharacterFilter == null || a.ownerCharacter == SelectedCharacterFilter)
                    {
                        attacks.Add(a);
                    }
                }
            }

            if (attacks.Count == 0)
            {
                EditorGUILayout.HelpBox("該当する技データ(SO)が存在しません。", MessageType.Info);
                return;
            }

            var categories = attacks.GroupBy(a =>
            {
                string n = string.IsNullOrEmpty(a.attackName) ? a.name : a.attackName;
                if (n.StartsWith("Attack")) return n.Contains("Air") ? "02. 🌪️ 空中アタック" : "01. 🗡️ 地上アタック";
                if (n.StartsWith("Smash"))
                {
                    bool isZZ = n.Contains("ZZ");
                    bool isAir = n.Contains("Air");
                    if (isZZ && isAir) return "06. ⚡ 空中溜めスマッシュ(ZZ)";
                    if (isZZ && !isAir) return "05. ⚡ 地上溜めスマッシュ(ZZ)";
                    if (!isZZ && isAir) return "04. 🌀 空中スマッシュ";
                    return "03. 🔨 地上スマッシュ";
                }
                if (n.StartsWith("Special")) return n.Contains("Air") ? "08. 🌌 空中必殺技" : "07. ✨ 地上必殺技";
                return "10. 📦 その他";
            }).OrderBy(g => g.Key);

            float viewWidth = EditorGUIUtility.currentViewWidth - 280;
            if (viewWidth < 200) viewWidth = 400;
            float btnWidth = 170;
            int maxCols = Mathf.Max(1, Mathf.FloorToInt(viewWidth / btnWidth));

            foreach (var group in categories)
            {
                GUILayout.Label($"{group.Key} ({group.Count()}個)", EditorStyles.boldLabel);
                SirenixEditorGUI.BeginIndentedVertical();
                int col = 0;
                EditorGUILayout.BeginHorizontal();
                foreach (var att in group)
                {
                    if (GUILayout.Button($"⚔️ {att.attackName}", GUILayout.Height(28), GUILayout.Width(btnWidth)))
                    {
                        if (studio != null)
                        {
                            studio.SelectAttackInTree(att);
                        }
                    }
                    col++;
                    if (col >= maxCols)
                    {
                        col = 0;
                        EditorGUILayout.EndHorizontal();
                        EditorGUILayout.BeginHorizontal();
                    }
                }
                EditorGUILayout.EndHorizontal();
                SirenixEditorGUI.EndIndentedVertical();
                EditorGUILayout.Space(5);
            }
        }

        private void SpawnAndGroundPreviewCharacters(GameObject prefabObj, string subFolder)
        {
            var existingCharas = Object.FindObjectsByType<CharacterMonoBeer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            foreach (var c in existingCharas)
            {
                if (c != null && (c.name.Contains("_PlayerPreview") || c.name.Contains("_GhostPreview") || c.name.Contains("Scarecrow") || c.name.Contains("とうふ") || c.name.Contains("Player") || c.name.Contains("Preview")))
                {
                    if (SafeGameDirector != null)
                    {
                        SafeGameDirector.UnregisterCharacter(SafeGameDirector.playerLayer, c);
                        SafeGameDirector.UnregisterCharacter(SafeGameDirector.enemyLayer, c);
                    }
                    Undo.DestroyObjectImmediate(c.gameObject);
                }
            }
            if (SafeGameDirector != null)
            {
                SafeGameDirector.ActiveCharacterList.RemoveAll(x => x == null || (x is Object obj && obj == null));
            }

            GameObject leftObj = (GameObject)PrefabUtility.InstantiatePrefab(prefabObj);
            leftObj.name = $"{prefabObj.name}_PlayerPreview";
            leftObj.transform.position = new Vector3(-2.0f, 0f, 0f);

            GameObject rightObj = (GameObject)PrefabUtility.InstantiatePrefab(prefabObj);
            rightObj.name = $"{prefabObj.name}_GhostPreview";
            rightObj.transform.position = new Vector3(2.0f, 0f, 0f);

            // Configure layers and Apply ChangePersonality (Left ALWAYS Player, Right ALWAYS Enemy)
            var leftBeer = leftObj.GetComponent<CharacterMonoBeer>();
            var rightBeer = rightObj.GetComponent<CharacterMonoBeer>();

            //if (SafeGameDirector != null && leftBeer != null)
            //{
            //    SafeGameDirector.MainPlayer = leftBeer;
            //}


            if (leftBeer != null)
            {
                leftBeer.ChangeMyLocalScale(new Vector3(1, 1, 1));
                leftBeer.SetControlMode(true);
            }
            if (rightBeer != null)
            {
                rightBeer.ChangeMyLocalScale(new Vector3(-1, 1, 1));
                rightBeer.SetControlMode(false);
            }

            SnapToGround(leftObj);
            SnapToGround(rightObj);

            Undo.RegisterCreatedObjectUndo(leftObj, "Spawn Player Preview");
            Undo.RegisterCreatedObjectUndo(rightObj, "Spawn Ghost Preview");

            MonorisStudio.SetCachedTargets(leftBeer, rightBeer);

            Debug.Log($"✨ [召喚＆接地完了] 『{prefabObj.name}』 をシーン上に2体自動配置（左:Player / 右:Enemy100%固定＆足元接地）いたしました！");
        }

        private void SnapToGround(GameObject go)
        {
            if (go == null) return;

            Physics2D.SyncTransforms();

            Collider2D col = go.GetComponent<Collider2D>();
            if (col == null) col = go.GetComponentInChildren<Collider2D>();

            float goX = go.transform.position.x;
            float foundGroundY = -9999f;
            bool groundFound = false;

            // 1. GameDirector の StaticWallList から判定
            if (SafeGameDirector != null && SafeGameDirector.StaticWallList != null && SafeGameDirector.StaticWallList.Count > 0)
            {
                foreach (var w in SafeGameDirector.StaticWallList)
                {
                    if (w == null || w.gameObject == go || w.transform.IsChildOf(go.transform)) continue;
                    Bounds b = w.bounds;
                    if (goX >= b.min.x - 0.5f && goX <= b.max.x + 0.5f)
                    {
                        if (b.max.y > foundGroundY || !groundFound)
                        {
                            foundGroundY = b.max.y;
                            groundFound = true;
                        }
                    }
                }
            }

            // 2. シーン内の Ground/Wall コライダー走査
            if (!groundFound)
            {
                var allColliders = Object.FindObjectsByType<Collider2D>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
                foreach (var w in allColliders)
                {
                    if (w == null || w.gameObject == go || w.transform.IsChildOf(go.transform) || w.isTrigger) continue;

                    bool isGround = w.gameObject.layer == LayerMask.NameToLayer("Ground") ||
                        w.name.ToLower().Contains("ground") ||
                        w.name.ToLower().Contains("floor") ||
                        w.name.ToLower().Contains("wall") ||
                        (SafeGameDirector != null && ((1 << w.gameObject.layer) & SafeGameDirector.groundLayer.value) != 0);

                    if (isGround)
                    {
                        Bounds b = w.bounds;
                        if (goX >= b.min.x - 0.5f && goX <= b.max.x + 0.5f)
                        {
                            if (b.max.y > foundGroundY || !groundFound)
                            {
                                foundGroundY = b.max.y;
                                groundFound = true;
                            }
                        }
                    }
                }
            }

            // 3. RaycastAll によるフォールバック
            Vector3 rayStart = go.transform.position + Vector3.up * 10.0f;
            int mask = SafeGameDirector != null && SafeGameDirector.groundLayer.value != 0 ?
                SafeGameDirector.groundLayer.value : ~LayerMask.GetMask("Ignore Raycast");
            RaycastHit2D[] hits = Physics2D.RaycastAll(rayStart, Vector2.down, 30.0f, mask);
            foreach (var h in hits)
            {
                if (h.collider != null && h.collider.gameObject != go && !h.collider.transform.IsChildOf(go.transform) && !h.collider.isTrigger)
                {
                    if (h.point.y > foundGroundY || !groundFound)
                    {
                        foundGroundY = h.point.y;
                        groundFound = true;
                    }
                }
            }

            if (groundFound)
            {
                if (col != null)
                {
                    float offsetToFeet = col.bounds.min.y - go.transform.position.y;
                    go.transform.position = new Vector3(go.transform.position.x, foundGroundY - offsetToFeet, go.transform.position.z);
                }
                else
                {
                    go.transform.position = new Vector3(go.transform.position.x, foundGroundY, go.transform.position.z);
                }
            }
        }
    }

    
    public class CreateNewAttackData
    {
        [PropertySpace(10)]
        [LabelText("⚔️ 技名 (Attack Name)")]
        public string attackName = "NewAttackCombo";

        [LabelText("［所有キャラクター］")]
        public CharacterMonoBeer ownerCharacterObject;

        [ValueDropdown("GetCharacterPrefabNames")]
        [LabelText("［ドロップダウン検索］")]
        public string selectedCharacterPrefabName;

        private List<string> GetCharacterPrefabNames()
        {
            List<string> list = new List<string> { "未指定" };
            string folder = "Assets/ProjectMonoris/Prefabs";
            if (Directory.Exists(folder))
            {
                string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { folder });
                foreach (var g in guids)
                {
                    string p = AssetDatabase.GUIDToAssetPath(g);
                    var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(p);
                    if (prefab != null && prefab.GetComponent<CharacterMonoBeer>() != null)
                    {
                        list.Add(prefab.name);
                    }
                }
            }
            return list;
        }

        [PropertySpace(20)] // Fixed CS0592!
        [Button("⚔️ 新規アタックデータ(SO)＆タイムラインを爆誕させる！", ButtonSizes.Gigantic)]
        private void CreateAsset()
        {
            if (string.IsNullOrEmpty(attackName))
            {
                EditorUtility.DisplayDialog("⚠️ 警告", "技名を入力してください！", "OK");
                return;
            }

            CharacterMonoBeer targetOwner = ownerCharacterObject;
            string charFolderName = "Common";

            if (targetOwner == null && !string.IsNullOrEmpty(selectedCharacterPrefabName) && selectedCharacterPrefabName != "未指定")
            {
                string folder = "Assets/ProjectMonoris/Prefabs";
                string[] guids = AssetDatabase.FindAssets($"{selectedCharacterPrefabName} t:Prefab", new[] { folder });
                if (guids.Length > 0)
                {
                    string p = AssetDatabase.GUIDToAssetPath(guids[0]);
                    var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(p);
                    if (prefab != null) targetOwner = prefab.GetComponent<CharacterMonoBeer>();
                }
            }

            if (targetOwner != null)
            {
                charFolderName = targetOwner.name.Replace("(Clone)", "").Trim();
            }
            else if (!string.IsNullOrEmpty(selectedCharacterPrefabName) && selectedCharacterPrefabName != "未指定")
            {
                charFolderName = selectedCharacterPrefabName;
            }

            // Subfolder paths
            string folderPath = $"Assets/ProjectMonoris/ScriptableObjects/Battle/{charFolderName}";
            string timelineFolder = $"Assets/ProjectMonoris/Timelines/{charFolderName}";

            string assetPath = $"{folderPath}/{attackName}.asset";
            string timelinePath = $"{timelineFolder}/T_{attackName}.playable";

            // Overwrite Protection Check
            if (File.Exists(assetPath) || File.Exists(timelinePath) || AssetDatabase.LoadAssetAtPath<AttackDataSO>(assetPath) != null)
            {
                EditorUtility.DisplayDialog("⚠️ 同名ファイル検出エラー", $"同名のファイル（『{attackName}』または『T_{attackName}』）がすでにキャラ『{charFolderName}』フォルダに存在します。\n意図しない上書きを防止するため処理を中断いたしました！", "OK");
                Debug.LogError($"🚫 [生成中断] 『{assetPath}』 または 『{timelinePath}』 がすでに存在します。");
                return;
            }

            // Create Directories if missing
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }
            if (!Directory.Exists(timelineFolder))
            {
                Directory.CreateDirectory(timelineFolder);
            }

            // Create Assets
            AttackDataSO newAttackData = ScriptableObject.CreateInstance<AttackDataSO>();
            newAttackData.attackName = attackName;
            newAttackData.ownerCharacter = targetOwner;

            AssetDatabase.CreateAsset(newAttackData, assetPath);

            TimelineAsset timeline = ScriptableObject.CreateInstance<TimelineAsset>();
            AssetDatabase.CreateAsset(timeline, timelinePath);

            AttackTrack track = timeline.CreateTrack<AttackTrack>(null, "⚔️ AttackTrack");
            track.targetAttackData = newAttackData;
            newAttackData.timeline演出 = timeline;

            TimelineClip clip = track.CreateClip<AttackPlayableAsset>();
            clip.start = 0;
            clip.duration = 10.0 / 60.0;

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"✨ 新規技 『{attackName}』 がキャラ 『{charFolderName}』 フォルダ（{folderPath} / {timelineFolder}）に全自動で爆誕しましたぞォォ！！！");
            Selection.activeObject = newAttackData;
        }

        public void DestroyCreatedInstance()
        {
            // Clean up
        }
    }

    public class CleanupToolView
    {
        [Button("🧹 未使用の自動生成AttackSettingを一括HappyDelete！！！", ButtonSizes.Gigantic)]
        private void CleanupUnusedAttackSettings()
        {
            string folderPath = "Assets/ProjectMonoris/ScriptableObjects/Battle/AutoGenerated";
            if (!Directory.Exists(folderPath)) return;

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
                                usedSettings.Add(attackAsset.targetAttackSetting);
                            }
                        }
                    }
                }
            }

            string[] files = Directory.GetFiles(folderPath, "*.asset", SearchOption.AllDirectories);
            int deletedCount = 0;

            foreach (var file in files)
            {
                var settingAsset = AssetDatabase.LoadAssetAtPath<AttackSettingSO>(file);
                if (settingAsset != null && !usedSettings.Contains(settingAsset))
                {
                    AssetDatabase.DeleteAsset(file);
                    deletedCount++;
                }
            }

            string[] subDirs = Directory.GetDirectories(folderPath, "*", SearchOption.AllDirectories);
            foreach (var dir in subDirs)
            {
                if (Directory.Exists(dir) && Directory.GetFiles(dir).Length == 0 && Directory.GetDirectories(dir).Length == 0)
                {
                    string relativePath = dir.Replace(Application.dataPath, "Assets");
                    AssetDatabase.DeleteAsset(relativePath);
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"✨ [クリーンアップ完了] 未使用の自動生成AttackSettingを一括HappyDeleteしました！");
        }
    }

    public class MonorisToolWindow : EditorWindow
    {
        private static Dictionary<int, EvacuatedInfo> evacRegistry = new Dictionary<int, EvacuatedInfo>();
        private static List<GameObject> evacuatedObjects = new List<GameObject>();

        private struct EvacuatedInfo
        {
            public Vector3 localPosition;
            public Quaternion localRotation;
            public Vector3 localScale;
            public Transform parent;
        }

        [MenuItem("MonorisEngine/🛠️ Tools")]
        public static void ShowWindow()
        {
            GetWindow<MonorisToolWindow>("Monoris Tools");
        }

        private void OnGUI()
        {
            GUILayout.Label("🌟 Monoris Engine 便利ツールハブ (Tools)", EditorStyles.boldLabel);
            EditorGUILayout.Space(10);

            GUILayout.Label("🚀 1. Sceneオブジェクト一時退避・復帰システム", EditorStyles.boldLabel);
            int evacCount = evacuatedObjects.Count;
            EditorGUILayout.HelpBox($"現在、{evacCount} 個のオブジェクトがシェルターに退避中（実行時も完全沈黙）であります！", MessageType.Info);
            EditorGUILayout.Space(5);

            if (GUILayout.Button("🚀 選択オブジェクトを一時退避（完全沈黙）", GUILayout.Height(35)))
            {
                EvacuateSelected();
            }
            EditorGUILayout.Space(5);

            if (GUILayout.Button("🔄 すべてのオブジェクトを元の場所に復帰", GUILayout.Height(35)))
            {
                ReturnAll();
            }

            EditorGUILayout.Space(20);
            GUILayout.Label("🧹 2. タイムライン自動生成アセットのクリーンアップ", EditorStyles.boldLabel);
            if (GUILayout.Button("🧹 未使用の自動生成AttackSettingを一括HappyDelete！！！", GUILayout.Height(35)))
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

            GameObject shelter = GameObject.Find("=== EVACUATION_SHELTER ===");
            if (shelter == null)
            {
                shelter = new GameObject("=== EVACUATION_SHELTER ===");
                shelter.SetActive(false);
            }

            Undo.RegisterCreatedObjectUndo(shelter, "Create Evacuation Shelter");

            foreach (var go in targets)
            {
                if (go == shelter || evacRegistry.ContainsKey(go.GetInstanceID())) continue;

                EvacuatedInfo info = new EvacuatedInfo
                {
                    localPosition = go.transform.localPosition,
                    localRotation = go.transform.localRotation,
                    localScale = go.transform.localScale,
                    parent = go.transform.parent
                };

                Undo.RegisterFullObjectHierarchyUndo(go, "Evacuate Object");

                evacRegistry[go.GetInstanceID()] = info;
                evacuatedObjects.Add(go);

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

                    go.transform.SetParent(info.parent, true);
                    go.transform.localPosition = info.localPosition;
                    go.transform.localRotation = info.localRotation;
                    go.transform.localScale = info.localScale;

                    Debug.Log($"✨ [復帰完了] {go.name} が元の座標に完全同期して帰還しました！");
                }
            }

            evacRegistry.Clear();
            evacuatedObjects.Clear();

            GameObject shelter = GameObject.Find("=== EVACUATION_SHELTER ===");
            if (shelter != null)
            {
                DestroyImmediate(shelter);
            }
        }

        private static void CleanupUnusedAttackSettings()
        {
            string folderPath = "Assets/ProjectMonoris/ScriptableObjects/Battle/AutoGenerated";
            if (!Directory.Exists(folderPath)) return;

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
                                usedSettings.Add(attackAsset.targetAttackSetting);
                            }
                        }
                    }
                }
            }

            string[] files = Directory.GetFiles(folderPath, "*.asset", SearchOption.AllDirectories);
            int deletedCount = 0;

            foreach (var file in files)
            {
                var settingAsset = AssetDatabase.LoadAssetAtPath<AttackSettingSO>(file);
                if (settingAsset != null && !usedSettings.Contains(settingAsset))
                {
                    AssetDatabase.DeleteAsset(file);
                    deletedCount++;
                }
            }

            string[] subDirs = Directory.GetDirectories(folderPath, "*", SearchOption.AllDirectories);
            foreach (var dir in subDirs)
            {
                if (Directory.Exists(dir) && Directory.GetFiles(dir).Length == 0 && Directory.GetDirectories(dir).Length == 0)
                {
                    string relativePath = dir.Replace(Application.dataPath, "Assets");
                    AssetDatabase.DeleteAsset(relativePath);
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"✨ [クリーンアップ完了] 未使用の自動生成AttackSettingを一括HappyDeleteしました！");
        }



        // End Of Class
    }

    // End Of Name Space
}

#endif
