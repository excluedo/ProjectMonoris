using UnityEngine;using System.Collections.Generic;using MonorisEngine.Core;
using MonorisEngine.Defines;


namespace MonorisEngine.Physics
{

    public class HandleMoving : IMoving
    {
        DysonSettings _dyson;
        int dysonCounter;

        float maxHorizontalVelocity;
        float maxVerticalVelocity;
        bool hasSetHorizontalRequest;
        bool hasSetVerticalRequest;

        Vector2 dysonContinuousPivot;



        // コンストラクタ
        public HandleMoving()
        {

        }


        bool BrokenCheck(ref CharacterContext ctx)
        {
            return ctx.battleCtx.isBroken;
        }

        /// <summary>
        /// キャラの向きをアップデート。X軸インプットから　ctx.state.characterDirection　と　ctx.physics.localScale　を更新する。
        /// </summary>
        public void CheckCharacterDir(ref CharacterContext ctx)
        {
            if (BrokenCheck(ref ctx)) return;

            if (Mathf.Abs(ctx.charaCtx.moveInput.x) < 0.2f)
                return;

            float input = ctx.charaCtx.moveInput.x;
            int dir = input >= 0.2f ? 1 : input <= -0.2f ? -1 : ctx.charaCtx.characterDirection;

            Vector3 v3 = new Vector3(dir, 1, 1);

            ctx.charaCtx.characterDirection = dir;
            ctx.physics.localScale = v3;

            return;
        }


        /// <summary>
        /// 強制的に入力と同じ向きにキャラを向かせる。
        /// </summary>
        public void FaceInputDir(ref CharacterContext ctx)
        {
            float input = ctx.charaCtx.moveInput.x;

            if (Mathf.Abs(input) < 0.2f)
                return;

            int dir = input >= 0.2f ? 1 : input <= -0.2f ? -1 : ctx.charaCtx.characterDirection;

            Vector3 v3 = new Vector3(input, 1, 1);

            ctx.charaCtx.characterDirection = dir;
            ctx.physics.localScale = v3;
        }



        /// <summary>
        /// 強制的にキャラの向きを逆向きにする。
        /// </summary>
        public void ReverseDirection(ref CharacterContext ctx)
        {
            if (ctx.charaCtx.characterDirection >= 0)
            { ctx.charaCtx.characterDirection = -1; ctx.physics.localScale = new Vector3(-1, 1, 1); }
            else
            { ctx.charaCtx.characterDirection = 1; ctx.physics.localScale = new Vector3(1, 1, 1); }
        }



        /// <summary>
        /// VelocityQueueの中身を抽出してガッチャンコし、CurrentVelocityを更新する。
        /// </summary>
        public void ConbineVelocityQueue(ref CharacterContext ctx)
        {
            maxHorizontalVelocity = 0;
            maxVerticalVelocity = 0;
            hasSetHorizontalRequest = false;
            hasSetVerticalRequest = false;

            // 移動不能な被弾中・空中などでも、Dysonは吸引力の変わらない唯一の「Dyson」で有り続けます！！！
            if (ctx.battleCtx.isApplyDysonForce)
            {
                ApplyDyson(ref ctx, _dyson);
            }


            //if (ctx.state.isHitStopping) return; // *** HitStop中は実行しない

            //float vX = CalculateBaseHorizontalMoving(ref ctx); // *** 各ステートで計算
            //float vY = CalculateBaseVerticalMoving(ref ctx); // *** 各ステートで計算

            // 各ステートで前もって計算結果をcurrentVelocityに代入しておく。
            Vector2 finalVelocity = ctx.physics.currentVelocity;


            while (ctx.physics.velocityRequestQueue.Count > 0)
            {
                var request = ctx.physics.velocityRequestQueue.Dequeue();

                finalVelocity = ConbineMoveRequest(request, finalVelocity);
            }

            float vX = finalVelocity.x;
            float vY = finalVelocity.y;

            if (hasSetHorizontalRequest) vX = maxHorizontalVelocity;
            if (hasSetVerticalRequest) vY = maxVerticalVelocity;

            // **** チャージングステートに記述　＊＊＊溜め中なら速度を減衰させる
            //if (ctx.state.isCharging) 
            //{
            //    vX *= _stats.movingPref.chargingHolizontaMovelMult;
            //    vY *= _stats.movingPref.chargingVerticaMovelMult;
            //}


            ctx.physics.currentVelocity = new Vector2(vX, vY);
        }




        /// <summary>
        /// Horizontal方向のベース速度を計算し、ctx.physics.currentVelocity.x に代入する。
        /// </summary>
        /// <param name="ctx"></param>
        public void CalculateBaseMove(ref CharacterContext ctx)
        {
            var movePref = ctx.MyStats.movingPref;
            var dashPref = ctx.MyStats.dashPref;
            float inputX = ctx.charaCtx.moveInput.x;
            float inputAbs = Mathf.Abs(inputX);

            // 移動不可状態のときはスティック入力を 0 にするよ！
            if (ctx.actionCtx.canMove == false)
                inputAbs = 0f;

            // 斜面でのX速度変化倍率
            float slopeBonus = GetSlopeBonusMultiplier(ref ctx);

            // スティックの倒し具合によって最大速度が変化
            float inputStrength = inputAbs < 0.2f ? 0f : inputAbs; // 入力しきい値チェック
            if (BrokenCheck(ref ctx)) inputStrength *= 0.3f; // ブレイク中は移動速度30%に低下


            // 最大速度
            float baseMaxSpeed = ctx.state.isDashOffering ?
                dashPref.maxDashSpeed : movePref.maxMoveSpeed;


            // 目標速度算出
            float targetSpeed = (baseMaxSpeed * slopeBonus * inputStrength) * Mathf.Sign(inputX);

            float velocityX = ctx.physics.currentVelocity.x;

            // 速度の更新
            float moveLerp = (ctx.state.isGrounded ? movePref.moveLerp : movePref.jumpingMoveLerp);
            velocityX = Mathf.MoveTowards(velocityX, targetSpeed, moveLerp);


            // ターン中かどうか判定してAssamTeaに加える
            ctx.state.isTurning = IsTurning(ref ctx);


            // 摩擦の算出
            float fliction;

            if (ctx.state.isGrounded)
            {
                if (ctx.state.isTurning)
                {
                    if (ctx.state.isDashOffering)
                        fliction = dashPref.turningFriction; // ダッシュターンはより踏ん張る
                    else
                        fliction = movePref.turningFliction;
                }
                else if (ctx.state.isLanding || ctx.state.isStandUpping)
                {
                    fliction = movePref.landingFliction;
                }
                else
                {
                    fliction = movePref.fliction;
                }
            }
            else
            {
                fliction = movePref.jumpingFliction; // 空中は踏ん張れないのでダッシュ中も同じ摩擦
            }


            // 速度算出
            if (inputStrength > 0)
            {
                velocityX = Mathf.MoveTowards(velocityX, targetSpeed, moveLerp);
            }
            else
            {
                velocityX = Mathf.MoveTowards(velocityX, 0, fliction);
            }

            // 🌟 3. ここが重要！「ステート」としての X速度は、このピュアな値をキープする！
            float maxSafeSpeed = dashPref.maxDashSpeed * 2.0f;  // ダッシュの速度をプレイヤーの最大速度とする
            ctx.physics.currentVelocity.x = Mathf.Clamp(velocityX, -maxSafeSpeed, maxSafeSpeed);


            //// Dysonチェック
            //if (ctx.battleCtx.isApplyDysonForce)
            //{
            //    ApplyDyson(ref ctx, _dyson);
            //}



            // 斜面に沿って移動
            if (ctx.state.isGrounded && !ctx.actionCtx.isJumpOffering && ctx.physics.currentVelocity.y <= 0.01f)
            {
                // 斜面のY軸計算も行うのでVector2へ変換しておく
                Vector2 horizontalMove = new Vector2(velocityX, 0);

                // 移動ベクトルを地面に沿うように更新
                horizontalMove = CalculateSlide(horizontalMove, ctx.physics.currentWorkingNormal);

                // Y軸だけ斜面方向に傾ける
                ctx.physics.currentVelocity.y = horizontalMove.y;
            }

        }


        float GetSlopeBonusMultiplier(ref CharacterContext ctx)
        {
            
            // 坂道の険しさ　（0.0平地　～　1.0壁）
            float slopeGrade = Mathf.Abs(ctx.physics.currentGroundNormal.x);

            bool isDownhill = (ctx.physics.currentGroundNormal.x * ctx.physics.currentVelocity.x) > 0.01f;
            bool isUpHill = (ctx.physics.currentGroundNormal.x * ctx.physics.currentVelocity.x) < -0.01f;

            if (slopeGrade > 0.1f && slopeGrade < 0.866f)
            {
                if (isDownhill) 
                    return (1.0f + slopeGrade * ctx.MyStats.movingPref.slopeBonusRate);

                if (isUpHill)
                    return 1.0f;
            }

            if (slopeGrade >= 0.866f)
            {
                // 滑走ステートを作ってコンテキストのステート遷移フラグを立てよう！
                // 速度はそちらのステートでPush Velocitymode.set　で更新
                ctx.state.isSlopeSlipping = true;

            }

            return 1.0f;

        }


        Vector2 CalculateSlide(Vector2 move, Vector2 normal)
        {
            Vector2 slideVector = move;
            float dot = Vector2.Dot(move, normal);

            slideVector -= normal * dot;

            return slideVector;
        }




        public void ApplyDodgeMovement(ref CharacterContext ctx, float horPow, float verPow)
        {

            if (!ctx.Systems.Dodge.hasAppliedVerticalPower)
            {
                // Y方向のちからは１度かけたら終わり
                ctx.Systems.Dodge.hasAppliedVerticalPower = true;

                ctx.physics.currentVelocity = new Vector2(horPow, verPow);
            }
            else
            {
                ctx.physics.currentVelocity = new Vector2(horPow, ctx.physics.currentVelocity.y);
            }

            // 斜面に沿わせる
            Vector2 slopeNormal = ctx.physics.currentWorkingNormal;
            ctx.physics.currentVelocity = CalculateSlide(ctx.physics.currentVelocity, slopeNormal);

            //// 法線の急激な変化（カクッと曲がる）があれば法線方向にピョンと飛ばす
            //float angle = Mathf.Abs( Vector2.Angle(ctx.physics.currentGroundNormal, ctx.physics.currentWorkingNormal));
            //Debug.Log($"ドッジLogicの angle = {angle}");
            //if (angle >= 1.0f)
            //{
            //    ctx.state.isVerticalFreeze = false;
            //    float pushMagnitude = Mathf.Abs(ctx.dodge.currentHorizontalDodgePower)
            //         * ctx.MyStats.dodgePref.corneringExternalForce;
            //    PushVelocityRequest(ref ctx, ctx.physics.currentWorkingNormal * pushMagnitude, VelocityMode.Add);
            //    Debug.Log($"<color=cyan>Dodge Cornering:</color> angle={angle} power={pushMagnitude}");
            //}
        }

        public void ApplyScopingDodgeMovement(ref CharacterContext ctx, float horPow, float verPow)
        {
            if (ctx.Systems.Dodge.hasAppliedVerticalPower)
            {
                ctx.Systems.Dodge.hasAppliedVerticalPower = true;  // Y方向のちからは１度かけたら終わり
                ctx.physics.currentVelocity = new Vector2(horPow, verPow);
            }
            else
            {
                ctx.physics.currentVelocity = new Vector2(horPow, ctx.physics.currentVelocity.y);
            }
        }


        /// <summary>
        /// キャラがターン中かどうかを教えてくれるよ。
        /// </summary>
        /// <param name="ctx"></param>
        /// <returns>ターン中であればTrue</returns>
        public bool IsTurning(ref CharacterContext ctx)
        {
            // ドッジまたはSumo中であればターンしない
            if (ctx.actionCtx.isDodgeOffering || ctx.state.isSumoOffering)
                return false;

            float input = ctx.charaCtx.moveInput.x;
            float velocityX = ctx.physics.currentVelocity.x;

            return (input > 0 && velocityX < -0.01f) || (input < 0 && velocityX > 0.01f);
        }




        public void EnableDyson(ref CharacterContext ctx, DysonSettings dyson)
        {
            _dyson = dyson;
            dysonCounter = dyson.dysonFrames;
            ctx.battleCtx.isContinuousDyson = false; // 古い dyson アンカーをリセット
        }


        void ApplyDyson(ref CharacterContext ctx, DysonSettings dyson)
        {
            // 攻擊判定中のみDysonを適用
            if (dysonCounter <= 0)
            {
                ctx.battleCtx.isApplyDysonForce = false;
                ctx.battleCtx.isContinuousDyson = false; // 念のためここでもフラグを折る

                // 最後にぽーんと飛んでいかないように
                ctx.physics.currentVelocity *= 0.3f;
                return;
            }

            dysonCounter--;


            Vector2 dysonPoint = Vector2.zero;

            // 毎フレーム AttackPoint に向かって吸い寄せる
            if (ctx.battleCtx.isContinuousDyson)
            {
                dysonPoint = dysonContinuousPivot;
            }
            else if (_dyson.dysonPivot != null)
            {
                dysonPoint = (Vector2)_dyson.dysonPivot.position + _dyson.dysonPivotOffset; // Dysonの吸引口
                dysonContinuousPivot = dysonPoint; // Dysonが終了したときのためにピボットを記憶しておく
            }

            Vector2 targetPosition = ctx.physics.position;
            Vector2 dysonV = dysonPoint - targetPosition; // 残り距離ベクトル

            float dt = ctx.deltaTime;

            // X軸を計算
            float distX = dysonV.x; // X方向の残り距離（プラマイ込み）
            float absDistX = Mathf.Abs(distX); // X方向の純粋な距離
            float dirX = Mathf.Sign(distX); // X方向の向き
            float speedX = _dyson.dysonPower_X;

            // 1フレームでX軸のDysonPointを飛び越えちゃうなら、ジャストフィット速度にクランプ！
            if (speedX * dt > absDistX)
            {
                speedX = absDistX / dt;
            }

            // Y軸を計算
            float distY = dysonV.y;
            float absDistY = Mathf.Abs(distY);
            float dirY = Mathf.Sign(distY);
            float speedY = _dyson.dysonPower_Y;

            // 1フレームでY軸のDysonPointを飛び越えちゃうならクランプ！
            if (speedY * dt > absDistY)
            {
                speedY = absDistY / dt;
            }

            // 2.0mの減速アプローチ領域（ブレーキ判定チェビシェフ距離[正方形領域]）による減衰補正
            float dist = Mathf.Max(Mathf.Abs(dysonV.x), Mathf.Abs(dysonV.y));
            float brakeRadius = 2.0f;
            float brakeFactor = Mathf.Clamp01(dist / brakeRadius);


            PushVelocityRequest(ref ctx, dirX * speedX * brakeFactor, dirY * speedY * brakeFactor, VelocityMode.Add);

        }



        // ベース速度算出後、こちらでQueueのVelocityリクエストを消化
        Vector2 ConbineMoveRequest(VelocityRequest request, Vector2 finalVelocity)
        {
            if (request.mode == VelocityMode.Add)
            {
                finalVelocity += request.velocity;
            }
            else if (request.mode == VelocityMode.Set)
            {
                maxHorizontalVelocity = request.velocity.x;
                maxVerticalVelocity = request.velocity.y;
                hasSetHorizontalRequest = true;
                hasSetVerticalRequest = true;
            }
            else if (request.mode == VelocityMode.SetHorizontalOnly)
            {
                if (Mathf.Abs(maxHorizontalVelocity) < Mathf.Abs(request.velocity.x))
                    maxHorizontalVelocity = request.velocity.x;
                hasSetHorizontalRequest = true;
            }
            else if (request.mode == VelocityMode.SetVerticalOnly)
            {
                if (Mathf.Abs(maxVerticalVelocity) < Mathf.Abs(request.velocity.y))
                    maxVerticalVelocity = request.velocity.y;
                hasSetVerticalRequest = true;
            }

            return finalVelocity;
        }




        /// <summary>
        /// X軸スティック入力があるかどうかを教えてくれるよ。孫の手的な、あるとベンリな機能。
        /// </summary>
        /// <param name="ctx"></param>
        /// <returns>方向入力中だとTrue</returns>
        public bool IsTiltMoveStick(ref CharacterContext ctx)
        {
            if (Mathf.Abs(ctx.charaCtx.moveInput.x) >= 0.2f) return true;
            else return false;
        }



        /// <summary>
        /// 速度変化をVelocityQueueに詰め込む関数。VelocityModeはAdd、現在速度に加算される。
        /// </summary>
        /// <param name="vX">加算するX軸速度</param>
        /// <param name="vY">加算するY軸速度</param>
        public void PushVelocityRequest(ref CharacterContext ctx, float vX, float vY)
        {
            PushVelocityRequest(ref ctx, new Vector2(vX, vY));
        }
        /// <summary>
        /// 速度変化をVelocityQueueに詰め込む関数。VelocityModeはAdd、現在速度に加算される。
        /// </summary>
        /// <param name="v2">加算する速度</param>
        public void PushVelocityRequest(ref CharacterContext ctx, Vector2 v2)
        {
            VelocityRequest request = new VelocityRequest { velocity = v2, mode = VelocityMode.Add };
            ctx.physics.velocityRequestQueue.Enqueue(request);
        }
        /// <summary>
        /// 速度変化をVelocityQueueに詰め込む関数。VelocityModeによってX軸とY軸どちらを上書きするかを決める。
        /// </summary>
        /// <param name="force">上書きする速度</param>
        /// <param name="mode">VerticalかHorizontalかを選択</param>
        public void PushVelocityRequest(ref CharacterContext ctx, float force, VelocityMode mode)
        {
            if (mode == VelocityMode.SetHorizontalOnly)
                PushVelocityRequest(ref ctx, force, 0, mode);
            if (mode == VelocityMode.SetVerticalOnly)
                PushVelocityRequest(ref ctx, 0, force, mode);
        }
        /// <summary>
        /// 速度変化をVelocityQueueに詰め込む関数。VelocityModeによって加算か上書きかを決める。
        /// </summary>
        /// <param name="vX">X軸速度</param>
        /// <param name="vY">Y軸速度</param>
        /// <param name="mode">加算か上書きかを選択</param>
        public void PushVelocityRequest(ref CharacterContext ctx, float vX, float vY, VelocityMode mode)
        {
            PushVelocityRequest(ref ctx, new Vector2(vX, vY), mode);
        }
        /// <summary>
        /// 速度変化をVelocityQueueに詰め込む関数。VelocityModeによって加算か上書きかを決める。
        /// </summary>
        /// <param name="v2">速度</param>
        /// <param name="mode">加算か上書きかを選択</param>
        public void PushVelocityRequest(ref CharacterContext ctx, Vector2 v2, VelocityMode mode)
        {
            VelocityRequest request = new VelocityRequest { velocity = v2, mode = mode };

            PushVelocityRequest(ref ctx, request);
        }
        /// <summary>
        /// 速度変化をVelocityQueueに詰め込む関数。VelocityModeによって加算か上書きかを決める。
        /// （構造体VelocityRequestの中身はVector2とVelocityModeの２つ。）
        /// </summary>
        /// <param name="request">構造体VelocityRequestの中身はVector2とVelocityModeの２つ。</param>
        public void PushVelocityRequest(ref CharacterContext ctx, VelocityRequest request)
        {
            ctx.physics.velocityRequestQueue.Enqueue(request);
        }



        public void DrawVelocityGizmos(ref CharacterContext ctx)
        {
            Gizmos.color = Color.yellow;
            Vector3 pos = ctx.physics.position;
            Gizmos.DrawRay(pos, (Vector3)ctx.physics.currentVelocity / 2); // 線が長過ぎるので割りました。
        }




    }


}
