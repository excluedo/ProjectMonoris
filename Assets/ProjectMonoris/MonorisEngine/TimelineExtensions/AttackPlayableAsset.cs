using Sirenix.OdinInspector;using System.Collections.Generic;using UnityEngine;
using UnityEngine.Playables;
using MonorisEngine.Defines;


namespace MonorisEngine.TimelineExtensions
{
    //public enum ThisClipAttribute
    //{
    //    StepAction,  // 下記2つではない状態
    //    AttackStart, // 攻撃ステップ開始
    //    HitDuration, // 攻撃判定がアクティブなフレーム
    //    AttackEnd,   // 攻撃ステップ終了 
    //    FollowThrough, // フォロースルー（後隙）

    //}

    // ==========================================
    // 📜 2. PlayableAsset（タイムライン上の「クリップ（バー）」の実体）
    // ==========================================
    [System.Serializable]
    public class AttackPlayableAsset : PlayableAsset
    {

        [Header("--- このクリップが担当する配列のインデックス ---")]
        public int settingIndex = 0;
        public string stepName; // ステップ名
        public int totalClipFrames; // クリップのフレーム数

        // 【インスペクター露出】アタックデータの残りの値もインスペクタでポチポチ設定しましょう
        [Space(20)]
        [InlineEditor]
        public AttackDataSO targetAttackData; // 技の設計図

        // AttackSettingは分離しました。こちらもポチポチ設定しましょう
        [Space(20)]
        [InlineEditor]
        public AttackSettingSO targetAttackSetting;
        

        // クリップが生成された瞬間、AttackPlayableBehaviour　を実体化して変数をコピーするUnityの儀式
        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            // プレイアブルをビルド
            var playable = ScriptPlayable<AttackPlayableBehaviour>.Create(graph);
            var behaviour = playable.GetBehaviour();

            // 自分自身の参照をアタッチ！
            behaviour.parentAsset = this;

            // 攻擊データSOの参照を取得
            behaviour.targetAttackData = this.targetAttackData;
            behaviour.targetAttackSetting = this.targetAttackSetting;
            behaviour.settingIndex = this.settingIndex;

            return playable;
        }


        // 自動同期
        private void OnValidate()
        {
            // attribute　の現在の状態に応じて、裏の　bool　変数たちを全置換
            //isStepAction = (attribute == ThisClipAttribute.StepAction);
            //isAttackStart = (attribute == ThisClipAttribute.AttackStart);
            //isHitDuration = (attribute == ThisClipAttribute.HitDuration);
            //isAttackEnd = (attribute == ThisClipAttribute.AttackEnd);
            //isFollowThrough = (attribute == ThisClipAttribute.FollowThrough);

#if UNITY_EDITOR
            // クリップの値の変更を画面に反映
            UnityEditor.Timeline.TimelineEditor.Refresh(UnityEditor.Timeline.RefreshReason.ContentsModified);
#endif
        }


        // End Of Class
    }

    // End Of Name Space
}
