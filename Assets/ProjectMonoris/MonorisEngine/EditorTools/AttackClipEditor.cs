#if UNITY_EDITOR
using UnityEngine;
using UnityEditor.Timeline;
using UnityEngine.Timeline;
using MonorisEngine.Defines;
using MonorisEngine.TimelineExtensions;


namespace MonorisEngine.EditorTools
{

    [CustomTimelineEditor(typeof(AttackPlayableAsset))]
    public class AttackClipEditor : ClipEditor
    {
        // タイムライン上の水色のバーが描画される瞬間に、見た目を上書き！
        public override void DrawBackground(TimelineClip clip, ClipBackgroundRegion region)
        {
            var attackAsset = clip.asset as AttackPlayableAsset;
            if (attackAsset == null || attackAsset.targetAttackSetting == null) return;

            Color clipColor = Color.cyan; // デフォルトはシアン

            if (attackAsset.targetAttackSetting.attribute == ThisClipAttribute.AttackStart) clipColor = new Color(0.9f, 0.1f, 0.1f); // 赤！
            if (attackAsset.targetAttackSetting.attribute == ThisClipAttribute.AttackEnd) clipColor = new Color(0.9f, 0.1f, 0.1f); // 赤！
            if (attackAsset.targetAttackSetting.attribute == ThisClipAttribute.HitDuration) clipColor = Color.yellow;
            if (attackAsset.targetAttackSetting.attribute == ThisClipAttribute.ComboReception) clipColor = Color.blue;
            if (attackAsset.targetAttackSetting.attribute == ThisClipAttribute.FollowThrough) clipColor = Color.green;

            // タイムラインのバーに色をペタッと塗るためのパレット設定
            GUI.backgroundColor = clipColor;

            // 色をセットしたのち、親の描画メソッドを呼ぶ
            base.DrawBackground(clip, region);
        }

        // End Of Class
    }

    // End Of Name Space
}
#endif