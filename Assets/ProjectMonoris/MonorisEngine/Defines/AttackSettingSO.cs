using UnityEngine;using System.Collections.Generic;using Sirenix.OdinInspector;


namespace MonorisEngine.Defines
{
    public enum ThisClipAttribute
    {
        StepAction,  // 下記2つではない状態
        AttackStart, // 攻撃ステップ開始
        HitDuration, // 攻撃判定がアクティブなフレーム
        AttackEnd,   // 攻撃ステップ終了 
        ComboReception, // コンボ受付期間
        FollowThrough, // フォロースルー（後隙）

    }


    [CreateAssetMenu(fileName = "AttackSetting", menuName = "MonorisEngine/AttackSetting")]
    [System.Serializable]
    public class AttackSettingSO : ScriptableObject
    {
        // リソースリカバリ／ダメージの設定
        public ResourceGainPref resourceGainMult;
        public ResourceReducePref resourceReduceMult;
        public StatusAilmentGainPref statusAilmentGainMult;

        private void SetShortSwordHitBox()
        {
            HitboxArr hitbox;
            hitbox.hitboxType = HitboxType.Circle;
            hitbox.offset = new Vector2(0.5f, 0f);
            hitbox.hitboxSize = new Vector2(1.2f, 0.0f);
            hitbox.angle = 0;

            hitboxList.Add(hitbox);
        }

        private void SetLongSwordHitBox()
        {
            HitboxArr hitbox;
            hitbox.hitboxType = HitboxType.Circle;
            hitbox.offset = new Vector2(0.5f, 0f);
            hitbox.hitboxSize = new Vector2(1.7f, 0.0f);
            hitbox.angle = 0;

            hitboxList.Add(hitbox);
        }
        private void SetBoxTypeOfHitBox()
        {
            HitboxArr hitbox;
            hitbox.hitboxType = HitboxType.Box;
            hitbox.offset = new Vector2(1.0f, 0.0f);
            hitbox.hitboxSize = new Vector2(1.8f, 1.8f);
            hitbox.angle = 0;

            hitboxList.Add(hitbox);
        }


        // 該当クリップの設定特性
        [Space(10)]
        public ThisClipAttribute attribute;
        // Odinで利用
        [SerializeField, HideInInspector] private bool isStepAction;
        [SerializeField, HideInInspector] private bool isAttackStart;
        [SerializeField, HideInInspector] private bool isHitDuration;
        [SerializeField, HideInInspector] private bool isAttackEnd;
        [SerializeField, HideInInspector] private bool isFollowThrough;
        [SerializeField, HideInInspector] private bool canMoving;
        [SerializeField, HideInInspector] private bool applyAerialSnap;


        [Header("判定設定")]
        bool visible = false;
        [ReadOnly] public int hitStartFrame;
        [ReadOnly] public int hitDuration;
        [ReadOnly] public int StepFrames;
        [ReadOnly] public int TotalClipFrames;

        [Header("プレハブ射出")]
        public bool isShadingPrefab;
        public PrefabShadeSetting[] prefabShadeSettings;

        [Space(10)]
        public List<HitboxArr> hitboxList = new List<HitboxArr>();
        //public bool isFollowingCharacter;

        [Space(10)]
        public float damage = 1.0f;
        public float specialGaugeGain = 1f;

        [Header("物理・ノックバック設定")]
        public float knockbackForce;
        public float upwardForce;
        public bool disableAerialFreeze; // true でエアリアル滞空なしに吹っ飛ばす

        public KnockbackType knockbackType;
        public KnockbackTime knockbackTime;

        [Header("=== 空中コンボ &amp; スナップ設定 ===")]
        public bool enableAerialSnap;
        [Tooltip("0なら無効。正の値ならヒット時にアタックポイントへキュッと引き寄せる力")]
        [Range(0.0f, 100.0f)] public float inwardPullForce = 50f;
        [Tooltip("0なら無効。ヒット時にアタックポイントへ高度をキュッと引き寄せる力")]
        [Range(0.0f, 100.0f)] public float aerialYSnapAmount = 50f;
        [Tooltip("上記２つのアタックポイント（吸着位置）からのオフセット座標")] 
        public Vector2 aerialSnapPivotOffset;

        [Header("特殊ヒット挙動")]
        public bool enableDyson = false; // この判定は敵を引き寄せるか
        public float dysonForce_X = 0.5f; // 吸引力
        public float dysonForce_Y = 0.0f; // 吸引力
        public Vector2 dysonPivotOffset = Vector2.zero;
        public bool isMikiri = false; // ミキリ状態か
        public bool canParry = true; // パリィで防げる攻擊か
        public bool canDestroyBullet = true; // 銃弾を破壊できるか

        [Header("移動制御")]
        [Range(-30.0f, 30.0f)] public float moveDistance;
        [Range(-30.0f, 30.0f)] public float moveForce_Y;
        [Range(-1.0f, 1.0f)] public float moveR;
        public bool stopInputMultiple = false; // スティック入力による移動量補正

        [Range(0, 100)] public int verticalMovePercentage = 100;
        [Range(0, 100)] public int horizontalMovePercentage = 100;


        [Header("リピート設定")]
        public bool enableRepeat;
        public int repeatCount = 1;
        public bool isLinearContinuousMove;

        [Header("向き反転")]
        public bool directionChange;

        [Header("オリジナル動作倍率を適用")]
        public bool originalMovingMult;
        public float weakMovingMult = 0.6f;
        public float normalMovingMult = 1.0f;
        public float strongMovingMult = 1.2f;


        private void OnValidate()
        {
            // attribute　の現在の状態に応じて、裏の　bool　変数たちを全置換
            isStepAction = (attribute == ThisClipAttribute.StepAction);
            isAttackStart = (attribute == ThisClipAttribute.AttackStart);
            isHitDuration = (attribute == ThisClipAttribute.HitDuration);
            isAttackEnd = (attribute == ThisClipAttribute.AttackEnd);
            isFollowThrough = (attribute == ThisClipAttribute.FollowThrough);
            canMoving = (attribute != ThisClipAttribute.HitDuration && attribute != ThisClipAttribute.AttackEnd);
            applyAerialSnap = (inwardPullForce != 0 || aerialYSnapAmount != 0);
        }


        // End Of Class
    }

    // End Of Name Space
}

