using UnityEngine;using TMPro;using MonorisEngine.Directors;
using MonorisEngine.Core;


namespace MonorisEngine.UI
{
    public class DebugDisplay : IDebugDisplay
    {
#if UNITY_EDITOR

        TextMeshProUGUI _debugText;


        public DebugDisplay(TextMeshProUGUI debugText)
        {
            _debugText = debugText;
        }


        public void UpdateDebugDisplay(ref CharacterContext ctx)
        {
            if (_debugText == null) return;

            string debugInfo =
                $"Layer : {LayerMask.LayerToName(ctx.MyCollider.gameObject.layer)}\n" +
                $"[HP : {ctx.stateOfLive.currentHealth} / {ctx.MyStats.baseParam.maxHP}]\n" +
                $"[Stamina : {ctx.stateOfLive.currentStamina} / {ctx.MyStats.baseParam.maxStamina}]\n" +
                $"State : {ctx.currentState}\n" +
                $"CanAct : {ctx.actionCtx.canAct} CanMove : {ctx.actionCtx.canMove}\n" +
                $"CanPassThroughEnemies : {ctx.battleCtx.canPassThroughEnemies}\n" +
                $"Reserved : {ctx.reservation.reservedAction}\n" +
                $"  AttackData : {ctx.currentAttackData}\n" +
                $"  AttackStep : {ctx.attack.hitIndex}\n" +
                $"  stepFrames : { ctx.attack.currentStepFrame}\n" +
                $"  currentFrame : { ctx.attack.currentTotalFrames}\n" +
                $"  totalAttackFrames : { ctx.attack.totalAttackFrames}\n" +
                $"  AttackFlug : {ctx.state.isAttacking}\n" +
                $"Velocity : {ctx.physics.currentVelocity} Gravity : {ctx.physics.currentGravity}\n" +
                $"Position : ({ctx.physics.position.x}, {ctx.physics.position.y})\n" +
                $"mass : {ctx.physics.mass}\n" +
                $"moveInput : {ctx.charaCtx.moveInput}\n\n" +
                $"Grounded : {ctx.state.isGrounded}\n" +
                $"JumpOffer : {ctx.actionCtx.isJumpOffering} JumpCount : {ctx.actionCtx.currentJumpCount}\n" +
                $"DodgeOffer : {ctx.actionCtx.isDodgeOffering} DodgeInv : {ctx.state.isDodging} " +
                $"CanDodgeInAir : {ctx.actionCtx.canDodgedInAir}\n" +
                $"MovePercentage : [ {(int)(ctx.actionCtx.horizontalMovePercentage * 100)}, " +
                $"{(int)(ctx.actionCtx.verticalMovePercentage * 100)} ]\n" +
                $"DashOffer : {ctx.state.isDashOffering}\n" +
                $"closestFloorDistY : {ctx.Systems.GroundAABB.GetClosestFloorDistanceY}\n\n" +
                
                $"TotalFrame : {GameDirector.Instance.currentTotalFrame}";

            _debugText.text = debugInfo;
        }


        public void UpdateGizmosSelectedDebugDisplay(ref CharacterContext ctx)
        {
            var myCollider = ctx.MyCollider;
            var transform = myCollider.transform;
            var gameObject = myCollider.gameObject;

            // 描画位置（コライダーのてっぺんのちょい上を指定）
            Vector3 labelPosition = myCollider != null ? myCollider.bounds.max : transform.position + Vector3.up * 1.5f;
            labelPosition.y += 0.5f;
            labelPosition.x += 0.5f;

            // 投影するデバッグテキスト
            string aiDebugInfo =
                $"<color=#00FFFF><b>[  {gameObject.name} (AI) ] " +
                $"AI Control = {ctx.isAI}</b></color>\n" +
                $"<color=#FFFF><b>HP:</b></color>{ctx.stateOfLive.currentHealth} / {ctx.MyStats.baseParam.maxHP}\n" +
                $"<color=#FFF><b>Stamina:</b></color>{ctx.stateOfLive.currentStamina} / {ctx.MyStats.baseParam.maxStamina}\n" +
                $"<color=#FFF><b>State:</b></color> {ctx.currentState}\n" +
                 $"<color=#FFF><b>CanMove:</b></color> <color={(ctx.actionCtx.canMove ? "#00FF00" : "#FF0000")}>" +
                 $"{ctx.actionCtx.canMove}</color>  |  <b>CanAct:</b> " +
                 $"<color={(ctx.actionCtx.canAct ? "#00FF00" : "#FF0000")}>{ctx.actionCtx.canAct}</color>\n" +
                $"<color=#FFF><b>Grounded:</b></color><color={(ctx.state.isGrounded ? "#00FF00" : "#FF0000")}>" +
                $"{ctx.state.isGrounded}</color>\n" +
                $"<color=#FFF><b>input:</b></color>{ctx.charaCtx.moveInput}\n" +
                $"<color=#FFF><b>position:</b></color>{ctx.physics.position}\n" +
                $"<color=#FFF><b>FloorDist:</b></color>{ctx.Systems.GroundAABB.GetClosestFloorDistanceY}\n" +
                $"<color=#FFF><b>Velocity:</b></color>{ctx.physics.currentVelocity}\n" +
                $"<color=#FFF><b> Gravity:</b></color>{ctx.physics.currentGravity}\n" +
                $"<color=#FFF><b>Cliff:</b></color> near={ctx.enemyAI.isNearCliff} / on={ctx.enemyAI.isOnCliff}\n" +
                $"<color=#FFF><b>SpriteLocalPosition:</b></color> near={ctx.MySprite.transform.localPosition}\n" +
                $"<color=#FFF><b>Target:</b></color> seen={ctx.enemyAI.isFoundTarget}" +
                $"/dist={Mathf.Sqrt(ctx.enemyAI.sqrDistanceToTarget):F2}";


            // テキストの見た目（スタイル）のセッティング
            GUIStyle style = new GUIStyle();
            style.richText = true; // HTMLタグでの色変え有効
            style.fontStyle = FontStyle.Bold;
            style.fontSize = 11;
            style.normal.textColor = Color.white;

            // ドロップシャドウ
            string shadowText = System.Text.RegularExpressions.Regex.Replace(aiDebugInfo, "<[^>]*>", "");
            GUIStyle shadowStyle = new GUIStyle(style);
            shadowStyle.richText = false; // 影はシンプルに真っ黒
            shadowStyle.normal.textColor = new Color(0f, 0f, 0f, 0.9f);

            // 🌟 【大勝利】上下左右に1.5ピクセルずつずらして、先に「黒いフチ」を描くの！
            float border = 0.015f; // フチの太さ（1.5cm相当のオフセット）
            Vector3[] outlineOffsets = new Vector3[]
            {
                new Vector3(-border, 0f, 0f), // 左
                new Vector3(border, 0f, 0f),  // 右
                new Vector3(0f, -border, 0f), // 下
                new Vector3(0f, border, 0f),  // 上
                
                // 💡 斜め方向も足して「8方向」にすると、もっとクッキリして大勝利なの！
                new Vector3(-border, -border, 0f),
                new Vector3(border, -border, 0f),
                new Vector3(-border, border, 0f),
                new Vector3(border, border, 0f)
            };

            // 8方向すべてに黒文字をレンダリング！
            foreach (var offset in outlineOffsets)
            {
                UnityEditor.Handles.Label(labelPosition + offset, shadowText, shadowStyle);
            }

            // 最後に、ど真ん中にメインのカラフルリッチテキスト
            UnityEditor.Handles.Label(labelPosition, aiDebugInfo, style);
        }

#endif

        // End Of Class
    }


    // End Of Name Space
}


