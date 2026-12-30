using UnityEngine;using MonorisEngine.Directors;using MonorisEngine.Directors.Tools;
using MonorisEngine.Core;

namespace MonorisEngine.Logic
{
    public class ScopeLogic : IScopeLogic
    {
        int currentAimAngle; // キャラ正面0°基準の可動域（-180〜180）
        int currentDirection; // 向き
        int aimDegPerFrame; // 1フレームでの最大回転角度

        // キャラ正面0°基準の可動域（-180〜180）Clampに利用
        int minLocalAngle;
        int maxLocalAngle;

        float gunLength;
        readonly Vector2 muzzleHalfSize = new Vector2(0.05f, 0.05f);

        public int CurrentAimAngle => currentAimAngle;

        public bool TryScope(ref CharacterContext ctx)
        {
            Debug.Log("in tryscope");
            // 遠隔兵装のコントローラーが作られて無ければ（ノンアタッチ状態なら）リターン
            if (ctx.equipCtx.rangedWPCon == null)  return false;

            // 空中構え不可なのに空中で構えようとすればリターン
            if (!ctx.equipCtx.rangedWPBeer.WPData.canScopeInAir && !ctx.state.isGrounded) return false;

            return true;
        }

        public bool IsTiltScopeStick(ref CharacterContext ctx)
        {
            // 0.2の入力しきい値を超えているかの円形判定
            if (Vector2.SqrMagnitude(ctx.charaCtx.scopeInput) >= 0.2f * 0.2f)
            {
                return true;
            }

            return false;
        }


        public void ScopeInitialization(ref CharacterContext ctx)
        {
            ctx.equipCtx.rangedWPBeer.SetActive(true);
            int dir = ctx.charaCtx.characterDirection;
            currentAimAngle = dir < 0 ? 180 : 0; // キャラが後ろ向きなら構えは180度
            currentDirection = dir < 0 ? -1 : 1;

            aimDegPerFrame = Mathf.FloorToInt(ctx.MyStats.baseParam.aimSensibility * ctx.RWPData.aimSensibilityMult);

            // 0〜360°表記の制限値を正面0°（-180〜180°）へ変換
            int rawMin = ctx.RWPData.scopeRotationLimit_Min;
            int rawMax = ctx.RWPData.scopeRotationLimit_Max;
            minLocalAngle = rawMin > 180 ? rawMin - 360 : rawMin;
            maxLocalAngle = rawMax > 180 ? rawMin - 360 : rawMax;

            // 銃身長をキャッシュ
            if (ctx.MyHandPivot != null && ctx.equipCtx.rangedWPBeer.MuzzlePos != null)
            {
                gunLength = Mathf.Abs(ctx.equipCtx.rangedWPBeer.MuzzlePos.position.x - ctx.MyHandPivot.position.x);
            }
        }


        public void TickScope(ref CharacterContext ctx)
        {
            if (!IsTiltScopeStick(ref ctx)) return; // スティック入力が無ければリターンしてそのままの角度を維持

            var input = ctx.charaCtx.scopeInput;
            int inputDeg = Mathf.FloorToInt(FastAtan2Deg(input.x, input.y));

            if (inputDeg == currentAimAngle) return; // スティック入力通りの位置であれば何もせずリターン

            // スティック入力が自キャラと反対方向なら、反転要求フラグを立てておく
            bool canFlip = ctx.RWPData.canChangeScopingDir && !ctx.charaCtx.isFlarePress; // 反転可条件
            bool isWantFlip = canFlip && (
                    (input.x < -0.15f && currentDirection == 1)
                    || (input.x > 0.15f && currentDirection == -1)
                );

            // 即時反転（デッドゾーン付きの input.x でパタパタ防止）
            if (ctx.MyStats.baseParam.canQuickAimTurn && isWantFlip)
            {
                if (ctx.RWPData.canChangeScopingDir) // 方向転換オッケーフラグ
                {
                    ChangeScopingDir(ref ctx); // 方向転換
                    currentAimAngle = currentAimAngle >= 0 ? 180 - currentAimAngle : -180 - currentAimAngle; // Y軸反転
                }
            }

            if (inputDeg == currentAimAngle && !isWantFlip) return;

            // 次の候補角度を計算
            int delta = Mathf.FloorToInt(Mathf.DeltaAngle(currentAimAngle, inputDeg));
            int step = Mathf.Clamp(delta, -aimDegPerFrame, aimDegPerFrame);

            // クイック反転できないキャラはみんな上方反転
            if (!ctx.MyStats.baseParam.canQuickAimTurn && isWantFlip)
            {
                step = currentDirection == 1 ? Mathf.Abs(step) : -Mathf.Abs(step);
            }

            int nextAngle = Mathf.RoundToInt(Mathf.Repeat(currentAimAngle + step + 180f, 360f) - 180f);
                                                                             /* 180° / -180° をまたいだときのために -180〜180° の範囲へ正規化*/


            // クイック反転なし時のしきい値反転（上まで上がらない武器の詰み防止込み）
            if (!ctx.MyStats.baseParam.canQuickAimTurn)
            {
                int localNext = ToLocalAngle(nextAngle, currentDirection);
                bool passedTop =
                    (currentDirection == 1 && (nextAngle > 90 || nextAngle < -90))
                    || (currentDirection == -1 && (nextAngle <= 90 && nextAngle >= -90));
                bool hitUpperLimitWhileFlipping = isWantFlip && localNext >= maxLocalAngle;

                if ((passedTop || hitUpperLimitWhileFlipping) && ctx.RWPData.canChangeScopingDir)
                {
                    ChangeScopingDir(ref ctx);
                    // 上限で折り返した場合も、向きに応じたミラー角へ移す
                    if (hitUpperLimitWhileFlipping && !passedTop)
                    {
                        nextAngle = ToWorldAngle(maxLocalAngle, currentDirection);
                    }
                }
            }


            // 角度制限クランプ（正面0°基準）
            int clampedLocal = Mathf.Clamp(ToLocalAngle(nextAngle, currentDirection), minLocalAngle, maxLocalAngle);
            nextAngle = ToWorldAngle(clampedLocal, currentDirection);


            // 地面ゴツン判定
            if (!IsGunHittingGround(ref ctx, nextAngle))
            {
                // 当たらなければそのまま更新（普段はこれ1回で終わり！）
                currentAimAngle = nextAngle;
            }
            else
            {
                // 当たったときだけ、1°ずつ近づけて「当たる1°手前」でゴツンさせる
                int diff = Mathf.RoundToInt(Mathf.DeltaAngle(currentAimAngle, nextAngle));
                int dirSign = diff >= 0 ? 1 : -1;
                int steps = Mathf.Abs(diff);

                for (int i = 0; i < steps; i++)
                {
                    int testAngle = Mathf.RoundToInt(Mathf.Repeat(currentAimAngle + dirSign + 180f, 360f) - 180f);
                    if (IsGunHittingGround(ref ctx, testAngle))
                    {
                        break; // ここでゴツン！
                    }
                    currentAimAngle = testAngle;
                }
            }


            // HandPivot 用の Z 回転を計算（0〜360°）
            int rotationZ = currentAimAngle;
            if (currentDirection == -1)
            {
                // 左向きだとキャラの Localscale.x と共に HandPivot.rotation.z も反転するので右向き時の角度へ補正
                rotationZ = currentAimAngle >= 0 ? -(currentAimAngle - 180) : -(currentAimAngle + 180);
            }
            rotationZ = rotationZ >= 0 ? rotationZ : rotationZ + 360; // rotationZ（0～180° , 0～－180°）を（0～360°）へと補正

            ctx.MyHandPivot.localRotation = Quaternion.Euler(0, 0, rotationZ); // HandPivot を回転

        }


        void ChangeScopingDir(ref CharacterContext ctx)
        {
            currentDirection = -currentDirection;
            ctx.charaCtx.characterDirection = currentDirection;
            ctx.Systems.myBeer.ChangeDirection();
        }


        // ワールド角度(-180〜180) → キャラ正面0°のローカル角度(-180〜180)
        int ToLocalAngle(int worldAngle, int dir)
        {
            if (dir == 1) return worldAngle;
            return worldAngle >= 0 ? 180 - worldAngle : -180 - worldAngle;
        }

        // キャラ正面0°のローカル角度(-180〜180) → ワールド角度(-180〜180)
        int ToWorldAngle(int localAngle, int dir)
        {
            if (dir == 1) return localAngle;
            return localAngle >= 0 ? 180 - localAngle : -180 - localAngle;
        }


        bool IsGunHittingGround(ref CharacterContext ctx, int aimAngle)
        {
            if (ctx.MyHandPivot == null || GameDirector.Instance == null) return false;

            Vector2 dirVec = BulletAngleTable.DegToNormalizedDir(aimAngle);
            Vector2 pivotPos = ctx.MyHandPivot.position;
            Vector2 testMuzzlePos = pivotPos + dirVec * gunLength;

            Bounds muzzleAABB = new Bounds(testMuzzlePos, muzzleHalfSize * 2f);
            foreach (var wall in GameDirector.Instance.StaticWallList)
            {
                if (wall == null) continue;
                if (muzzleAABB.Intersects(wall.bounds)) return true;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="x">スティック入力のX値</param>
        /// <param name="y">スティック入力のY値</param>
        /// <returns>度数法の角度を返す（-180 ～ 180）</returns>
        public static float FastAtan2Deg(float x, float y)
        {
            float absX = Mathf.Abs(x);
            float absY = Mathf.Abs(y);
            float max = absX > absY ? absX : absY;
            if (max < 0.0001f) return 0f; // ゼロ除算ガード

            float min = absX < absY ? absX : absY;
            float a = min / max;
            float s = a * a;

            // ０～４５度の範囲を度数ベースで近似
            float r = (((-2.66405f * s + 9.12803f) * s - 18.77140f) * s + 57.29578f) * a;

            if (absY > absX) r = 90f - r;
            if (x < 0f) r = 180f - r;
            if (y < 0f) r = -r;
            return r;
        }


        // End Of Class
    }

    // End Of Name Space
}