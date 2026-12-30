using UnityEngine;using Sirenix.OdinInspector;
namespace MonorisEngine.Defines
{
    [CreateAssetMenu(fileName = "NewAI_Behavior", menuName = "MonorisEngine/AI_Behavior")]
    public class AIBehaviorSO : ScriptableObject
    {
        [Header("エネミーAI設定")]
        public AIPhaseData[] enemyPhases;

        // End Of Class
    }



    [System.Serializable]
    public struct EnemyAISetting
    {
        public bool canFlying; // 重力無視（空飛ぶ敵）

        [Header("怒りゲージがたまる条件")]
        public AngryTrigger[] angryTrigger;

        [Header("平時の移動ルーティン")]
        public AmbientMoveRoutine[] ambientMoveRoutines;

        [Header("ターゲット発見時のアクションルーティン")]
        public FoundedActionRoutine[] foundedActionRoutines;



        [Header("索敵")]
        public int foundShockDur; // 見つけたときの硬直フレーム数
        public SenseType senseType; // 索敵能力
        /// <summary>
        /// 視野角。Cosθの値（内積結果）1▶0° 0.866▶30° 0.707▶45° 0.5▶60° 0.0▶90° -1▶180°
        /// </summary>
        public float viewAngle; // 視野角。Cosθ
        public float viewAngleLerp; // ターゲットを視線で追う早さ
        public float detectionRange; // プレイヤーを見つける距離
        public float nearDistance; // プレイヤーが近いと感じる距離
        public float aggressiveRange; // 攻撃をしかける距離
        public int searchDuration; // 見つけた後に見失っても追いかけてくるフレーム数
        public int lingeringDuration; // 見つけられなくてくやしいフレーム数

        [Header("床検知")]
        public int cliffDetectionTime; // 自分の速度×このフレーム÷60進んだ先に床があるかどうかをいつも検知する
        public float cliffFoundBrakeMult; // 目の前が崖だと気づいたときにかける急ブレーキ。速度×この値

        [Header("敵のつよさ")]
        [ShowInInspector]
        public EnemyRank enemyRank;

        [Header("スタミナ・バイタル")]
        public float idleStaminaThreshold; // 休憩しちゃうしきい値
        public float energishStaminaThreshold; // 休憩モードをやめるしきい値

    }

    [System.Serializable]
    public struct AIPhaseData
    {
        public float hpThreshold; // このHP以下で移行（ボスならゲージ単位）
        public int PhaseTransitionTime; // フェーズ移行モーションの総フレーム
        public EnemyAISetting aiSetting; // このフェーズの性格
        //public TimelineAsset transitionTimeline; // 「がんばるぞー！」演出
    }

    // End Of Name Space
}