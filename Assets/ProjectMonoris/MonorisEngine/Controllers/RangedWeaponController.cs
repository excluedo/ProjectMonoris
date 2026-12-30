using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;


namespace MonorisEngine.Controllers
{
    public class RangedWeaponController : IRangedWeaponController
    {
        readonly IRangedWeaponMonoBeer myBeer;

        // コンストラクタ
        public RangedWeaponController(ref CharacterContext ctx, IRangedWeaponMonoBeer beer)
        {
            myBeer = beer;
            ctx.equipCtx.rangedWPCon = this; // いつでも簡単に呼び出せるようにコンテキストに詰める
        }


        public bool TryFire()
        {
            return false;
        }

        // End Of Class
    }

    // End Of Name Space
}