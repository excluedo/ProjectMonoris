using System.Collections.Generic;using UnityEngine;using UnityEngine.Playables;
using UnityEngine.Timeline;
using MonorisEngine.MonoBeer;
using MonorisEngine.Defines;


namespace MonorisEngine.TimelineExtensions
{

    // ==========================================
    // 🧱 1. PlayableBehaviour（毎フレームの実行ロジック）
    // ==========================================
    public class AttackPlayableBehaviour : PlayableBehaviour
    {
        // 親アセットへの直接参照を保持
        public AttackPlayableAsset parentAsset;

        public string stepName;
        public AttackDataSO targetAttackData;
        public AttackSettingSO targetAttackSetting;
        public int settingIndex;
        public int totalClipFrames;


        // タイムラインの再生中、このクリップの範囲内に入ると「毎フレーム」キックされる関数
        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            // playerData　には、トラックでバインドされた「CharacterMonoBeer」が自動で注入される
            CharacterMonoBeer character = playerData as CharacterMonoBeer;
            if (character == null || !character.IsInitialized) return;
        }

        // End Of Class
    }
    // End Of Name Space
}