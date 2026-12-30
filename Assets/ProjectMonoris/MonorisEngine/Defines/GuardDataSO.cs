using UnityEngine;
using Sirenix.OdinInspector;

namespace MonorisEngine.Defines
{
    [CreateAssetMenu(fileName = "NewGuard", menuName = "MonorisEngine/GuardData")]
    public class GuardDataSO : ScriptableObject
    {
        public float maxGuardGauge; // ガードゲージの最大値
        public bool isRoundGuard; // 全方位ガードか、前方のみガードか
        public bool canGuardInAir; // 空中ガードを許可するか
        public float guardingHoverMult; // 空中ガード中の落下速度バイアス
        public bool canGuardingMove; // ガード中に左右移動できるか
        [Range(0, 100), SuffixLabel("%")] public float guardingMoveSpeedMult; // ガード中の移動速度バイアス

        [SuffixLabel("F")] public int justGuardWindowFrames; // ガード発生から何フレーム目までをジャストガード扱いにするか
        [SuffixLabel("F")] public int justGuardedStunFrames; // ジャストガードで何フレーム相手をスタンさせるか
        [SuffixLabel("F")] public int justGuardSuccesStopFrames; // ジャストガード成功で何フレーム止めるか
        [SuffixLabel("F")] public int guardWindDownFrames; // ガードの後隙
        public bool canCancelWindDownByDodge; // ガード後隙をドッジキャンセルできるか
        public bool canCancelWindDownByJump; // ガード後隙をジャンプキャンセルできるか

        public ResourceGainPref resourceGainMult; // ジャスガ成功時の被弾バイアス
        public ResourceReducePref resourceReduceMult; // ジャスガ成功時のリソース回復バイアス
        public TakenDamageReducePref damageTakenMult; // ジャスガ成功時に相手から削るリソース減少バイアス
        public StatusAilmentGainPref ailmentGainMult; // ジャスガ成功時の被状態異常蓄積値バイアス

        public Vector2 justGuardKnockbackPower; // ジャストガードのノックバックパワー

        public float guardedReduceStaminaGauge; // ガード時のスタミナゲージ減少値
        public float guardedReduceBreakGauge; // ガード時のブレイクゲージ減少値
        public int guardBreakStunFrames; // ガードクラッシュして無防備（Dizzy）になるフレーム数

        public bool canGuardingGaugeGain; // ガード中にガードゲージを回復するかどうか
        public float guardGaugeGainPerFrame; // １フレームのガードゲージ回復量
        public bool canGuardingStaminaGain; // ガード中にスタミナを回復するかどうか
        [Range(0, 100), SuffixLabel("%")] public float guardingStaminaGainMult; // ガード中のスタミナ回復倍率
        public bool canGuardingBreakGaugeGain; // ガード中にブレイクゲージを回復するかどうか
        [Range(0, 100), SuffixLabel("%")] public float guardingBreakGaugeGainMult; // ガード中のブレイクゲージ回復倍率


        // End Of Class
    }

    // End Of Name Space
}