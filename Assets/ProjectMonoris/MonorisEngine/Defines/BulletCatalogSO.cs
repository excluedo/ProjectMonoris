using UnityEngine;
using System.Collections.Generic;
using Sirenix.OdinInspector;

namespace MonorisEngine.Defines
{
    [CreateAssetMenu(fileName = "NewBulletCatalog", menuName = "MonorisEngine/BulletCatalog")]
    public class BulletCatalogSO : ScriptableObject
    {
        [SerializeField] private List<BulletDataSO> allBulletDataList = new List<BulletDataSO>();

        // 全弾丸の中で、最も画面内同時存在数が大きい数値を返す（＝汎用プールの必要数！）
        public int GetMaxRequiredPoolSize()
        {
            int max = 0;
            foreach (var data in allBulletDataList)
            {
                if (data != null && data.maxOnScreenBullets > max)
                {
                    max = data.maxOnScreenBullets;
                }
            }
            return Mathf.Max(max, 30); // 最低でも30個は確保！みたいな安全柵
        }

        // IDから BulletData を検索
        public BulletDataSO GetBulletDataById(string bulletID)
        {
            return allBulletDataList.Find(data => data.bulletId == bulletID);
        }


        // End Of Class
    }

    // End Of Name Space
}