using UnityEngine;
using System.Linq;
using System.Collections.Generic;
using MonorisEngine.Core;
using MonorisEngine.Defines;

namespace MonorisEngine.Logic.EnemyAI.Decision.Evaluator
{

    public class LogicistEvaluator : IDecision_LogicistEvaluator
    {

        // コンストラクタ
        public LogicistEvaluator()
        {

        }


        public AttackDataSO ApplyLogicistThinking(ref CharacterContext ctx)
        {
            List<AttackDataSO> SelectedAttacks = SelectValidAttacks(ref ctx);

            // ★ 暫定対応：防御・パリィ等が揃うまでは、出せる技があれば先頭の技（[0]）を返すだけ！
            if (SelectedAttacks != null && SelectedAttacks.Count > 0)
            {
                return SelectedAttacks[0];
            }

            // 出せる技が無ければ何もしない（null）
            return null;

            var logicistMult = ctx.MyAIBehavior.enemyPhases
                [ctx.enemyAI.currentEnemyPhase].aiSetting.enemyRank.logicistMult;
            logicistMult = Mathf.Clamp(logicistMult, -1f, 1f);

            if (logicistMult >= 0)
            {
                if (Random.value < logicistMult) // Random.value（1.0f～0f）理論思考値（1.0f ～ 0f）
                {
                    // 最もDPSの高い技を選択
                    AttackDataSO maxDpsAttack = SelectedAttacks.OrderByDescending(atk => atk.DPS).FirstOrDefault();
                    if (maxDpsAttack != null)
                    {
                        Debug.Log($"{ctx.myName}: 論理思考抽選成功により {maxDpsAttack} を発動します。");
                        return maxDpsAttack;
                    }
                }
                else
                {
                    // 当たる技の中からランダム選択
                    AttackDataSO validAttack = SelectedAttacks[Random.Range(0, SelectedAttacks.Count)];
                    Debug.Log($"{ctx.myName}: 論理思考抽選失敗により {validAttack} を発動します。");
                    return validAttack;
                }
            }
            else
            {
                if (Random.value < Mathf.Abs(logicistMult)) // Random.value（1.0f～0f）理論思考値（-0f ～ -1.0f）
                {
                    // 射程関係なく完全ランダムに技を選択
                    //var allAttacks = ctx.MyAttackSet.GetAttacksList();
                    //var selectedAttack = allAttacks[Random.Range(0, allAttacks.Count)];
                    //Debug.Log($"{ctx.myName}: 論理思考マイナスの抽選成功により {selectedAttack} を発動します。");
                    //return selectedAttack;
                }
                else
                {
                    // 当たる技の中からランダム選択
                    AttackDataSO validAttack = SelectedAttacks[Random.Range(0, SelectedAttacks.Count)];
                    Debug.Log($"{ctx.myName}: 論理思考マイナスの抽選失敗により {validAttack} を発動します。");
                    return validAttack;
                }
            }

            return null;
        }

        List<AttackDataSO> SelectValidAttacks(ref CharacterContext ctx)
        {
            //float sqrDistance = ctx.enemyAI.sqrDistanceToTarget; // ターゲットとの距離の2乗値
            //var allAttacks = ctx.MyAttackSet.GetAttacksList(); // アタックセットのリスト化
            //var skillCoomMap = ctx.battleCtx.skillCoolMap;

            //// 距離が届く ＆ クールダウン中でない技抽出
            //var validAttacks = allAttacks.Where(atk =>
            //atk.reach.Xmax * atk.reach.Xmax >= sqrDistance
            //&& atk.reach.Xmin * atk.reach.Xmin <= sqrDistance
            //&& !skillCoomMap.ContainsKey(atk)).ToList();

            //return validAttacks;
            return null;
        }


        // End Of Class
    }

    // End Of Name Space
}