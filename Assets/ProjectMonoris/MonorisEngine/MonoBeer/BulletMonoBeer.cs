using UnityEngine;using MonorisEngine.Core;using MonorisEngine.Defines;
using MonorisEngine.Controllers;

namespace MonorisEngine.MonoBeer
{

    public class BulletMonoBeer : MonoBehaviour, IBulletMonoBeer
    {

        BulletContext bulletCtx;
        IBulletController bulletController;

        [Header("バレット自身のレイヤー")]
        [SerializeField] LayerMask myLayer;

        [Header("バレットが攻擊する対象")]
        [SerializeField] TeamType targetTeam;

        [Header("障害物と認識するレイヤー")]
        [SerializeField] LayerMask abstacleLayer;

        [Header("バレットの Sprite Renderer")]
        [SerializeField] Sprite sprite;

        public IBulletController GetBulletController => bulletController;
        public GameObject GetMyObject => this.gameObject;

        public void Setup()
        {
            bulletCtx = new BulletContext();
            CreateBulletSystems.CreateSystems(ref bulletCtx, this);
            bulletController = bulletCtx.Systems.BulletController;
        }

        // プロパティ
        public ref BulletContext GetBulletContext => ref bulletCtx;

        public void PlayControllerTickMethod(float dt)
        {
            // コントローラーが未生成なら、即座に構築！
            if (bulletController == null)
            {
                Setup();
            }

            if (bulletController != null)
            {
                bulletCtx.dt = dt;
                bulletController.Tick(ref bulletCtx);
            }
        }


        public void ChangeMySprite(Sprite sprite)
        {

        }

        public void ChangeMyRotation(float angleDeg)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, angleDeg);
        }


        public void ChangeMyLocalScale(Vector2 newScale)
        {

        }


        public void ChangeMyPosition(Vector2 changePos)
        {

        }


        public void ChangeMyWorldPosition(Vector2 position)
        {
            transform.position = position;
        }


        public void ShadingPrefab(GameObject _prefab, Vector2 position, int facingDir)
        {

        }


        public void SetActive()
        {

        }


        public void SetInactive()
        {


        }


        public void HappyDelete()
        {

        }


#if UNITY_EDITOR

        void OnDrawGizmos()
        {
            if (!Application.isPlaying || !bulletCtx.isAlive || bulletCtx.bulletData == null) return;

            // 弾本体の当たり判定（AABB）
            Gizmos.color = Color.cyan;
            Vector3 boxSize = new Vector3(bulletCtx.bulletData.boxSize, bulletCtx.bulletData.boxSize, 0f);
            Gizmos.DrawWireCube(transform.position, boxSize);

            // 爆発範囲の可視化（設定されている場合）
            if (bulletCtx.bulletData.isExprosive && bulletCtx.bulletData.explosionRadius > 0f)
            {
                Gizmos.color = new Color(1f, 0.4f, 0f, 0.7f); // オレンジ色
                Gizmos.DrawWireSphere(transform.position, bulletCtx.bulletData.explosionRadius);
            }
        }

#endif

        // End Of Class
    }

    // End Of Name Space
}