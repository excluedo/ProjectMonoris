using UnityEngine;using MonorisEngine.Directors;using MonorisEngine.Core;
using MonorisEngine.MonoBeer;
using MonorisEngine.Defines;


namespace MonorisEngine
{

    public class CameraSystem : MonoBehaviour, ICameraSystem
    {
        [Header("カメラオブジェクト")]
        [SerializeField] private Transform cameraObj;

        [Header("追跡対象")]
        [SerializeField] private Transform target;

        [Header("カメラセッティングSO")]
        [SerializeField] private CameraSetting setting;

        private Rigidbody2D targetRb;
        private Vector3 currentVelocity = Vector3.zero;
        private float currentVerticalOffset;
        private float targetLookAhead = 0;
        private float currentLookAhead = 0;

        Camera cam;

        private void Awake()
        {
            if (cameraObj == null)
            {
                Debug.LogAssertion("⚠️ CameraSystem に カメラオブジェクトがアタッチされていません！");
                return;
            }
            if (setting == null)
            {
                Debug.LogAssertion("⚠️ CameraSystem に カメラ設定SOがアタッチされていません！");
                return;
            }

            cam = cameraObj.GetComponent<Camera>();
        }

        private void Start()
        {
            if (setting == null)
            {
                Debug.LogError("⚠️ メインカメラの CameraSystem に CameraSetting（SO）がセットされていません！");
                Debug.Break();
            }

            // 🌟 target が Null の場合、シーン内のプレイヤーを自動検索してバインド！
            if (target == null)
            {
                // ディレクターのMainPlayerがあればそれをもらう
                var director = Object.FindAnyObjectByType<GameDirector>();
                if (director != null && director.MainPlayer != null)
                {
                    target = director.MainPlayer.GetContext.MyCollider.transform;
                    Debug.Log($"🎦メインカメラより [追跡対象] が存在しないため GameDirectorの 『{target}』 を target に自動バインドしました。");
                }
                else
                {
                    // なければシーン内のオブジェクトを検索
                    var allCharas = Object.FindObjectsByType<CharacterMonoBeer>(
                    FindObjectsInactive.Exclude, FindObjectsSortMode.None);
                    foreach (var c in allCharas)
                    {
                        if (c.name.Contains("PlayerPreview"))
                        {
                            target = c.transform;
                            Debug.Log($"🎦メインカメラより [追跡対象] が存在しないため シーン内の 『{c.name}』 を target に自動バインドしました。");
                            break;
                        }
                    }
                }
            }

            if (target != null) targetRb = target.GetComponent<Rigidbody2D>();

            // ディレクターに登録✨️
            if (GameDirector.Instance != null)
            {
                GameDirector.Instance.RegisterCameraSystem(this);
            }

        }


        public Camera GetCamera => cam;


        public void SetTarget(Transform newTarget)
        {
            if (newTarget == null)
            {
                Debug.Log($"{this}: Transform newTarget が NULL です。");
            }

            this.target = newTarget;
            this.targetRb = newTarget != null ? newTarget.GetComponent<Rigidbody2D>() : null;
        }



        public void CameraTick(float dt)
        {
            // ターゲットまたは Rigidbody2D が null または Destroy(Missing) 状態なら完全にスルー
            if (target == null || targetRb == null || !targetRb) return;

            // 横方向のカメラ移動
            if (targetRb.linearVelocity.x > 0.01f) // 向きの判定
            {
                targetLookAhead = setting.lookAheadDistance;
            }
            else if (targetRb.linearVelocity.x < -0.01f)
            {
                targetLookAhead = -setting.lookAheadDistance;
            }
            else
            {
                // targetLookAhead = 0;    /* 止まっているときは中央に戻る */
            }

            currentLookAhead = Mathf.MoveTowards(currentLookAhead, targetLookAhead, dt * setting.lookAheadSpeed);


            // 落下時のカメラ移動
            float targetVerticalOffset = 0;
            if (targetRb.linearVelocity.y < setting.fallOffsetStartSpeed)
            {
                targetVerticalOffset = setting.fallOffset;
            }
            currentVerticalOffset = Mathf.MoveTowards(
                currentVerticalOffset, targetVerticalOffset, dt * setting.verticalOffsetSpeed
                );


            // 最終的な目的地を計算
            Vector3 targetPosition = new Vector3(
                target.position.x + setting.offset.x + currentLookAhead,
                target.position.y + setting.offset.y + currentVerticalOffset,
                cameraObj.position.z
            );


            // カメラ移動実施
            cameraObj.position = Vector3.SmoothDamp(
                cameraObj.position,
                targetPosition,
                ref currentVelocity,
                setting.smoothTime,
                Mathf.Infinity,
                Time.unscaledDeltaTime
             );

        }

        // End Of Class
    }

    // End Of Name Space
}