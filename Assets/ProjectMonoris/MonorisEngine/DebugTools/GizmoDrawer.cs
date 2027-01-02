using UnityEngine;using MonorisEngine.Core;using MonorisEngine.Defines;


namespace MonorisEngine.Logic
{

    public class GizmoDrawer : IDrawGizmo
    {
        public void DrawAttackGizmos(ref CharacterContext ctx)
        {
            // Nullチェック（ぬるぽ対策）
            if (ctx.currentAttackData == null) return;
            if (ctx.MyAttackPoint == null) return;
            if (ctx.attack.settings == null || ctx.attack.settings.Length == 0) return;

            var attackPoint = ctx.MyAttackPoint.position;
            int facingDir = ctx.charaCtx.characterDirection;

            // 配列の中身をすべて取り出して円を描く
            for (int i = 0; i < ctx.attack.settings.Length; i++)
            {
                var setting = ctx.attack.settings[i];

                if (setting.hitboxList == null) continue;

                bool isActiveStep = (i == ctx.attack.hitIndex);

                if (setting.hitboxList != null)
                {
                    float alpha = (isActiveStep && ctx.battleCtx.isDuringHitActive) ? 0.5f : 0.02f;

                    foreach (var box in setting.hitboxList)
                    {
                        Vector2 finalOffset = new Vector2(box.offset.x * facingDir, box.offset.y);
                        Vector2 checkPos = (Vector2)attackPoint + finalOffset;

                        // 視認性を良くするため、段数ごとに色を少し変える（任意）
                        Color gizmoColor = Color.Lerp(Color.red, Color.yellow, (float)i / ctx.attack.settings.Length);
                        gizmoColor.a = isActiveStep ? 0.4f : 0.05f;
                        Gizmos.color = gizmoColor;


                        if (box.hitboxType == HitboxType.Circle)
                        {
                            // それぞれの段の attackRange を使って円を描画
                            Gizmos.DrawWireSphere(checkPos, box.hitboxSize.x);

                            // 【おまけ】塗りつぶしの円も薄く出すと、より範囲が分かりやすくなります
                            gizmoColor.a = alpha;
                            Gizmos.color = gizmoColor;
                            Gizmos.DrawSphere(checkPos, box.hitboxSize.x);
                        }
                        else if (box.hitboxType == HitboxType.Box)
                        {
                            Matrix4x4 defaultMatrix = Gizmos.matrix;
                            Gizmos.matrix = Matrix4x4.TRS(checkPos, Quaternion.Euler(0, 0, box.angle * facingDir), Vector3.one);
                            Gizmos.DrawWireCube(Vector3.zero, box.hitboxSize);

                            gizmoColor.a = alpha;
                            Gizmos.color = gizmoColor;
                            Gizmos.DrawCube(Vector3.zero, box.hitboxSize);

                            Gizmos.matrix = defaultMatrix; // 行列をもどす
                        }
                    }



                    // DysonPointの表示
                    if (setting.enableDyson)
                    {
                        Transform attackPointTr = ctx.MyAttackPoint;
                        Vector3 baseAttackPoint = attackPointTr != null ? attackPointTr.position : ctx.physics.position;

                        // 方向が 0 のときは右向きとして処理
                        int dir = ctx.charaCtx.characterDirection == 0 ? 1 : ctx.charaCtx.characterDirection;


                        // AttackPoint / キャラ位置と最終 Pivot の算出
                        Vector3 finalPivot = baseAttackPoint + new Vector3(
                            setting.dysonPivotOffset.x * dir, setting.dysonPivotOffset.y, 0
                            );


                        // ネオンマゼンタ（視認性の高い紫ピンク）
                        Color dysonColor = Color.magenta;
                        Gizmos.color = dysonColor;

                        // 1. AttackPoint から Pivot への接続線
                        Gizmos.DrawLine(baseAttackPoint, finalPivot);

                        // 2. 中心点マーカー
                        Gizmos.DrawSphere(finalPivot, 0.08f);       // 核心コア
                        Gizmos.DrawWireSphere(finalPivot, 0.25f);   // ターゲットフレーム

                        // 3. ターゲットサイト（十字マーカー）
                        float crossSize = 0.35f;
                        Gizmos.DrawLine(finalPivot + Vector3.left * crossSize, finalPivot + Vector3.right * crossSize);
                        Gizmos.DrawLine(finalPivot + Vector3.down * crossSize, finalPivot + Vector3.up * crossSize);

                        // 4. 減速アプローチ領域（2.0mのブレーキ判定円）
                        dysonColor.a = 0.2f;
                        Gizmos.color = dysonColor;
                        Gizmos.DrawWireSphere(finalPivot, 2.0f);

                    }
                }

            }

           

            // 🔮 プレハブ射出（ShadingPrefab）のギズモも、安全に境界チェックしながら描画 [7, Passage 291, 292]
            if (ctx.attack.hitIndex < ctx.attack.settings.Length)
            {
                var currentSetting = ctx.attack.settings[ctx.attack.hitIndex];
                if (currentSetting.prefabShadeSettings != null)
                {
                    foreach (var _setting in currentSetting.prefabShadeSettings)
                    {
                        Vector2 centerPos = (Vector2)attackPoint + new Vector2(_setting.point.x * facingDir, _setting.point.y);
                        Gizmos.color = Color.cyan;
                        float radius = (_setting.shadePointType != ShadePoint.Pivot) ? _setting.randomPointSize : 0.5f;
                        Gizmos.DrawWireSphere(centerPos, radius);
                    }
                }
            }

            //// 設定やプレイヤーが居ない時は処理しない（エラー防止）
            //if (ctx.attack.settings[ctx.attack.hitIndex].prefabShadeSettings == null) return;

            //foreach (var _setting in ctx.attack.settings[ctx.attack.hitIndex].prefabShadeSettings)
            //{
            //    // ランダム放出の設定の時だけギズモを描画
            //    if (_setting.shadePointType != ShadePoint.Pivot)
            //    {
            //        Vector2 centerPos = (Vector2)attackPoint + new Vector2(_setting.point.x * facingDir, _setting.point.y);
            //        Gizmos.color = Color.cyan;
            //        // ワイヤーフレームの球（2Dでは円に見える）を描画
            //        float radius = _setting.randomPointSize;
            //        Gizmos.DrawWireSphere(centerPos, radius);
            //    }
            //    else
            //    {
            //        Vector2 centerPos = (Vector2)attackPoint + new Vector2(_setting.point.x * facingDir, _setting.point.y);
            //        Gizmos.color = Color.cyan;
            //        // ワイヤーフレームの球（2Dでは円に見える）を描画
            //        Gizmos.DrawWireSphere(centerPos, 0.5f);
            //    }
            //}
        }
        
        // End Of Class
    }

    // End Of Name Space
}
