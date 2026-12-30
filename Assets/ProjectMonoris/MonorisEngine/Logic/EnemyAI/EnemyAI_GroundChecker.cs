using UnityEngine;
using MonorisEngine.Directors;
using MonorisEngine.Core;
using MonorisEngine.Defines;
using MonorisEngine.Physics;



namespace MonorisEngine.Logic.EnemyAI
{
    public class EnemyAI_GroundChecker : IAI_GroundChecker
    {

        EnemyAISetting pref;
        int cliffDirection;

        public EnemyAI_GroundChecker(ref CharacterContext ctx)
        {
            if (ctx.MyAIBehavior.enemyPhases.Length > 0)
                pref = ctx.MyAIBehavior.enemyPhases[0].aiSetting;
        }


        public void CheckGroundForward(ref CharacterContext ctx)
        {
            if (!ctx.state.isGrounded)
            {
                ctx.enemyAI.isNearCliff = false;
                ctx.enemyAI.isOnCliff = false;
                ctx.enemyAI.isBrakingOnNearCliff = false;
                return;
            }

            // すでに崖をみつけているか、崖際だったらリターン
            if (ctx.enemyAI.isNearCliff || ctx.enemyAI.isOnCliff)
            {
                // キャラが逆方向を向いたら崖検知再開
                if (ctx.enemyAI.isNearCliff && ctx.charaCtx.characterDirection != cliffDirection)
                    ctx.enemyAI.isNearCliff = false;
                else
                {
                    return;
                }
            }

            // // // 現在速度から数フレーム先の地点を予測し、真下に向かってAABB判定！（接地の先読み）

            // スキャン開始地点と下方向への移動ベクトル
            Vector2 velocityX = ctx.physics.currentVelocity;
            float localx = ctx.charaCtx.characterDirection < 0 ? -ctx.physics.localScale.x : ctx.physics.localScale.x;
            Vector2 localxVec = new Vector2(localx * 0.5f, 0);
            Vector2 anchor = (Vector2)ctx.physics.position - localxVec + (velocityX * pref.cliffDetectionTime / 60.0f);

            float localy = ctx.physics.localScale.y;
            Vector2 searchDist = (Vector2.down * localy * 2.0f);
            searchDist -= new Vector2(0, localy * 0.5f * pref.enemyRank.braveMult); // 勇敢なら余裕で飛び降りる、マイナスなら臆病になる

            // スキャン用の小さな箱を作成
            Bounds scanAABB = new Bounds(anchor, new Vector3(0.01f, 0.01f, 0f));

            float minHitDist = float.MaxValue;
            //Vector2 hitNorman = Vector2.zero;
            bool hasGround = false;
            BoxCollider2D hitWall = null;

            // 壁リストに対してSweepAABB（未来予知）
            foreach(var wall in GameDirector.Instance.StaticWallList)
            {
                if (AABBCalculator.SweepAABB(
                    scanAABB, searchDist, wall.bounds, out float dist, out Vector2 normal))
                {
                    if (dist < minHitDist)
                    {
                        minHitDist = dist;
                        //hitNorman = normal;
                        hasGround = true;
                        hitWall = wall;
                    }
                }
            }

            if (hasGround && hitWall != null)
            {
                // 衝突時間比率から、地面に衝突した瞬間のポジションを取得
                ctx.enemyAI.groundPos = anchor + (searchDist * minHitDist);
            }
            else
            {
                // 床がなかった　＝　崖っぷち！
                cliffDirection = ctx.charaCtx.characterDirection;
                ctx.enemyAI.isNearCliff = true;
                ctx.enemyAI.cliffEdgePos = anchor + searchDist;
            }
            
        }

        // End Of Class
    }

    // End Of Name Space
}
