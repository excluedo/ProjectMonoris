using UnityEngine;
namespace MonorisEngine.Defines{
    [CreateAssetMenu(fileName = "NewStatFormula", menuName = "MonorisEngine/Stat Formula")]
    public class StatFormulaSO : ScriptableObject
    {
        [Header("--- ⚔️ ダメージ計算 係数 ---")]
        [SerializeField] private float atkWeight = 1.0f; // 攻撃力全体の倍率
        [SerializeField] private float defCutRatio = 0.5f; // DEF+VITがダメージを減らす効率
        [SerializeField] private int minDamage = 1; // 最低保証ダメージ
        [SerializeField] private float StrToDamageRatio = 0.5f; // STR 1につき攻撃力がいくつ増えるか
        [SerializeField] private int StrToDoubleDamage = 50; // STRがいくつで攻撃力が２倍になるか
        [SerializeField] private float DexToShootDamageRatio = 0.2f; // DEX 1につき射撃力がいくつ増えるか
        [SerializeField] private int DexToDoubleDamage = 50; // Dexがいくつで攻撃力が２倍になるか

        [Header("--- 🎯 クリティカル計算 係数 ---")]
        [SerializeField] private float baseCritRate = 5.0f; // 基礎クリティカル率 (%)
        [SerializeField] private float lukToCritRatio = 0.2f; // LUK 1につき何%増えるか

        [Header("--- 🏃 移動速度計算 係数 ---")]
        [SerializeField] private float baseWalkSpeed = 4.0f; // 基礎歩行速度
        [SerializeField] private float agiToSpeedRatio = 0.05f;// AGI 1につき増える速度

        // --------------------------------------------------
        // ✨ 実ダメージ計算
        // --------------------------------------------------
        public int CalculateFinalDamage(int atkPow, int skillAtk, int targetDef, int targetVit)
        {
            float totalAtk = atkPow * skillAtk * atkWeight;
            float totalDef = (targetDef + targetVit) * defCutRatio;

            int finalDamage = Mathf.RoundToInt(totalAtk - totalDef);
            return Mathf.Max(minDamage, finalDamage);
        }

        public int CalculateShootingAtkPow(int charaDex, int gunAtk, int bulletAtk)
        {
            return Mathf.RoundToInt(
                (charaDex * DexToShootDamageRatio) 
                + gunAtk + bulletAtk 
                + ((gunAtk + bulletAtk) * charaDex / DexToDoubleDamage));
        }

        public int CalculateAtkPow(int charaStr, int armAtk)
        {
            return Mathf.RoundToInt((charaStr * StrToDamageRatio)
                + armAtk
                + (armAtk * charaStr / StrToDoubleDamage));
        }

        // --------------------------------------------------
        // ✨ クリティカル率計算 (%)
        // --------------------------------------------------
        public float CalculateCritRate(int luk, float weaponCritBonus, float equipCritBonus)
        {
            float total = baseCritRate + (luk * lukToCritRatio) + weaponCritBonus + equipCritBonus;
            return Mathf.Clamp(total, 0f, 100f); // 0〜100%に収める
        }

        // --------------------------------------------------
        // ✨ 実・歩行速度計算
        // --------------------------------------------------
        public float CalculateMoveSpeed(int agi, float equipSpeedMultiplier, float envSpeedMultiplier)
        {
            float speed = baseWalkSpeed + (agi * agiToSpeedRatio);

            // 装備補正や環境値（沼地で0.5倍など）を掛け算！
            return speed * equipSpeedMultiplier * envSpeedMultiplier;
        }


        // End Of Class
    }

    // End Of Name Space
}