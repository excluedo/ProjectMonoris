using UnityEngine;using UnityEngine.UI;using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using TMPro;
using Sirenix.OdinInspector;
using CharacterController = MonorisEngine.Controllers.CharacterController;
using MonorisEngine.Directors.Tools;
using MonorisEngine.Core;
using MonorisEngine.Defines;
using MonorisEngine.MonoBeer;
using MonorisEngine.UI;



namespace MonorisEngine.Directors
{

    public class GameDirector : MonoBehaviour
    {
        // --- シングルトン設定 ---
        private static GameDirector _instance;

        // 外部から「GameManager.Instance」でアクセスするための窓口
        public static GameDirector Instance
        {
            get
            {
                // インスタンスが存在しない場合、エラーを出して開発者に知らせる
                if (_instance == null)
                {
                    Debug.LogError($"{nameof(GameDirector)} がシーン内に見当たりません！プレハブを配置するか、生成を確認してください。");
                }
                return _instance;
            }
        }


        IController specialReservedController;

        PlayerInput playerInput;
        IInput inputHandler;
        IBattleUI battleUI;
        IDebugDisplay debugDisplay;

        // AttackStudioScene におけるキャラ情報保持
        int savedPlayerCharaId = -1;
        int savedEnemyCharaId = -1;
        public CharacterMonoBeer currentAttackStudioPlayer;
        public CharacterMonoBeer currentAttackStudioEnemy;

        public ICameraSystem MainCameraSystem { get; private set; }
        public ICharacterMonoBeer MainPlayer { get; private set; } // カメラ追従 ・ 敵AIの索敵軽量化 等に利用

        public IBattleUI BattleUI => battleUI;

        public struct ChangeDebugCharaInfo
        {
            public bool isPlayer;
            public CharacterMonoBeer oldCharacter;
            public Vector3 oldScale;
            public GameObject newPrefab;
            public Vector3 spawnPos;
            public Quaternion spawnRot;
        }

        ChangeDebugCharaInfo _ChangeDebugCharaInfo;
        bool hasDebugCharacterChangeRequest;

        [Header("キャラクターカタログSO")]
        public CharacterCatalogSO charaCatalog;
        [Header("バレットカタログSO")]
        public CharacterCatalogSO bulletCatalog;
        [Header("状態異常カタログSO")]
        public AilmentCatalogSO ailmentCatalog;

        [Space(10)]
        [Header("プレイヤーのレイヤー")]
        public LayerMask playerLayer;
        [Header("プレイヤーのヒットボックスレイヤー")]
        public LayerMask playerHitBoxLayer;
        [Header("エネミーのレイヤー")]
        public LayerMask enemyLayer;
        [Header("エネミーのヒットボックスレイヤー")]
        public LayerMask enemyHitBoxLayer;
        [Header("プレイヤーの設置攻撃レイヤー")]
        public LayerMask playerPlacementLayer;
        [Header("プレイヤーの設置攻撃のヒットボックスレイヤー")]
        public LayerMask playerPlacementHitBoxLayer;
        [Header("エネミーの設置攻撃レイヤー")]
        public LayerMask enemyPlacementLayer;
        [Header("エネミーの設置攻撃のヒットボックスレイヤー")]
        public LayerMask enemyPlacementHitBoxLayer;
        [Space(20)]
        [Header("地面のレイヤー")]
        public LayerMask groundLayer;

        public static LayerMask PlayerLayer;
        public static LayerMask EnemyLayer;
        public static LayerMask PlayerPlacementLayer;
        public static LayerMask EnemyPlacementLayer;
        public static LayerMask PlayerHitBoxLayer;
        public static LayerMask EnemyHitBoxLayer;
        public static LayerMask PlayerPlacementHitBoxLayer;
        public static LayerMask EnemyPlacementHitBoxLayer;

        [Space(20)]
        [Header("SO　BattleUIPreferences")]
        [SerializeField] BattleUIPreferences battleUIPref;
        [Header("コンボ表示のテキストメッシュ")]
        [SerializeField] TextMeshProUGUI comboText;
        [Header("論理DPS表示のテキストメッシュ")]
        [SerializeField] TextMeshProUGUI logicalDPSText;
        [Header("物理DPS表示のテキストメッシュ")]
        [SerializeField] TextMeshProUGUI physicalDPSText;
        [Header("デバッグ表示のテキストメッシュ")]
        [SerializeField] TextMeshProUGUI debugText;
        [Header("チャージスマッシュ権のアイコン")]
        [SerializeField] Image[] chargeStockIcons;
        [Header("必殺技ゲージ")]
        [SerializeField] Image specialGaugeImage;


        [Space(20)]
        [Header("攻撃判定発生点（原点）オブジェクト")]
        [SerializeField] private Transform attackPoint;

        [Space(20)]
        [SerializeField] private int knockbackTime_Minimal;
        [SerializeField] private int knockbackTime_Short;
        [SerializeField] private int knockbackTime_Medium;
        [SerializeField] private int knockbackTime_Long;
        [SerializeField] private int knockbackTime_Extreme;
        private KnockbackType knockbackType;

        [Space(20)]
        [Header("攻撃ヒット演出")]
        public int baseHitStop = 1;
        public float baseShakeIntensity = 1;
        public int baseShakeDuration = 1;
        public int baseFlashDuration = 1;

        [HideInInspector] public CurrentInput input = new CurrentInput();

        [HideInInspector] public bool isSpecialReserved;


        [Space(20)]
        [Header("1フレームの時間")]
        public float framePerSec = 1.0f / 60.0f;

        [Space(20)]
        [Header("シーン設定")]
        //[ValueDropdown("GetBuildSceneNames")] // Odinでビルドシーン一覧がドロップダウン化
        [SceneObjectsOnly]
        [SerializeField] private string attackStudioSceneName;

        [ShowInInspector] // キャラ登録リスト
        public List<ICharacterMonoBeer> ActiveCharacterList = new();
        [ShowInInspector] // [コライダー] ▶ [キャラBeer]　辞書
        public Dictionary<Collider2D, ICharacterMonoBeer> ColliderToActiveCharacterDict = new();

        public List<BoxCollider2D> StaticWallList = new(); // 床リスト

        public List<TeamType> currentAllTeams = new(); // 現在のシーンに存在するチームの総計

        public int currentTotalFrame;


        void Awake()
        {
            // 1. すでにインスタンスが存在するかチェック
            if (_instance != null && _instance != this)
            {
                // すでに存在する場合は、新しく生まれた方を即座に破棄（重複防止）
                Debug.LogWarning($"{nameof(GameDirector)} が重複したため、新しいインスタンス（ID:{GetInstanceID()}）を破棄しました。既にあるID:{_instance.GetInstanceID()} を優先します。");
                Destroy(gameObject);
                return;
            }

            // 2. インスタンスを確定させ、シーンを跨いでも消えないように設定
            _instance = this;
            DontDestroyOnLoad(gameObject);

            Debug.Log($"{nameof(GameDirector)} を初期化しました。インスタンスID: {GetInstanceID()}");

            PlayerLayer = playerLayer;
            EnemyLayer = enemyLayer;
            PlayerPlacementLayer = playerPlacementLayer;
            EnemyPlacementLayer = enemyPlacementLayer;
            PlayerHitBoxLayer = playerHitBoxLayer;
            EnemyHitBoxLayer = enemyHitBoxLayer;
            PlayerPlacementHitBoxLayer = playerPlacementHitBoxLayer;
            EnemyPlacementHitBoxLayer = enemyPlacementHitBoxLayer;

            playerInput = this.GetComponent<PlayerInput>();
            inputHandler = new InputHandler(_instance, playerInput);
            debugDisplay = new DebugDisplay(debugText);
            battleUI = new BattleUIManager(
                battleUIPref, comboText, logicalDPSText, physicalDPSText, chargeStockIcons, specialGaugeImage);

            // 地形データを淹れる
            EnvironmentBrewer.Brew();

        }


        // CameraSystem の Start 時にこれを呼んでもらう
        public void RegisterCameraSystem(ICameraSystem _cameraSystem)
        {
            MainCameraSystem = _cameraSystem;
        }

        public void ChangeCameraFollowObj(Transform obj)
        {
            MainCameraSystem.SetTarget(obj);
        }

        public void ChangeMainPlayer(ICharacterMonoBeer charaBeer)
        {
            MainPlayer = charaBeer;
            if (MainCameraSystem != null) ChangeCameraFollowObj(charaBeer?.GetMyTransform);
        }



        void Start()
        {
            if (IsCurrentSceneAttackStudio())
            {
                // アタックスタジオのプレビューキャラを生成し直す
                SaveAndRenewalPreviewCharacters();

                // アタックスタジオのキャラ変更UIを起動
                FindFirstObjectByType<TestCharacterSelectorUI>()?.Startup(savedPlayerCharaId, savedEnemyCharaId);
            }
            else
            {
                // Hierarchyの全キャラを検索して登録！
                RegisterAllCharacters();
            }

            BulletPoolManager.Instance.GetLeadyBulletPool(currentAllTeams);


            // 🌟 MainPlayer が未設定（None）の場合、シーン内のプレイヤーを自動検索してバインド！
            if (MainPlayer == null)
            {
                var allCharas = Object.FindObjectsByType<CharacterMonoBeer>(
                    FindObjectsInactive.Exclude, FindObjectsSortMode.None);
                foreach (var c in allCharas)
                {
                    if (c.name.Contains("PlayerPreview"))
                    {
                        MainPlayer = c;
                        Debug.Log($"✨ [MainPlayer自動セット] シーン内の 『{c.name}』 を MainPlayer に自動バインドいたしました！");
                        break;
                    }
                }
            }
        }


        void RegisterAllCharacters()
        {
            var characters = GameObject.FindObjectsByType<CharacterMonoBeer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            foreach (var charaBeer in characters)
            {
                // 新キャラを登録
                charaBeer.Startup();
                ResisterTeamAndBulletDemand(charaBeer);
            }
        }


        void ResisterTeamAndBulletDemand(ICharacterMonoBeer charaBeer)
        {
            // キャラのチームがまだ登録していないチームならチームリストに登録
            var charaData = charaBeer.GetContext.MyCharaData;
            if (charaData == null)
            {
                Debug.LogAssertion($"{charaBeer}: CharacterDataSO がセットされていません。");
                return;
            }

            TeamType team = charaBeer.GetContext.myTeam; // SetControlMode後のチームを使う
            if (!currentAllTeams.Contains(team)) currentAllTeams.Add(team);

            // 必要ならば必要白紙弾丸数を更新
            int demand = charaData.demandTotalBullets;
            if (demand > 0) BulletPoolManager.Instance.BulletCountRequest(team, demand);
        }


        public bool IsCurrentSceneAttackStudio()
        {
            Scene currentScene = SceneManager.GetActiveScene();
            return currentScene.name == attackStudioSceneName;
        }

        /// <summary>
        /// AttackStudioScene の場合、プレビューキャラを削除の上で改めて新規にキャラを生成するよ。
        /// </summary>
        void SaveAndRenewalPreviewCharacters()
        {
            var chara = GameObject.FindObjectsByType<CharacterMonoBeer>(FindObjectsInactive.Exclude, FindObjectsSortMode.InstanceID);
            foreach (var c in chara)
            {
                if (c != null && (c.name.Contains("_PlayerPreview")))
                {
                    savedPlayerCharaId = c.charaData.id; // 実行終了後に元のプレビューキャラへ戻すために ID 保存
                    CharacterMonoBeer newPrefab = charaCatalog.GetCharacterById(c.charaData.id).prefab;
                    currentAttackStudioPlayer
                        = DeleteAndSpawnNewCharacter(c, newPrefab, c.GetMyPosition, c.transform.rotation, isPlayer: true);
                }

                if (c != null && c.name.Contains("_GhostPreview"))
                {
                    savedEnemyCharaId = c.charaData.id; // 実行終了後に元のプレビューキャラへ戻すために ID 保存
                    CharacterMonoBeer newPrefab = charaCatalog.GetCharacterById(c.charaData.id).prefab;
                    currentAttackStudioEnemy
                        = DeleteAndSpawnNewCharacter(c, newPrefab, c.GetMyPosition, c.transform.rotation, isPlayer: false);
                }
            }
        }

        /// <summary>
        /// 現在のキャラを安全にDeleteし、新しいキャラを生成するよ。キャラ属性も変えちゃうから、AttackStudioScene限定の関数だよ。
        /// </summary>
        /// <param name="oldCharacter">現在のキャラクター</param>
        /// <param name="newPrefab">新規生成するキャラクター</param>
        /// <param name="spawnPos">生成ポジション</param>
        /// <param name="spawnRot">回転</param>
        /// <param name="isPlayer">Trueでプレイヤー、Falseでエネミー属性になる</param>
        /// <returns>生成し終えたキャラのInstanceを返す</returns>
        public CharacterMonoBeer DeleteAndSpawnNewCharacter(
            CharacterMonoBeer oldCharacter, CharacterMonoBeer newPrefab, Vector3 spawnPos, Quaternion spawnRot, bool isPlayer)
        {
            // スポーンY座標の確定。（旧キャラの身長の半分下げて、新キャラの身長分上げる）
            float spawnPosY = spawnPos.y - (oldCharacter.GetMyLocalScale().y * 0.5f) + (newPrefab.GetMyLocalScale().y * 1f);
            Vector3 _spawnPos = spawnPos;
            _spawnPos.y = spawnPosY;

            // まずは旧キャラを削除
            oldCharacter.HappyDelete();

            // 新キャラを生成
            var instance = Instantiate(newPrefab, _spawnPos, spawnRot); // 生成
            string nameSuffix = isPlayer ? "" : "(Enemy)"; // 敵側なら名前の最後に (Enemy) をつける
            instance.name = $"{newPrefab.charaData.charaName}{nameSuffix}"; // プレハブインスタンスの名称変更
            
            instance.facingDir = isPlayer ? 1 : -1; // キャラの向き
            instance.Startup(); // MonoBeer 側からディレクターに登録申請 ▶ ディレクターがSetupを呼び初期化　の流れ
            instance.SetControlMode(isPlayer); // True：プレイヤーモード（操作可能）か False：エネミーモード（AI）を適用

            ResisterTeamAndBulletDemand(instance); // チームと必要弾丸数の登録

            Debug.Log($"<color=cyan>✨ [GameDirector] {oldCharacter} を削除し {instance.name} を生成しました。</color>");

            return instance;
        }



        void FixedUpdate()
        {
            if (_instance != this || battleUI == null) return;

            currentTotalFrame++;

            float dt = Time.deltaTime;

            if (hasDebugCharacterChangeRequest)
            {
                DebugCharacterChanger(_ChangeDebugCharaInfo);
            }

            if (isSpecialReserved)
            {
                //specialReservedController.PlaySpecialEnter(ref ctx);
                return;
            }

            PlayAllTickMethod(dt); // キャラの更新
            BulletPoolManager.Instance.TickAllScreenBullets(dt); // バレットの更新
            BattleUILogic(dt); // バトルUIの更新
            ReleaseInput(); // インプットの初期化

            
        }


        private void LateUpdate()
        {
            MainCameraSystem.CameraTick(Time.deltaTime); // カメラの更新
        }


        void PlayAllTickMethod(float dt)
        {
            for (int i = ActiveCharacterList.Count - 1; i >= 0; i--)
            {
                var charaBeer = ActiveCharacterList[i];
                // 🌟 破棄された null オブジェクトを自動掃除するお行儀の良さ！
                if (charaBeer == null || (charaBeer is MonoBehaviour mb && !mb))
                {
                    ActiveCharacterList.RemoveAt(i);
                    continue;
                }

                charaBeer.PlayControllerTickMethod(dt);
            }

        }






        public void RegisterSpecialAttack(IController controller)
        {
            isSpecialReserved = true;
            specialReservedController = controller;
        }




        //void PlacementAttackLogic(float dt) // あとで削除
        //{
        //    for (int i = activePlacons.Count - 1; i >= 0; i--)
        //    {
        //        if (activePlacons[i] != null)
        //        {
        //            activePlacons[i].Tick(dt);
        //        }
        //    }
        //}



        void BattleUILogic(float dt)
        {
            ref CharacterContext ctx = ref MainPlayer.ServeCharacterContext();
            battleUI.UpdateDPSContext(ref ctx);
            battleUI.tick(dt);
        }

        public void AddLogicalDamage(float baseDamage)
        {
            battleUI.AddLogicalDamage(baseDamage);
        }

        public void UpdateDebugDisplay(ref CharacterContext ctx)
        {
            debugDisplay.UpdateDebugDisplay(ref ctx);
        }

        public void UpdateGizmosSelectedDebugDisplay(ref CharacterContext ctx)
        {
            debugDisplay.UpdateGizmosSelectedDebugDisplay(ref ctx);
        }


        //キャラの追加
        public void RegisterCharacter(ICharacterMonoBeer charaBeer, int facingDir)
        {
            if (charaBeer == null || (charaBeer is UnityEngine.Object obj && obj == null)) return;

            if (!ActiveCharacterList.Contains(charaBeer))
            {
                ActiveCharacterList.Add(charaBeer);
                charaBeer.Setup(facingDir);
                Debug.Log($" {this}: ActiveCharacterList に{charaBeer}が登録されました。");

                // プレイヤー操作キャラ（AIではない）ならメインプレイヤーに認定！
                if (!charaBeer.GetContext.isAI)
                {
                    MainPlayer = charaBeer;
                    ChangeMainPlayer(charaBeer);
                }
            }
        }



        public void AddColliderToCharacterDict(Collider2D collider, ICharacterMonoBeer charaBeer)
        {
            Debug.Log($"{this}: ColliderToActiveCharacterDictに{collider.name}:{collider}＆Beer:{charaBeer}を追加します");
            ColliderToActiveCharacterDict.Add(collider, charaBeer);
        }



        public ICharacterMonoBeer GetActiveCharacter(Collider2D collider)
        {
            if (collider == null) return null;
            return ColliderToActiveCharacterDict.TryGetValue(collider, out var target) ? target : null;
        }




        // Destroy
        public void UnregisterCharacter(LayerMask myLayer, ICharacterMonoBeer charaBeer)
        {
            if (charaBeer == null) return;

            if (charaBeer.GetMyCollider is BoxCollider2D boxCol)
            {
                ColliderToActiveCharacterDict.Remove(boxCol);
            }

            if (charaBeer.GetMyHitBox is BoxCollider2D hitBoxCol)
            {
                ColliderToActiveCharacterDict.Remove(hitBoxCol);
            }

            if (charaBeer is ICharacterMonoBeer beer)
            {
                ActiveCharacterList.Remove(beer);
            }
        }




        public void RegisterStaticWall(BoxCollider2D collider)
        {
            StaticWallList.Add(collider);
        }


#if UNITY_EDITOR

        void DebugCharacterChanger(ChangeDebugCharaInfo debugCharacterChangeInfo)
        {
            CharacterMonoBeer oldChar = debugCharacterChangeInfo.oldCharacter;
            GameObject newObj = debugCharacterChangeInfo.newPrefab;

            // 登録解除＆ハッピーデリート✨️
            if (oldChar != null)
            {
                oldChar.HappyDelete();
            }

            bool isPlayer = debugCharacterChangeInfo.isPlayer;
            Vector3 localScale = debugCharacterChangeInfo.oldScale;
            Vector3 spawnPos = debugCharacterChangeInfo.spawnPos;
            Quaternion spawnRot = debugCharacterChangeInfo.spawnRot;

            // Newプレイヤーのプレハブ作成
            var prefab = Instantiate(newObj, spawnPos, spawnRot);

            // Newプレイヤーの MonoBeer を取得し、向きの変更とプレイヤー属性の付与
            var newChar = prefab.GetComponent<CharacterMonoBeer>();
            newChar.SetControlMode(isPlayer);
            RegisterCharacter(newChar,　(int)localScale.x);
            MainPlayer = newChar;

            // プレイヤーの変更の場合は Newプレイヤーキャラ にカメラ追従をセット
            if (isPlayer) ChangeCameraFollowObj(newChar.transform);

            hasDebugCharacterChangeRequest = false; // 🌟 処理完了後にフラグを降ろして連打防止♪
        }

#endif


        public int GetKnockbackDuration(KnockbackTime timeType)
        {
            return timeType switch
            {
                KnockbackTime.Minimal => knockbackTime_Minimal,
                KnockbackTime.Short => knockbackTime_Short,
                KnockbackTime.Medium => knockbackTime_Medium,
                KnockbackTime.Long => knockbackTime_Long,
                KnockbackTime.Extreme => knockbackTime_Extreme,
                _ => 4
            };
        }







        private void ReleaseInput()
        {
            // Updateの最後に実行する。
            if (input.isAttackRelease == true) input.isAttackRelease = false;
            if (input.isSmashRelease == true) input.isSmashRelease = false;
            if (input.isSpecialRelease == true) input.isSpecialRelease = false;
            if (input.isDodgeRelease == true) input.isDodgeRelease = false;
            if (input.isJumpRelease == true) input.isJumpRelease = false;
            if (input.isGuardRelease == true) input.isGuardRelease = false;
            if (input.isFlareRelease == true) input.isFlareRelease = false;
            if (input.isGearRelease == true) input.isGearRelease = false;
            if (input.isAttackDown == true) input.isAttackDown = false;
            if (input.isSmashDown == true) input.isSmashDown = false;
            if (input.isSpecialDown == true) input.isSpecialDown = false;
            if (input.isJumpDown == true) input.isJumpDown = false;
            if (input.isDodgeDown == true) input.isDodgeDown = false;
            if (input.isGuardDown == true) input.isGuardDown = false;
            if (input.isFlareDown == true) input.isFlareDown = false;
            if (input.isGearDown == true) input.isGearDown = false;

        }

#if UNITY_EDITOR

        /// <summary>
        /// デバッグモードのプレイヤーチェンジでのプレイヤー変更と、カメラ追従対象をチェンジしたプレイヤーに更新する
        /// </summary>
        public void SetMainPlayer(CharacterMonoBeer newPlayer)
        {
            this.MainPlayer = newPlayer;


        }

#endif

        // End Of Class
    }

    public class CurrentInput
    {
        public Vector2 moveInput; public Vector2 scopeInput;
        public bool isAttackPress; public bool isAttackDown; public bool isAttackRelease;
        public bool isSmashPress; public bool isSmashDown; public bool isSmashRelease;
        public bool isSpecialPress; public bool isSpecialDown; public bool isSpecialRelease;
        public bool isJumpPress; public bool isJumpDown; public bool isJumpRelease;
        public bool isDodgePress; public bool isDodgeDown; public bool isDodgeRelease;
        public bool isGuardPress; public bool isGuardDown; public bool isGuardRelease;
        public bool isFlarePress; public bool isFlareDown; public bool isFlareRelease;
        public bool isGearPress; public bool isGearDown; public bool isGearRelease;
    }


    // End Of Name Space
}