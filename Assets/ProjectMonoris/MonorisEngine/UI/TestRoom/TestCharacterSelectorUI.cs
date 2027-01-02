using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using MonorisEngine.Directors;
using MonorisEngine.Core;
using MonorisEngine.Defines;
using MonorisEngine.MonoBeer;

namespace MonorisEngine.UI
{
    /// <summary>
    /// P1/P2のキャラクター動的変更（Dropdown）、操作スワップ（Swap）、およびAI思考ON/OFFフリーズを完全一元管理するデバッグUIクラスですの！
    /// </summary>
    public class TestCharacterSelectorUI : MonoBehaviour
    {
        [Header("UI References - Dropdowns")]
        [SerializeField] private TMP_Dropdown p1Dropdown;        // P1（操作キャラ）選択用
        [SerializeField] private TMP_Dropdown p2Dropdown;        // P2（敵キャラ）選択用

        [Header("UI References - Buttons")]
        [SerializeField] private Button swapButton;             // ① P1/P2 操作スワップ実行ボタン
        [SerializeField] private Button toggleAiButton;         // ② AI思考 ON/OFF フリーズ切替ボタン
        [SerializeField] private TextMeshProUGUI aiButtonText;  // AIボタンのテキスト表示用

        private List<int> displayedCharaIds = new List<int>(); // ドロップダウンの並び順に キャラID を詰める箱
        private bool isAiCurrentlyEnabled = true;

        int currentP1CharaId;
        int currentP2CharaId;

        public void Startup(int defaultP1CharaId, int defaultP2CharaId)
        {
            currentP1CharaId = defaultP1CharaId; // プレイヤー側プレビューキャラのIDを保持
            currentP2CharaId = defaultP2CharaId; // エネミー側プレビューキャラのIDを保持

            // 1. ドロップダウンリストの初期化と選択肢のバチコン登録！
            InitDropdowns(defaultP1CharaId, defaultP2CharaId);

            // 2. ボタンおよびドロップダウンのリスナー登録
            if (swapButton != null) swapButton.onClick.AddListener(OnSwapButtonClicked);
            if (toggleAiButton != null) toggleAiButton.onClick.AddListener(OnToggleAiButtonClicked);

            if (p1Dropdown != null) p1Dropdown.onValueChanged.AddListener(OnP1SelectionChanged);
            if (p2Dropdown != null) p2Dropdown.onValueChanged.AddListener(OnP2SelectionChanged);

            UpdateAiButtonText();
        }


        /// <summary>
        /// インスペクターで設定されたキャラクターリストから、Dropdownの選択肢を自動構築しますの！
        /// </summary>
        private void InitDropdowns(int defaultP1CharaId, int defaultP2CharaId)
        {
            CharacterCatalogSO charaCatalog = GameDirector.Instance.charaCatalog;

            // ドロップダウンリスト　の入れ物を用意
            List<TMP_Dropdown.OptionData> optionsData = new List<TMP_Dropdown.OptionData>();


            int defaultP1Index = 0;
            int defaultP2Index = 0;

            for (int i = 0; i < charaCatalog.characterList.Count; i++)
            {
                var chara = charaCatalog.characterList[i];

                if (chara == null) continue;
                if (chara.prefab == null)
                {
                    Debug.Log($"[TestCharacterSelectorUI.cs] : CharacterCatalo の ID:{chara.id} の Prefab がセットされていません！");
                    continue;
                }

                string label = string.IsNullOrEmpty(chara.charaName) ? "Unknown" : chara.charaName;
                optionsData.Add(new TMP_Dropdown.OptionData(label));

                displayedCharaIds.Add(chara.id); // optionsData と順番が1:1でピッタリ揃います！

                // 実際に追加された番号（末尾）を取得！（上記 continue でスルーされてもこれなら問題なく詰めていける）
                int currentOptionIndex = optionsData.Count - 1;

                if (chara.id == defaultP1CharaId) defaultP1Index = currentOptionIndex;
                if (chara.id == defaultP2CharaId) defaultP2Index = currentOptionIndex;
            }

            if (p1Dropdown != null)
            {
                p1Dropdown.ClearOptions();
                p1Dropdown.AddOptions(optionsData);
                p1Dropdown.SetValueWithoutNotify(defaultP1Index); // PlayerPreview一致P1（左側プレイヤー）キャラ
            }

            if (p2Dropdown != null)
            {
                p2Dropdown.ClearOptions();
                p2Dropdown.AddOptions(optionsData);
                p2Dropdown.SetValueWithoutNotify(defaultP2Index); // GhostPreview一致P2（右側エネミー）キャラ
            }
        }

        /// <summary>
        /// P1（操作キャラ）のドロップダウン変更時：旧キャラを破棄して新キャラを動的スポーンして！とディレクターにおねだりするの。
        /// </summary>
        private void OnP1SelectionChanged(int index)
        {
            if (index < 0 || index >= displayedCharaIds.Count) return;

            var director = GameDirector.Instance;

            // displayedCharaIds の index 番目の id を用いて Catalog からキャラをゲット
            var newP1 = director.charaCatalog.GetCharacterById(displayedCharaIds[index]);
            if (newP1 == null) return;

            // 現在のアクティブな旧P1キャラを取得
            CharacterMonoBeer oldP1 = director.currentAttackStudioPlayer;

            // 旧キャラの座標・回転を取得（旧キャラがいなければ Vector3.zero / Quaternion.identity）
            Vector3 spawnPos = (oldP1 != null) ? oldP1.GetMyPosition : Vector3.zero;
            Quaternion spawnRot = (oldP1 != null) ? oldP1.transform.rotation : Quaternion.identity;

            // 🌟 GameDirector に旧キャラ、新プレハブ、スポーン位置、回転を渡して安全交代をバチコン委託！
            director.currentAttackStudioPlayer
                = director.DeleteAndSpawnNewCharacter(
                oldCharacter: oldP1,
                newPrefab: newP1.prefab,
                spawnPos: spawnPos,
                spawnRot: spawnRot,
                isPlayer: true
                );

            Debug.Log($"<color=cyan>✨ [DropdownUI] P1 キャラクター切り替えを GameDirector へリクエストいたしましたわっ！]" +
                $"（選択: 『{newP1.charaName}』）</color>");
        }


        /// <summary>
        /// P2（敵キャラ）のドロップダウン変更時：旧キャラを破棄して新キャラを動的スポーン！
        /// </summary>
        private void OnP2SelectionChanged(int index)
        {
            if (index < 0 || index >= displayedCharaIds.Count) return;

            var director = GameDirector.Instance;

            // displayedCharaIds の index 番目の id を用いて Catalog からキャラをゲット
            var newP2 = director.charaCatalog.GetCharacterById(displayedCharaIds[index]);
            if (newP2 == null) return;

            // 現在のアクティブな旧P1キャラを取得
            CharacterMonoBeer oldP2 = director.currentAttackStudioEnemy;

            // 旧キャラの座標・回転を取得（旧キャラがいなければ Vector3.zero / Quaternion.identity）
            Vector3 spawnPos = (oldP2 != null) ? oldP2.GetMyPosition : Vector3.zero;
            Quaternion spawnRot = (oldP2 != null) ? oldP2.transform.rotation : Quaternion.identity;

            // 🌟 GameDirector に旧キャラ、新プレハブ、スポーン位置、回転を渡して安全交代をバチコン委託！
            director.currentAttackStudioEnemy
                = director.DeleteAndSpawnNewCharacter(
                oldCharacter: oldP2,
                newPrefab: newP2.prefab,
                spawnPos: spawnPos,
                spawnRot: spawnRot,
                isPlayer: false
                );

            Debug.Log($"<color=yellow>⚡ [DropdownUI] P2 キャラクター切り替えを GameDirector へリクエストいたしましたわっ！" +
                $"（選択: 『{newP2.charaName}』）</color>");
        }


        private Vector3 GetAdjustedSpawnPosition(Vector3 rawPos)
        {
            // 1. スポーン位置の上（+10m）から下に向かって Ground レイヤーをレイキャスト！
            int groundMask = LayerMask.GetMask("Ground"); // ※プロジェクトの地面レイヤー名に合わせてね♪
            RaycastHit2D hit = Physics2D.Raycast(rawPos + Vector3.up * 10.0f, Vector2.down, 15.0f, groundMask);

            if (hit.collider != null)
            {
                // 2. 地面の表面（hit.point.y）にほんの少しだけ浮かせた位置（+0.1m）を返す！
                return new Vector3(rawPos.x, hit.point.y + 0.1f, rawPos.z);
            }

            return rawPos; // 地面が見つからなければ元の位置
        }

        /// <summary>
        /// P1とP2の操作権限・レイヤーを一発でスワップする処理！
        /// </summary>
        public void OnSwapButtonClicked()
        {
            var director = GameDirector.Instance;
            if (director == null || director.ActiveCharacterList.Count == 0)
            {
                Debug.LogWarning("[SwapUI] プレイヤーまたは敵が存在しません！");
                return;
            }

            var p1 = director.currentAttackStudioPlayer;
            var p2 = director.currentAttackStudioEnemy;

            if (p1 == null || p2 == null)
            {
                Debug.LogWarning("[SwapUI] P1 または P2 の実体が存在しませんの！");
                return;
            }

            // Hierarchy の表示名変更
            p2.gameObject.name = $"{p2.charaData.charaName} (1P)";
            p1.gameObject.name = $"{p1.charaData.charaName} (2P)";

            // CharacterMonoBeer の SetControlMode で操作権限・レイヤーを一括スワップ！
            p1.SetControlMode(false);
            p1.SetAIControlEnabled(isAiCurrentlyEnabled);  // スワップ後も、現在の AIControl : ON/OFF を引き継ぐ

            p2.SetControlMode(true);
            p2.SetAIControlEnabled(false);

            // p1 と p2 を入れ替え
            director.currentAttackStudioPlayer = p2;
            director.currentAttackStudioEnemy = p1;

            // メインプレイヤー変更 ＆ カメラ追従セット
            director.ChangeMainPlayer(director.currentAttackStudioPlayer);

            // GameDirector 側の管理リストを更新
            director.ActiveCharacterList.Remove(p1);
            director.ActiveCharacterList.Remove(p2);
            director.ColliderToActiveCharacterDict.Remove(p1.GetContext.MyCollider);
            director.ColliderToActiveCharacterDict.Remove(p1.GetContext.MyHitBox);
            director.ColliderToActiveCharacterDict.Remove(p2.GetContext.MyCollider);
            director.ColliderToActiveCharacterDict.Remove(p2.GetContext.MyHitBox);

            director.ActiveCharacterList.Add(p2);
            director.ActiveCharacterList.Add(p1);
            director.ColliderToActiveCharacterDict.Add(p2.GetContext.MyCollider, p2);
            director.ColliderToActiveCharacterDict.Add(p2.GetContext.MyHitBox, p2);
            director.ColliderToActiveCharacterDict.Add(p1.GetContext.MyCollider, p1);
            director.ColliderToActiveCharacterDict.Add(p1.GetContext.MyHitBox, p1);

            // UIのDropdownの選択表示も連動してバチコン！と入れ替え
            if (p1Dropdown != null && p2Dropdown != null)
            {
                int tempVal = p1Dropdown.value;
                p1Dropdown.SetValueWithoutNotify(p2Dropdown.value);
                p2Dropdown.SetValueWithoutNotify(tempVal);
            }


            Debug.Log("<color=cyan>✨ [SwapUI] P1 と P2 の操作権限をバチコン！とスワップ完了いたしましたわっ！</color>");
        }

        /// <summary>
        /// 敵の AI思考（isAIControl）を ON / OFF（フリーズ）一括切り替え！
        /// </summary>
        public void OnToggleAiButtonClicked()
        {
            var director = GameDirector.Instance;
            if (director == null || director.ActiveCharacterList.Count == 0) return;

            isAiCurrentlyEnabled = !isAiCurrentlyEnabled;

            foreach (var enemyBeer in director.ActiveCharacterList)
            {
                if (enemyBeer is ICharacterMonoBeer beer)
                {
                    beer.SetAIControlEnabled(isAiCurrentlyEnabled);
                }
            }

            UpdateAiButtonText();

            Debug.Log($"<color=yellow>⚡ [SwapUI] 敵のAI思考を {(isAiCurrentlyEnabled ? "【ON (動作中)】" : "【OFF (プスン…フリーズ)】")} に切り替えましたのっ！</color>");
        }

        private void UpdateAiButtonText()
        {
            if (aiButtonText != null)
            {
                aiButtonText.text = isAiCurrentlyEnabled ? "AI: [ON]" : "AI: [OFF]";
            }
        }
    }
}
