using UnityEngine;
using System.Collections.Generic;
using MonorisEngine.Defines;

namespace MonorisEngine.Core
{

    public class ShootingInfo
    {
        public int activeBulletCount;
        public int maxBulletCount;
        public List<GameObject> onScreenBulletList = new();


        /// <summary>
        /// 銃や弾丸データから制限数を初期設定
        /// </summary>
        /// <param name="bulletCount">基本は BulletData の maxOnScreenBullets を入力</param>
        public void SetNewBullet(int bulletCount)
        {
            activeBulletCount = 0;
            maxBulletCount = bulletCount;
            onScreenBulletList.Clear();
        }

        public bool CheckCanShoot()
        {
            return !(activeBulletCount >= maxBulletCount);
        }

        /// <summary>
        /// 新しい弾を発射登録する（上限チェック付き）
        /// </summary>
        /// <param name="bullet">バレットオブジェクト</param>
        /// <returns></returns>
        public bool IncreaseNewBullet(GameObject bullet)
        {
            // すでに上限に達していたら発射拒否
            if (activeBulletCount >= maxBulletCount)
            {
                activeBulletCount = maxBulletCount;
                return false;
            }

            activeBulletCount++;
            onScreenBulletList.Add(bullet);
            return true;
        }

        /// <summary>
        /// 弾が着弾・画面外で消滅した時の解除処理
        /// </summary>
        /// <param name="bullet">バレットオブジェクト</param>
        public void DecreaseBullet(GameObject bullet)
        {
            if (onScreenBulletList.Remove(bullet))
            {
                activeBulletCount = Mathf.Max(activeBulletCount - 1, 0);
            }
        }


        /// <summary>
        /// 一番古くから画面に存在する弾を取得（押し出し消滅用）
        /// </summary>
        /// <returns></returns>
        public GameObject GetMostOldBullet()
        {
            if (onScreenBulletList.Count > 0)
            {
                return onScreenBulletList[0]; // Listの先頭(index 0)が自動的に一番古い弾になります
            }

            return null;
        }

        // End Of Class
    }

    // End Of Name Space
}