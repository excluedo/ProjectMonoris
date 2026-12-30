using UnityEngine;


namespace MonorisEngine.Defines
{
    [CreateAssetMenu(fileName = "NewCameraSettings", menuName = "Camera/CameraSetting")]
    public class CameraSetting : ScriptableObject
    {

        [Header("追従の滑らかさ")]
        public float smoothTime = 0.15f;

        [Header("横方向の先読み")]
       public float lookAheadDistance = 2.0f;
       public float lookAheadSpeed = 2.0f;

        [Header("垂直方向の先読み")]
       public float fallOffset = -2.0f;
       public float verticalOffsetSpeed = 3.0f;
       public float fallOffsetStartSpeed = -1.0f;

        [Header("オフセット")]
       public Vector2 offset = new Vector2(0, 1.0f);


        // End Of Class
    }

    // End Of Name Space
}
