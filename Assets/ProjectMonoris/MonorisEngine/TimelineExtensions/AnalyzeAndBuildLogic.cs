using System.Linq;using System.Collections.Generic;using UnityEngine;
using UnityEngine.Timeline;
using UnityEngine.Playables;
using MonorisEngine.Core;
using MonorisEngine.Defines;



namespace MonorisEngine.TimelineExtensions
{

    public class AnalyzeAndBuildLogic : ITimelineAnalyzer
    {
        // コンストラクタ
        public AnalyzeAndBuildLogic()
        {

        }


        public (List<AttackSettingSO>, int) ExtractSettingsFromTimeline(
            ref CharacterContext ctx, PlayableDirector director)
        {
            if (director == null)
            {
                Debug.LogWarning("⚠️ PlayableDirector が null のため、Timelineの解析をスキップします");
                return (null, 0);
            }

            // 代入＆Null判定
            if (!(director.playableAsset is TimelineAsset _timelineAsset))
            {
                Debug.LogWarning("⚠️　TimelineAsset　が見つかりません！");
                return (null, 0);
            }

            double fps = _timelineAsset.editorSettings.frameRate;


            // タイムライン上のすべての「AttackTrack」から、すべての「AttackPlayableAsset」クリップを
            // トラック（線路）の壁を越えて、1本のフラットなリストとして一括抽出し、開始時間（clip.start）の昇順でソート！
            var allClips = _timelineAsset.GetOutputTracks()
                .OfType<AttackTrack>() // 👈 AttackTrack だけを厳密にフィルタリングしてお行儀良くガード！
                .SelectMany(track => track.GetClips()) // 👈 すべての線路のクリップを1つのリストに合体！
                .Where(clip => clip.asset is AttackPlayableAsset)
                .OrderBy(clip => clip.start) // 👈 タイムライン全体で、1Fの狂いもなく完全に時系列ソート！
                .ToList();

            if (allClips.Count == 0)
            {
                Debug.LogWarning("⚠️ 解析可能な AttackPlayableAsset クリップが見つかりませんでした");
                return (null, 0);
            }

            AttackSettingSO setting = ScriptableObject.CreateInstance<AttackSettingSO>();
            List<AttackSettingSO> settingList = new List<AttackSettingSO>();
            int settingIndex = 0;
            int totalFrames = 0;
            int stepFrames = 0;
            float totalDamage = 0;
            float totalGaugeGain = 0;
            bool isFirstHit = false;
            bool hasAttachedSettingData = false;
            bool repeatFlug = false;
            int repeatCount = 0;


            // タイムライン上の全てのトラックを捜査
            for (int i = 0; i < allClips.Count; i++)
            {
                var clip = allClips[i];
                var attackClipAsset = clip.asset as AttackPlayableAsset;

                bool isLastTrack = (i == allClips.Count - 1); //最終クリップ判定


                if (settingIndex < attackClipAsset.settingIndex) // トラックが次のステップに移っていたら
                {
                    // 前のステップ（AttackSetting）を確定
                    setting.StepFrames = stepFrames;
                    settingList.Add(setting);
                    totalFrames += stepFrames;

                    setting = ScriptableObject.CreateInstance<AttackSettingSO>(); // 一応初期化
                    repeatFlug = false;
                    stepFrames = 0;
                    hasAttachedSettingData = false;

                    settingIndex++;
                }

                // クリップは「double型の秒数」で時間を保持しているのでFPSを掛けてフレームに変換する
                double startFrame = clip.start * fps;
                double endFrame = clip.end * fps;

                int frames = (int)(endFrame - startFrame); // トラックの総フレーム
                setting.TotalClipFrames = frames; // さっそく詰める！
                attackClipAsset.targetAttackSetting.TotalClipFrames = frames; // SOアセットにも詰める！


                // トラックがノーマルステップならば
                if (attackClipAsset.targetAttackSetting.attribute == ThisClipAttribute.StepAction)
                {

                    // リピート分だけステップフレームをカウント
                    if (setting.enableRepeat)
                    {
                        stepFrames += frames * (setting.repeatCount);
                    }
                    else
                    {
                        stepFrames += frames;
                    }
                }


                // トラックが攻撃スタートだったら
                if (attackClipAsset.targetAttackSetting.attribute == ThisClipAttribute.AttackStart)
                {
                    stepFrames += frames;

                    if (attackClipAsset.targetAttackSetting.enableRepeat)
                    {
                        repeatFlug = true;
                        repeatCount = attackClipAsset.targetAttackSetting.repeatCount;
                    }
                }

                // トラックがヒット判定ならば該当するSetting項目を更新
                if (attackClipAsset.targetAttackSetting.attribute == ThisClipAttribute.HitDuration)
                {
                    // 初撃のヒットフレームを注入
                    if (attackClipAsset.targetAttackSetting.hitboxList != null && !isFirstHit)
                    {
                        isFirstHit = true;
                        attackClipAsset.targetAttackData.hitStartFrame = totalFrames + stepFrames + 1;
                    }

                    setting.hitStartFrame = /*totalFrames + stepFrames*/stepFrames;
                    setting.hitDuration = frames;

                    // AttackSetting（SO）にも値を注入
                    attackClipAsset.targetAttackSetting.hitStartFrame = setting.hitStartFrame;
                    attackClipAsset.targetAttackSetting.hitDuration = setting.hitDuration;

                    stepFrames += frames;
                    totalDamage += setting.damage;
                    totalGaugeGain += setting.specialGaugeGain;

                    // 攻撃データ注入
                    setting.damage = attackClipAsset.targetAttackSetting.damage;
                    setting.knockbackForce = attackClipAsset.targetAttackSetting.knockbackForce;
                    setting.upwardForce = attackClipAsset.targetAttackSetting.upwardForce;
                    setting.knockbackType = attackClipAsset.targetAttackSetting.knockbackType;
                    setting.knockbackTime = attackClipAsset.targetAttackSetting.knockbackTime;
                    setting.disableAerialFreeze = attackClipAsset.targetAttackSetting.disableAerialFreeze;
                    setting.hitboxList = attackClipAsset.targetAttackSetting.hitboxList;
                    setting.enableAerialSnap = attackClipAsset.targetAttackSetting.enableAerialSnap;
                    setting.inwardPullForce = attackClipAsset.targetAttackSetting.inwardPullForce;
                    setting.aerialYSnapAmount = attackClipAsset.targetAttackSetting.aerialYSnapAmount;
                    setting.aerialSnapPivotOffset = attackClipAsset.targetAttackSetting.aerialSnapPivotOffset;
                    setting.enableDyson = attackClipAsset.targetAttackSetting.enableDyson;
                    setting.dysonForce_X = attackClipAsset.targetAttackSetting.dysonForce_X;
                    setting.dysonForce_Y = attackClipAsset.targetAttackSetting.dysonForce_Y;
                    setting.dysonPivotOffset = attackClipAsset.targetAttackSetting.dysonPivotOffset;
                }

                // トラックが攻撃エンドだったら
                if (attackClipAsset.targetAttackSetting.attribute == ThisClipAttribute.AttackEnd)
                {
                    stepFrames += frames;

                    if (repeatFlug)
                    {
                        ctx.currentAttackData.cancelableFrame = (int)(endFrame + (stepFrames * repeatCount));
                        stepFrames *= repeatCount;
                    }
                    else
                    {
                        ctx.currentAttackData.cancelableFrame = (int)endFrame;
                    }
                }


                // トラックがコンボ受付期間だったら
                if (attackClipAsset.targetAttackSetting.attribute == ThisClipAttribute.ComboReception)
                {
                    stepFrames += frames;
                    ctx.attack.comboReceptionEndFrame = (int)endFrame;
                }


                // トラックがフォロースルーだったら
                if (attackClipAsset.targetAttackSetting.attribute == ThisClipAttribute.FollowThrough)
                {
                    stepFrames += frames;
                }


                // まだデータ注入してなければ
                if (!hasAttachedSettingData)
                {
                    // データ注入
                    setting.attribute = attackClipAsset.targetAttackSetting.attribute;
                    setting.moveDistance = attackClipAsset.targetAttackSetting.moveDistance;
                    setting.moveForce_Y = attackClipAsset.targetAttackSetting.moveForce_Y;
                    setting.moveR = attackClipAsset.targetAttackSetting.moveR;

                    setting.verticalMovePercentage = attackClipAsset.targetAttackSetting.verticalMovePercentage;
                    setting.horizontalMovePercentage = attackClipAsset.targetAttackSetting.horizontalMovePercentage;
                    setting.directionChange = attackClipAsset.targetAttackSetting.directionChange;

                    setting.stopInputMultiple = attackClipAsset.targetAttackSetting.stopInputMultiple;
                    setting.originalMovingMult = attackClipAsset.targetAttackSetting.originalMovingMult;
                    setting.weakMovingMult = attackClipAsset.targetAttackSetting.weakMovingMult;
                    setting.normalMovingMult = attackClipAsset.targetAttackSetting.normalMovingMult;
                    setting.strongMovingMult = attackClipAsset.targetAttackSetting.strongMovingMult;
                    setting.directionChange = attackClipAsset.targetAttackSetting.directionChange;
                    setting.enableRepeat = attackClipAsset.targetAttackSetting.enableRepeat;
                    setting.repeatCount = attackClipAsset.targetAttackSetting.repeatCount;
                    setting.isLinearContinuousMove = attackClipAsset.targetAttackSetting.isLinearContinuousMove;
                    setting.isShadingPrefab = attackClipAsset.targetAttackSetting.isShadingPrefab;
                    setting.prefabShadeSettings = attackClipAsset.targetAttackSetting.prefabShadeSettings;

                    hasAttachedSettingData = true; // アタッチ完了！
                }



                // 最後のトラックなら終了処理
                if (isLastTrack)
                {
                    setting.StepFrames = stepFrames;
                    settingList.Add(setting);
                    totalFrames += stepFrames;
                   
                    attackClipAsset.targetAttackSetting.StepFrames = setting.StepFrames;  // AttackSetting（SO）にも値を注入
                    attackClipAsset.targetAttackData.totalDamage = totalDamage;
                    attackClipAsset.targetAttackData.DPS = totalDamage * 60f/ ctx.currentAttackData.cancelableFrame;
                    attackClipAsset.targetAttackData.totalGaugeGain = totalGaugeGain;

                    return (settingList, totalFrames);
                }
            }

            return (null, 0);
        }


        public TimelineClip GetActiveClip(PlayableDirector director)
        {
            // 代入＆Null判定
            if (!(director.playableAsset is TimelineAsset _timelineAsset))
            {
                Debug.LogWarning("⚠️　TimelineAsset　が見つかりません！");
                return null;
            }

            double currentTime = director.time;

            // タイムライン上のすべてのトラックを捜査し、現在時間に重なるAttackクリップを探す
            foreach (TrackAsset track in _timelineAsset.GetOutputTracks())
            {
                if (track is AttackTrack)
                {
                    foreach (TimelineClip clip in track.GetClips())
                    {
                        // 現在のシークバーの時間が、このバー（クリップ）の範囲内に重なっていれば目的のクリップ！
                        if (currentTime >= clip.start && currentTime <= clip.end)
                        {
                            return clip; // 発見！
                        }
                    }
                }
            }

            return null; // 該当クリップが内場合は安全にNullを渡す
        }


        // End Of Class
    }

    // End Of Name Space
}