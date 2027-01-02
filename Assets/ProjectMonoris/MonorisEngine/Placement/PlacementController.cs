using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;

namespace MonorisEngine.Controllers
{

    public class PlacementController : MonoBehaviour
    {
        [Header("キャラクター設定SO")]
        [SerializeField] CharacterStatsSO stats;

        [Header("キャラクターのスプライト")]
        [SerializeField] SpriteRenderer sprite;

        [Header("キャラクターのCharacterHealth")]
        [SerializeField] IHealth health;

        [Header("キャラクターのコライダー（衝突判定）")]
        [SerializeField] Collider2D myCollider;

        [Header("自分の当たり判定（攻撃を受ける）コライダー")]
        [SerializeField] Collider2D myHitBox;

        [Header("攻撃設定")]
        [SerializeField] AttackSet myAttackSet;

        [Header("攻撃判定の中点となるオブジェクト")]
        [SerializeField] Transform attackPoint;

        [Header("自分のレイヤー")]
        [SerializeField] LayerMask myLayer;

        [Header("空中にいるときの自分のレイヤー")]
        [SerializeField] LayerMask myFlyingLayer;

        [Header("エアリアル被弾中の自分のレイヤー")]
        [SerializeField] LayerMask myLaunchingLayer;

        [Header("無敵時の自分のレイヤー")]
        [SerializeField] LayerMask myInvincibleLayer;

        [Header("敵のレイヤー")]
        [SerializeField] LayerMask enemyLayer;

        [Header("空中にいるときの敵のレイヤー")]
        [SerializeField] LayerMask enemyFlyingLayer;

        [Header("無敵時の敵のレイヤー")]
        [SerializeField] LayerMask enemyInvincibleLayer;

        [Header("エアリアル被弾中の敵のレイヤー")]
        [SerializeField] LayerMask enemyLaunchingLayer;

        [Header("自分の設置攻撃プレハブのレイヤー")]
        [SerializeField] LayerMask playerPlacementLayer;

        [Header("敵の設置攻撃プレハブのレイヤー")]
        [SerializeField] LayerMask enemyPlacementLayer;

        [Space(20)]
        [Header("自分のRigidbody2D")]
        [SerializeField] Rigidbody2D rb;

        [Space(20)]
        [Header("接地判定の設定")]
        //[SerializeField] float groundCheckRadius = 0.2f;
        [SerializeField] LayerMask groundLayer;

        [Space(20)]
        [Header("アタックデータ用タイムライン")]
        [SerializeField] UnityEngine.Playables.PlayableDirector playableDirector;



        private void Setup()
        {
            // Directorから登録申請
        }


        // End Of Class
    }

    // End Of Name Space
}
