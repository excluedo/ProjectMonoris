using UnityEngine;using System.Collections.Generic;using CharacterController = MonorisEngine.Controllers.CharacterController;
using MonorisEngine.Directors;
using MonorisEngine.Core;
using MonorisEngine.Defines;
using MonorisEngine.UI;



namespace MonorisEngine.MonoBeer
{

    public class CharacterMonoBeer : MonoBehaviour, ICharacterMonoBeer
    {
        [Header("キャラクターデータSO")]
        public CharacterDataSO charaData;

        [Header("キャラクター総合ステータスSO")]
        public CharacterStatsSO charaStats;

        [Header("AIのふるまい（AIBehavior）SO オブジェクト")]
        public AIBehaviorSO aiBehavior;

        [Header("キャラクターのスプライト")]
        [SerializeField] SpriteRenderer sprite;

        [Header("キャラクターのCharacterHealth")]
        [SerializeField] IHealth health;

        [Header("キャラクターのコライダー（衝突判定）")]
        [SerializeField] Collider2D myCollider;

        [Header("自分の当たり判定（攻撃を受ける）コライダー")]
        [SerializeField] Collider2D myHitBox;

        [Header("攻撃設定")]
        [SerializeField] AttackSet myAttackSet;

        [Header("攻撃判定の中点となるオブジェクト")]
        [SerializeField] Transform attackPoint;

        [Header("腕の回転軸となるHandPivot")]
        [SerializeField] Transform handPivot;

        [Header("自分のレイヤー")]
        [SerializeField] LayerMask myLayer;

        [Header("空中にいるときの自分のレイヤー")]
        [SerializeField] LayerMask myFlyingLayer;

        [Header("エアリアル被弾中の自分のレイヤー")]
        [SerializeField] LayerMask myLaunchingLayer;

        [Header("無敵時の自分のレイヤー")]
        [SerializeField] LayerMask myInvincibleLayer;

        [Header("敵のレイヤー")]
        [SerializeField] LayerMask enemyLayer;

        [Header("空中にいるときの敵のレイヤー")]
        [SerializeField] LayerMask enemyFlyingLayer;

        [Header("無敵時の敵のレイヤー")]
        [SerializeField] LayerMask enemyInvincibleLayer;

        [Header("エアリアル被弾中の敵のレイヤー")]
        [SerializeField] LayerMask enemyLaunchingLayer;

        [Header("自分の設置攻撃プレハブのレイヤー")]
        [SerializeField] LayerMask myPlacementLayer;

        [Header("敵の設置攻撃プレハブのレイヤー")]
        [SerializeField] LayerMask enemyPlacementLayer;

        [Space(20)]
        [Header("自分のRigidbody2D")]
        [SerializeField] Rigidbody2D rb;

        [Space(20)]
        [Header("接地判定の設定")]
        [SerializeField] LayerMask groundLayer;

        [Space(20)]
        [Header("アタックデータ用タイムライン")]
        [SerializeField] UnityEngine.Playables.PlayableDirector playableDirector;

        [Header("生まれたときの向き（-1で◀　１で▶")]
        public int facingDir { get; set; }

        [Space(20)]
        [Header("敵のみ：ターゲットを発見したときの！マークプレハブ")]
        [SerializeField] GameObject exclamationMark;


        CharacterContext ctx = new();
        Color originalColor;


        public void Startup()
        {
            Debug.Log($"{gameObject} が生まれました。");
            GameDirector.Instance.RegisterCharacter(this, facingDir);
        }


        public void Setup(int facingDir)
        {
            MyBeerData FlostyColdBeer = new MyBeerData
            {

                myLayer = this.myLayer,
                myFlyingLayer = this.myFlyingLayer,
                myLaunchingLayer = this.myLaunchingLayer,
                myInvincibleLayer = this.myInvincibleLayer,
                myPlacementLayer = this.myPlacementLayer,

                enemyLayer = this.enemyLayer,
                enemyFlyingLayer = this.enemyFlyingLayer,
                enemyLaunchingLayer = this.enemyLaunchingLayer,
                enemyInvincibleLayer = this.enemyInvincibleLayer,
                enemyPlacementLayer = this.enemyPlacementLayer,

                groundLayer = this.groundLayer,

                direction = facingDir,
            };

            bool isEnemy = myLayer == GameDirector.Instance.enemyLayer;

            // 必要情報を詰め込む
            ctx.Systems.myBeer = this;
            ctx.PlayableDirector = playableDirector;
            ctx.isAI = charaData.isAI; // AIフラグは最初だけCharaDataから取得
            ctx.myTeam = charaData.team; // 自チーム名は最初だけCharaDataから取得
            ctx.targetTeams = charaData.targetTeams; // 対抗チーム名は最初だけCharaDataから取得
            ctx.physics.position = GetMyPosition; // ワールドポジション
            ctx.physics.localScale = GetMyLocalScale(); // ローカルスケール
            ctx.physics.myAABB = myCollider.bounds; // AABB
            originalColor = sprite.color; // オリジナルカラーを保存

            if (myLayer != GameDirector.Instance.playerLayer) ctx.isAI = true;

            // キャラクターコンテキストを生成＆初期化
            CreateSystems.InitializeCharacterContext(ref ctx, FlostyColdBeer, isEnemy);

            // キャラクタークラス群を生成
            CreateSystems.CreateCharacterSystems(ref ctx);

            // Hand部位装備クラスを生成
            CreateSystems.CreateEquipmentSystems(this.transform, ref ctx);

            // 向き
            if (facingDir == -1) this.transform.localScale = new Vector3(-1, 1, 1);
            else this.transform.localScale = new Vector3(1, 1, 1);

            // マップおよびActiveCharacterList（Sumo用）へバチコン追加
            if (GameDirector.Instance != null)
            {
                if (myHitBox != null)
                {
                    // HurtBox を登録
                    GameDirector.Instance.AddColliderToCharacterDict(myHitBox, this);
                }
                else
                {
                    Debug.LogError($"{this}: myHitBox オブジェクトが割り当てられていません。 無敵キャラとしてキャラクターを生成します。");
                }

                if (myCollider != null)
                {
                    // 本体のコライダーも登録
                    GameDirector.Instance.AddColliderToCharacterDict(myCollider, this);
                }
                else
                {
                    Debug.LogError($"{this}: myCollider オブジェクトが割り当てられていません。 当たり判定の無いキャラを生成します。");
                }
            }

        }

        // プロパティ
        public ref CharacterContext GetContext => ref ctx;
        public IController GetController => ctx.Systems.Controller;
        public CharacterDataSO GetMyCharaData => charaData;
        public CharacterStatsSO GetMyStats => charaStats;
        public AIBehaviorSO GetMyAIBehavior => aiBehavior;
        public Transform GetMyTransform => this.transform;
        public BoxCollider2D GetMyCollider => (BoxCollider2D)myCollider;
        public BoxCollider2D GetMyHitBox => (BoxCollider2D)myHitBox;
        public Rigidbody2D GetMyRigidBody => rb;
        public SpriteRenderer GetMySpriteRenderer => sprite;
        public Color GetMyOriginalColor => originalColor;
        public Transform GetMyAttackPoint => attackPoint;
        public Transform GetMyHandPivot => handPivot;
        public AttackSet GetMyAttackSet => myAttackSet;
        public Vector2 GetMyPosition => this.transform.position;


        public void PlayControllerTickMethod(float dt)
        {
            ctx.deltaTime = dt;
            var controller = ctx.Systems.Controller;

            // コントローラーが未生成なら、即座に構築！
            if (controller == null)
            {
                Setup(facingDir);
            }

            if (controller != null)
            {
                controller.Tick(ref ctx);
            }
        }





        public void ShadingPrefab(GameObject _prefab, Vector2 position, int facingDir)
        {
            var prefab = Instantiate(_prefab, position, Quaternion.identity);
            GameDirector.Instance.RegisterCharacter
                (prefab.GetComponent<CharacterMonoBeer>(), facingDir);
        }


        public void CreateExclamationMark(Vector2 position, int facingDir)
        {
            if (exclamationMark == null) return;

            // [!] マークプレハブを生成
            Instantiate(exclamationMark, position, Quaternion.identity);

            //// もしCharacterMonoBeerがついている場合のみ、ディレクターに登録する
            //if (beer != null)
            //    GameDirector.Instance.RegisterCharacter
            //    (beer.GetComponent<CharacterMonoBeer>(), myPlacementLayer, facingDir);
        }




        public void ChangeMyLocalScale(Vector3 yourScale)
        {
            this.transform.localScale = yourScale;
        }

        public void ChangeDirection()
        {
            var scale = ctx.physics.localScale;
            ctx.physics.localScale = new Vector3(-scale.x, scale.y, scale.z);
            ChangeMyLocalScale(new Vector3(-scale.x, scale.y, scale.z));
        }


        public Vector3 GetMyLocalScale()
        {
            return this.transform.localScale;
        }


        public void SetMyMass(float yourMass)
        {
            rb.mass = yourMass;
        }


        public float GetMyMass()
        {
            return rb.mass;
        }


        public void ChangeMyLayer(LayerMask layer)
        {
            int layerIndex = (int)Mathf.Log(layer.value, 2);

            if (layerIndex >= 0 && layerIndex <= 31)
            {
                if (gameObject.layer != layerIndex) gameObject.layer = layerIndex;
            }
           
        }


        /// <summary>
        /// 現在座標から指定量キャラを移動させる。
        /// </summary>
        /// <param name="velocity">移動量</param>
        public void ChangeMyPosition(Vector2 amount)
        {
            // Rigidbody2Dを通じてモニターフレームレートに応じた描画を行ってもらう
            rb.MovePosition(rb.position + amount);
        }

        public void ChangeMyPosition(Vector3 amount)
        {
            ChangeMyPosition((Vector2)amount);
        }



        /// <summary>
        /// キャラを指定座標に飛ばす。
        /// </summary>
        /// <param name="position">ワールド座標</param>
        public void ChangeMyWorldPosition(Vector2 position)
        {
            this.transform.position = (Vector3)position;
        }


        public ref CharacterContext ServeCharacterContext()
        {
            return ref ctx;
        }


        /// <summary>
        /// 不要なキャラはハッピーデリートしちゃいましょう☆♡💀凸
        /// </summary>
        public void HappyDelete()
        {
            GameDirector.Instance.UnregisterCharacter(myLayer, this);
            ctx.Systems.Broadcaster.BroadcastHappyDelete(ref ctx);
            Destroy(gameObject);
        }


        void OnDrawGizmos()
        {
            // 再生中
            if (Application.isPlaying)
            {
                // 再生中は専用（いつも）のギズモ表示！
                ctx.Systems.GizmoDrawer.DrawAttackGizmos(ref ctx);
                ctx.Systems.Moving.DrawVelocityGizmos(ref ctx);
                ctx.Systems.Caster.DrawFuturePath(ref ctx);

                if (ctx.isAI && ctx.AISystems.EnemyAI != null)
                {
                    ctx.AISystems.EnemyAI.DrawViewGismo(ref ctx);
                }
            }
            else
            {
#if UNITY_EDITOR
                // 非再生時はTimelineのゴースト表示に利用！
                DrawTimelineEditModeGizmos();
#endif
            }
        }


        public bool IsInitialized => ctx.Systems.Controller != null;


#if UNITY_EDITOR

        // ====================================================================
        // 🔮 タイムライン・ゴーストアクションシミュレーター（EditMode完全同期）
        // ====================================================================
        private void DrawTimelineEditModeGizmos()
        {

            TimelineGhostActionSimulator _timelineGhost = new TimelineGhostActionSimulator();

            _timelineGhost.DrawTimelineEditModeGizmos(this, playableDirector);

        }


        // Sceneビューでクリック選択された時だけ、頭上にデバッグホログラムを投影
        private void OnDrawGizmosSelected()
        {
            // まだコントローラが立ち上がっていなければリターン
            if (ctx.Systems.Controller == null) return;

            if (!ctx.isAI) return; // プレイヤーだったら描画しない

            GameDirector.Instance.UpdateGizmosSelectedDebugDisplay(ref ctx);

        }


        public void SetControlMode(bool isPlayerControl)
        {
            if (ctx.Systems.Controller != null)
            {
                ref CharacterContext ctx = ref GetContext;

                ctx.isAI = !isPlayerControl; // AI フラグ更新
                ctx.myTeam = isPlayerControl ? TeamType.Player : TeamType.Enemy; // チーム設定
                ctx.targetTeams = isPlayerControl ?
                    new TeamType[] { TeamType.Enemy } : new TeamType[] { TeamType.Player };


                // 攻撃対象の更新
                ctx.Systems.Attack.ChangeMyTargetLayer(isPlayerControl, gameObjectName: this.gameObject.name);

                if (!isPlayerControl && ctx.AISystems.EnemyAI == null)
                {
                    if (aiBehavior == null)
                    {
                        Debug.LogWarning($"{ctx.myName}: CharacterMonoBeer: AIBehaviorが未設定の為、キャラを棒立ち状態にします");
                    }
                    else
                    {
                        // 敵側になったときに enemyAI が無ければ生成しておく
                        CreateSystems.CreateAISystems(ref ctx);
                    }
                }
            }

            ChangePersonality(isPlayerControl);

            Debug.Log($"<color=pink>✨ [SetControlMode] {gameObject.name} を {(isPlayerControl ? "Player操作" : "AI操作")}" +
                $" にバチコン！と切り替えましたわっ！");
        }


        // AI思考のON/OFF（OFFでサンドバッグ化）
        public void SetAIControlEnabled(bool isAiCurrentlyEnabled)
        {
            ctx.Systems.Controller.isAIControl = isAiCurrentlyEnabled;

            if (!isAiCurrentlyEnabled)
            {
                ctx.Systems.Moving.PushVelocityRequest(ref ctx, 0, 0, VelocityMode.Set);
            }
        }


        // AttackStudioSceneに配備するキャラをPlayer・Enemyに性転換（語弊）する夢のメソッド♤♡
        public void ChangePersonality(bool isPlayer)
        {
            string myLayerName = isPlayer ? "Player" : "Enemy";
            string enemyLayerName = isPlayer ? "Enemy" : "Player";

            int myLayerIdx = LayerMask.NameToLayer(myLayerName);
            int enemyLayerIdx = LayerMask.NameToLayer(enemyLayerName);

            // 本体のLayerとBitMaskをセット
            this.gameObject.layer = myLayerIdx;
            this.myLayer = 1 << myLayerIdx;
            this.enemyLayer = 1 << enemyLayerIdx;

            // 子オブジェクト myHitBox のLayerも直球セット
            if (myHitBox != null)
            {
                string hitBoxLayerName = isPlayer ? "PlayerHitBox" : "EnemyHitBox";
                int hitBoxIdx = LayerMask.NameToLayer(hitBoxLayerName);

                if (hitBoxIdx >= 0 && hitBoxIdx <= 31)
                {
                    myHitBox.gameObject.layer = hitBoxIdx;
                }
                else
                {
                    Debug.LogWarning($"⚠️ レイヤー名 '{hitBoxLayerName}' がUnityの Tags and Layers に登録されていません！");
                }

            }

            SetupSubLayers(isPlayer);

        }


        void SetupSubLayers(bool isPlayer)
        {
            string p = isPlayer ? "Player" : "Enemy";
            string e = isPlayer ? "Enemy" : "Player";

            myFlyingLayer = 1 << LayerMask.NameToLayer($"{p}Flying");
            myLaunchingLayer = 1 << LayerMask.NameToLayer($"{p}rLaunching");
            myInvincibleLayer = 1 << LayerMask.NameToLayer($"{p}Invincible");
            enemyFlyingLayer = 1 << LayerMask.NameToLayer($"{e}Flying");
            enemyInvincibleLayer = 1 << LayerMask.NameToLayer($"{e}Invincible");
            enemyLaunchingLayer = 1 << LayerMask.NameToLayer($"{e}Launching");
            myPlacementLayer = 1 << LayerMask.NameToLayer($"{p}Placement");
            enemyPlacementLayer = 1 << LayerMask.NameToLayer($"{e}Placement");
        }

#endif

        // End Of Class
    }

    // End Of Name Space
}
