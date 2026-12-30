using UnityEngine;using MonorisEngine.Directors;

namespace MonorisEngine.Directors.Tools
{
    /// <summary>
    /// 実行時、Hierarchy に配置されている床・壁（Layer が Ground）のオブジェクトを捜査し、Directorへ登録する
    /// </summary>
    public class EnvironmentBrewer : MonoBehaviour
    {

        [SerializeField] LayerMask groundLayer;

        public static void Brew()
        {
            var instance = Object.FindAnyObjectByType<EnvironmentBrewer>();
            if (instance == null)
            {
                Debug.LogWarning("⚠️　シーンに　EnvironmentBrewer　が配置されていないよ？");
                return;
            }

            var colliders = Object.FindObjectsByType<BoxCollider2D>(FindObjectsSortMode.None);
            foreach (var col in colliders)
            {
                if (((1 << col.gameObject.layer) & instance.groundLayer.value) != 0)
                {
                    GameDirector.Instance.RegisterStaticWall(col);
                }
            }
        }
        // End Of Class
    }
    // End Of Name Space
}
