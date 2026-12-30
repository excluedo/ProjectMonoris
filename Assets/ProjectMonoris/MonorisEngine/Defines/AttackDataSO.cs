using UnityEngine;using UnityEngine.Timeline;using System.Collections.Generic;
using Sirenix.OdinInspector;
using MonorisEngine.MonoBeer;


namespace MonorisEngine.Defines
{
    [CreateAssetMenu(fileName = "NewAttack", menuName = "MonorisEngine/AttackData")]
    public class AttackDataSO : ScriptableObject
    {
        [Header("⚔️ この技を所持するキャラクター")]
        public CharacterMonoBeer ownerCharacter;

        public TimelineAsset timeline演出;

        public string attackName;

        [Header("攻擊中の被ダメ軽減倍率")]
        public TakenDamageReducePref TakenDamageReduceMult;

        [Header("空中攻撃ならばチェック（プレビューに反映される）")]
        public bool isAerialAttack;
        [Space(10)]
        public bool enableGroundImpact = false; // 着地と共に技を出すかどうか
        public AttackDataSO groundImpact; // 着地と同時に出す技
        public bool enableGroundBounce = false; // 敵が地面に激突したらバウンドして浮き上がるかどうか
        public float bounceUpwardForce; // バウンドの強さ

        //[HideInInspector]
        //public AttackSetting attackSetting;
        [ReadOnly]
        public int cancelableFrame;
        [ReadOnly]
        public float totalDamage;
        [ReadOnly]
        public float DPS;
        [ReadOnly]
        public float totalGaugeGain;

        [HideInInspector]
        public int hitStartFrame;

        public bool isParry; // パリィ技かどうか
        public ParryDataSO parryData;

        public bool canLauncherChase = false;
        public float chaseForce;

        [Header("AIの攻擊選定用パラメータ")]
        public bool isAntiAirAttack; // 対空攻擊かどうか（AIの攻擊選定用）

        public bool isSpecialAttack; // 必殺技なのかどうか
        public int requiredGauge; // 必殺技なら、必要な所要ゲージ量

        [Space(10)]
        public bool canPassThroughEnemies = false; // この技は敵をすり抜けるか
        public int passThroughStartFrame;
        public int passThroughEndFrame;

        public bool hasSuperArmor;
        public bool hasHyperArmor;
        public int armorStartFrame;
        public int armorEndFrame;
        public bool hasSuperArmorBreak;
        public bool hasHyperArmorBreak;

        public bool enableInvincibility;
        public int invStartFrame;
        public int invEndFrame;

        public List<ComboDerivation> derivations = new List<ComboDerivation>();

        public EffectiveReach reach;
        public int coolDownTime;
    }

    public enum InputDirectionCondition { Neutral, Forward, Back, High, Low }


    [System.Serializable]
    public struct ComboDerivation
    {
        public ReservedAction reserveType;
        public InputDirectionCondition directionCondition;
        public AttackDataSO nextAttack;
    }

}


