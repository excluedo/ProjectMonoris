using UnityEngine;
using MonorisEngine.Directors;
using MonorisEngine.Core;

namespace MonorisEngine.Logic
{
    public class GroundAABBRuler : IGroundAABB
    {

        public Collider2D closestGroundCollider;
        public float closestFloorDistanceY;


        // コンストラクタ
        public GroundAABBRuler()
        {

        }


        // プロパティ
        public Collider2D GetClosestFloorCollider => closestGroundCollider;
        public float GetClosestFloorDistanceY => closestFloorDistanceY;
        


        /// <summary>
        /// 接地チェック＋プロパティより一番近い足場までの距離とそのコライダーをゲットできる
        /// </summary>
        /// <returns>接地ならTrue</returns>
        public bool FloorChecker(ref CharacterContext ctx)
        {
            // 変数初期化
            closestGroundCollider = null;
            closestFloorDistanceY = float.PositiveInfinity;
            bool hasGround = false;


            // 壁の全捜索
            foreach (var wall in GameDirector.Instance.StaticWallList)
            {
                // AABBデータ抽出
                Bounds b = wall.bounds;

                float checkDist = ctx.MyStats.movingPref.admitGroundDist; // 接地と認める床上Y距離
                checkDist = ctx.actionCtx.isDodgeOffering ? checkDist + 0.2f : checkDist; // ドッジのときはすこし広げる
                float footWidth = ctx.MyStats.movingPref.footWidth; // 足元の横幅

                // 足元のポジ
                Vector2 pos = ctx.physics.position;
                Vector2 footPos = pos;
                footPos.y -= ctx.physics.localScale.y / 2; // 自分の足元をピポットに

                // 数理ロジックA：横方向の範囲内か？
                if (footPos.x + (footWidth / 2) > b.min.x && footPos.x - (footWidth / 2) < b.max.x)
                {
                    //数理ロジックB：縦方向の比較
                    float underDist = footPos.y - b.max.y; // 足から床までのY距離

                    // 天井よりわずかに上なら接地と断定
                    if (underDist >= -0.2f && underDist <= checkDist)
                    {
                        closestFloorDistanceY = underDist;
                        closestGroundCollider = wall;
                        hasGround = true;
                    }

                    // より近い足場があれば更新
                    if (underDist > 0 && closestFloorDistanceY > underDist)
                    {
                        closestFloorDistanceY = underDist;
                        closestGroundCollider = wall;
                    }
                }
            }

            if (hasGround)
                return true;
            else
                return false;
            
        }



        public Collider2D GetOverlapGround(ref CharacterContext ctx)
        {
            foreach (var wall in GameDirector.Instance.StaticWallList)
            {
                // AABBデータ抽出
                Bounds b = wall.bounds;

                // 自分のAABB
                Bounds myB = ctx.MyCollider.bounds;

                // 横方向の範囲内か？
                if (myB.max.x > b.min.x && myB.min.x < b.max.x)
                {
                    // 縦方向の範囲内か？
                    if (myB.max.y > b.min.y && myB.min.y < b.max.y)
                        return wall; // 壁と重なっている
                }

            }

            return null;

        }
        // End of Class
    }

    // End of Namespace
}
