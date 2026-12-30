using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;
using MonorisEngine.Controllers;

namespace MonorisEngine.MonoBeer
{
    /// <summary>
    /// 発射口のTransformや見た目（SpriteRenderer）などのデータ参照を保持する
    /// </summary>
    public class RangedWeaponMonoBeer : MonoBehaviour, IRangedWeaponMonoBeer, IEquipmentModule
    {
        IRangedWeaponController rangedWPCon;

        [Header("--- Transform Shell ---")]
        [SerializeField] private Transform muzzlePos; // 弾の生成位置（発射口）

        [Header("--- Data Reference ---")]
        [SerializeField] private RangedWeaponDataSO weaponData; // 武器パラメータデータSO

        [Header("--- Data Reference ---")]
        [SerializeField] private BulletDataSO bulletData; // 武器パラメータデータSO

        // プロパティ
        public Transform MuzzlePos => muzzlePos;
        public RangedWeaponDataSO WPData => weaponData;
        public BulletDataSO BulletData => bulletData;


        public void Setup(ref CharacterContext ctx)
        {
            gameObject.SetActive(false); // とりあえず隠す（使用時だけONにする）

            // 武器データが存在しなければリターン
            if (weaponData == null)
            {
                return;
            }

            if (muzzlePos == null)
            {
                Debug.Log($"{this}: muzzlePos 未設定のため自身の Transform を muzzlePos に設定します。");
                muzzlePos = transform;
            }

            ctx.equipCtx.rangedWPBeer = this; // いつでも簡単に呼び出せるようにコンテキストに詰める

            // コントローラー作成
            rangedWPCon = new RangedWeaponController(ref ctx, this);
        }


        public void SetActive(bool isActive)
        {
            gameObject.SetActive(isActive);
        }

        public void EquipRangedWeapon(ref CharacterContext ctx)
        {

        }


        // End Of Class
    }

    // End Of Name Space
}