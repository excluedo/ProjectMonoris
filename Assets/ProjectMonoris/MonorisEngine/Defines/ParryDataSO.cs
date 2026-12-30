using UnityEngine;using Sirenix.OdinInspector;
namespace MonorisEngine.Defines
{
    [CreateAssetMenu(fileName = "NewParry", menuName = "MonorisEngine/ParryData")]
    public class ParryDataSO : ScriptableObject
    {
        public bool canGuardInAir; // 空中パリィを許可するか
        public float guardingHoverMult; // 空中パリィ中の落下速度バイアス

        [SuffixLabel("F")] public int parryStartFrame; // 発生から何フレーム目でパリィ可能か
        [SuffixLabel("F")] public int parryActiveFrames; // パリィ受付フレームの長さ
        [SuffixLabel("F")] public int parryLeanBackFrames; // パリィで何フレーム相手をのけぞらせるか
        [SuffixLabel("F")] public int parrySuccesStopFrames; // パリィ成功で何フレーム止めるか
        [SuffixLabel("F")] public int parryWindDownFrames; // パリィの後隙
        //public bool canCancelWindDownByDodge; // パリィ後隙をドッジキャンセルできるか
        //public bool canCancelWindDownByJump; // パリィ後隙をジャンプキャンセルできるか
        //public bool canCancelWindDownByAttack; // パリィ後隙を攻擊キャンセルできるか

        public TakenDamageReducePref damageTakenMult; // パリィ成功時の被弾バイアス
        public ResourceGainPref resourceGainMult; // パリィ成功時のリソース回復バイアス
        public ResourceReducePref resourceReduceMult; // パリィ成功時に相手から削るリソース減少バイアス
        public StatusAilmentGainPref ailmentGainMult; // パリィ成功時の被状態異常蓄積値バイアス

        public float guardedReduceStaminaGauge; // パリィ成功時のスタミナゲージ減少値
        public Vector2 parrySuccessKnockbackPower; // パリィ成功時のノックバックパワー


        // End Of Class
    }

    // End Of Name Space
}

