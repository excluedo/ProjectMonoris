using UnityEngine;using MonorisEngine.Directors;using MonorisEngine.Core;
using MonorisEngine.Defines;
using MonorisEngine.Directors.Tools;

namespace MonorisEngine.Logic
{

    public class BulletCalculator : IBulletCalculator
    {
        int searchCoolTimeCounter; // ターゲットを動的に再検索するクールタイム
        int maxSearchTargetCount; // ターゲットを動的に再検索する回数
        int searchTargetCounter; // 現在の再検索回数
        ICharacterMonoBeer currentTarget; // 現在のターゲット

        // --- 溜め・停止演出（Juice）用 ---
        int turningStopCounter; // 現在の溜め残りフレーム
        int turnJuiceCooldown; // 連続で溜めが暴発しないためのクールタイム

        float sineElapsedTime;


        public void InitializeBulletCalculator(BulletDataSO bulletData)
        {
            searchCoolTimeCounter = bulletData.searchTargetPerFrames;
            maxSearchTargetCount = bulletData.searchTargetCount;
            searchTargetCounter = 0;
            currentTarget = null;

            turningStopCounter = 0;
            turnJuiceCooldown = 0;
            sineElapsedTime = 0f;
        }


        // -------------------------------------------------- 
        //  直進弾（Straight）
        // --------------------------------------------------
        public Vector2 CalculateStraightVelocity(ref BulletContext ctx)
        {
            ApplyLinearAcceleration(ref ctx);
            return ctx.currentVelocity;
        }

        // -------------------------------------------------- 
        //  誘導弾（Homing）
        // --------------------------------------------------
        public Vector2 CalculateHomingVelocity(ref BulletContext ctx)
        {
            if (--searchCoolTimeCounter <= 0 && ++searchTargetCounter <= maxSearchTargetCount)
            {
                searchCoolTimeCounter = ctx.bulletData.searchTargetPerFrames;
                // 前方優先＆背面フォールバック検索（全アクティブ敵リストから探索）
                currentTarget = FindBestTarget(ref ctx);
            }

            //Debug.Log($"[Homing] target={currentTarget}, cool={searchCoolTimeCounter}, " +
            //    $"count={searchTargetCounter}/{maxSearchTargetCount}, rot={ctx.bulletData.rotateAimDegPerFrame}");

            // ターゲットがいない場合はそのまま直進
            if (currentTarget == null)
            {
                return CalculateStraightVelocity(ref ctx);
            }

            // ターゲットから自分への単位ベクトルを求める
            Vector2 currentPos = ctx.currentPosition;
            Vector2 targetPos = currentTarget.GetMyPosition;
            Vector2 toTargetDir = (targetPos - currentPos).normalized;

            if (ctx.bulletData.velocityMode == VelocityMode.Add)
            {
                // ① 溜め・減速中なら既存の慣性にブレーキを掛ける（不要なら turningStop = 0 のままでOK）
                if (turningStopCounter > 0)
                {
                    turningStopCounter--;
                    ctx.currentVelocity *= ctx.bulletData.turningFriction;
                }

                // ② ターゲット方向へ推力を「加算（Add）」して慣性で膨らませる！
                // ※acceleration が 0 のときの保険として最低限の推力（例: 0.5f）を入れておくと安心
                float thrust = ctx.bulletData.acceleration > 0f ? ctx.bulletData.acceleration : 0.5f;
                ctx.currentVelocity += toTargetDir * thrust;

                // ③ sqrMagnitude 1回だけで「最高速クランプ・速さ・向き」をまとめて処理！
                float sqrMag = ctx.currentVelocity.sqrMagnitude;
                if (sqrMag > 0.000001f)
                {
                    float speed = Mathf.Sqrt(sqrMag);
                    float maxSpeed = ctx.bulletData.maxSpeed;

                    if (maxSpeed > 0f && speed > maxSpeed)
                    {
                        // 最高速度を超えていたら、クランプしつつ正規化！
                        ctx.currentDirNormal = ctx.currentVelocity / speed;
                        ctx.currentSpeed = maxSpeed;
                        ctx.currentVelocity = ctx.currentDirNormal * maxSpeed;
                    }
                    else
                    {
                        ctx.currentSpeed = speed;
                        ctx.currentDirNormal = ctx.currentVelocity * (1f / speed);
                    }

                    // 自作のテーブルを使って角度（-180〜180°）を同期！
                    ctx.currentBulletAngle = BulletAngleTable.NormalizedDirToAngleDeg(ctx.currentDirNormal);
                }
                else
                {
                    ctx.currentSpeed = 0f;
                }

                return ctx.currentVelocity;
            }
            else // VelocityMode.Set（直吸い付きロジック）
            {
                // まずは今フレームの速度を Set！
                ApplyLinearAcceleration(ref ctx);

                //  内積から角度差（０～１８０°）を求める　👉️ 2D外積のZ成分（掛け算・引き算のみ）で左右の符号を決める
                int signedDelta = BulletAngleTable.SignedAngleDeg(ctx.currentDirNormal, toTargetDir);

                // 【　--- 🔥 Juice：急旋回時の「溜め・停止演出」判定 ---　】
                if (turningStopCounter > 0) turningStopCounter--;

                // 角度差が大きく（例：30°以上）、溜め設定があり、クールタイム明けなら溜め開始！
                if (turningStopCounter <= 0 && turnJuiceCooldown <= 0
                    && ctx.bulletData.turningStop > 0
                    && Mathf.Abs(signedDelta) >= 30)
                {
                    turningStopCounter = ctx.bulletData.turningStop;
                    turnJuiceCooldown = ctx.bulletData.turningStop + 15; // 再発射後の少しの間は再発動しない
                }

                // 溜め・減速フェーズ中！
                if (turningStopCounter > 0)
                {
                    turningStopCounter--;
                    // Tick側で足された acceleration を打ち消しつつ、turningFriction でなめらかに減速
                    ctx.currentSpeed = Mathf.Max(0f, ctx.currentSpeed - ctx.bulletData.acceleration);
                    ctx.currentSpeed *= ctx.bulletData.turningFriction;
                }

                // 1フレームの最大回転角で制限（溜め中も角度だけはグッと回す！）
                int step = Mathf.Clamp(signedDelta, -ctx.bulletData.rotateAimDegPerFrame, ctx.bulletData.rotateAimDegPerFrame);
                // バレット角度の更新（180° | -180° をまたいだときのために -180〜180° の範囲へ正規化）
                ctx.currentBulletAngle = Mathf.RoundToInt(Mathf.Repeat(ctx.currentBulletAngle + step + 180f, 360f) - 180f);
                ctx.currentDirNormal = BulletAngleTable.DegToNormalizedDir(ctx.currentBulletAngle); // Normalベクトルの更新

                // 速度の更新！
                ctx.currentVelocity = ctx.currentDirNormal * ctx.currentSpeed;

                return ctx.currentDirNormal * ctx.currentSpeed;
            }
        }

        // -------------------------------------------------- 
        //  放物線弾（Gravity）
        // --------------------------------------------------
        public Vector2 CalculateGravityVelocity(ref BulletContext ctx)
        {
            // 重力加速度（例: 20f〜30f くらいが2Dアクションだと気持ちいい手触りになりやすいようです）
            const float baseGravity = 25.0f;
            ctx.currentVelocity.y -= baseGravity * ctx.bulletData.gravityScale * ctx.dt;

            // 進行方向に合わせて弾の見た目角度も傾ける
            float sqrMag = ctx.currentVelocity.sqrMagnitude;
            if (sqrMag > 0.000001f)
            {
                float invSpeed = 1f / Mathf.Sqrt(sqrMag);
                ctx.currentDirNormal = ctx.currentVelocity * invSpeed;
                ctx.currentBulletAngle = BulletAngleTable.NormalizedDirToAngleDeg(ctx.currentDirNormal);
            }

            return ctx.currentVelocity;
        }

        // -------------------------------------------------- 
        //  超速弾（LaserInstant）
        // --------------------------------------------------
        public Vector2 CalculateLaserInstantVelocity(ref BulletContext ctx)
        {
            return Vector2.zero;
        }

        // -------------------------------------------------- 
        //  波状弾（SineWave）
        // --------------------------------------------------
        public Vector2 CalculateSineWaveVelocity(ref BulletContext ctx)
        {
            // 1. 進行方向のスピードを更新（加速も効かせるなら ApplyLinearAcceleration）
            ApplyLinearAcceleration(ref ctx);

            // 2. 経過時間を進める
            sineElapsedTime += ctx.dt;

            // 3. 進行方向（ctx.currentDirNormal）に対して垂直（左90°）なベクトルを作る
            Vector2 forward = ctx.currentDirNormal;
            Vector2 perp = new Vector2(-forward.y, forward.x);

            // 4. 進行方向に沿って「中心線をまたいで」ウネらせる横速度を計算
            // ※位置を sin(ωt) で揺らす場合、速度はその微分の「振幅 * 周波数 * cos(ωt)」にします！
            float waveSpeed = ctx.bulletData.waveAmplitude
                * ctx.bulletData.waveFrequency
                * Mathf.Cos(sineElapsedTime * ctx.bulletData.waveFrequency);

            // 5. 「まっすぐ進む速度」＋「横に揺れる速度」を合成！
            // ※ctx.currentDirNormal 自体は変えないので、壁反射後も新しい向きに沿って波打ち続けます
            ctx.currentVelocity = (forward * ctx.currentSpeed) + (perp * waveSpeed);

            // 見た目の角度もウネりに合わせて傾けたい場合（不要ならここは外してOK！）
            float sqrMag = ctx.currentVelocity.sqrMagnitude;
            if (sqrMag > 0.00001f)
            {
                Vector2 moveDir = ctx.currentVelocity / Mathf.Sqrt(sqrMag);
                ctx.currentBulletAngle = BulletAngleTable.NormalizedDirToAngleDeg(moveDir);
            }

            // ＊＊**タンデムサーフィン（二重らせん）をやりたくなったら** `waveSpeed` に掛かる符号を
            // 1 発ごとに `+1` と `-1` で反転（または位相を `Mathf.PI` ずらす）できるようにするだけで
            // 2発がDNAみたいに絡み合って飛ぶ必殺技になっちゃいますっ✨

            return ctx.currentVelocity;
        }


        void ApplyLinearAcceleration(ref BulletContext ctx)
        {
            ctx.currentSpeed = Mathf.Clamp(
                ctx.currentSpeed + ctx.bulletData.acceleration,
                0f,
                ctx.bulletData.maxSpeed > 0f ? ctx.bulletData.maxSpeed : float.MaxValue
                );
            ctx.currentVelocity = ctx.currentDirNormal * ctx.currentSpeed;
        }


        ICharacterMonoBeer FindBestTarget(ref BulletContext ctx)
        {
            var director = GameDirector.Instance;
            if (director == null || ctx.shooterInfo.targetTeams == null) return null;

            // カメラ情報
            Camera cam = director.MainCameraSystem.GetCamera;
            if (cam == null) return null;

            Vector2 camPos = cam.transform.position;
            float halfH = cam.orthographicSize;
            float limitX = halfH *cam.aspect *1.5f;
            float limitY = halfH * 1.5f;

            Vector2 bulletPos = ctx.currentPosition;
            Vector2 forward = ctx.currentDirNormal;

            ICharacterMonoBeer bestFront = null;
            float minFrontSqrDist = float.MaxValue;

            ICharacterMonoBeer bestBack = null;
            float minBackSqrDist = float.MaxValue;

            var targetTeams = ctx.shooterInfo.targetTeams; // 自分のターゲットチーム

            foreach (var targetBeer in director.ActiveCharacterList)
            {
                for (int t = 0; t < targetTeams.Length; t++)
                {
                    if (targetBeer.GetContext.myTeam != targetTeams[t]) continue;

                    Vector2 targetPos = targetBeer.GetMyPosition;

                    // ターゲットが範囲内（スクリーンサイズ×1.5 ）に存在するかどうか
                    if (Mathf.Abs(targetPos.x - camPos.x) > limitX
                        || Mathf.Abs(targetPos.y - camPos.y) > limitY)
                    {
                        continue;
                    }

                    // 差ベクトルと 2乗距離（sqrt ゼロ！）
                    float dx = targetPos.x - bulletPos.x;
                    float dy = targetPos.y - bulletPos.y;
                    float sqrDist = dx * dx + dy * dy;

                    // 内積の符号だけで前方／背面を判定（normalized ゼロ！）
                    float dot = dx * forward.x + dy * forward.y;
                    if (dot >= 0f)
                    {
                        if (sqrDist < minFrontSqrDist)
                        {
                            minFrontSqrDist = sqrDist;
                            bestFront = targetBeer;
                        }
                    }
                    else
                    {
                        if (sqrDist < minBackSqrDist)
                        {
                            minBackSqrDist = sqrDist;
                            bestBack = targetBeer;
                        }
                    }
                }
            }

            // 前方に1体でもいれば最優先、いなければ背面の最寄りを返す
            return bestFront != null ? bestFront : bestBack;
        }



        // End Of Class
    }

    // End Of Name Space
}