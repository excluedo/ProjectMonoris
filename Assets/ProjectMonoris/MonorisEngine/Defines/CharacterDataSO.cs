using UnityEngine;
using MonorisEngine.MonoBeer;

namespace MonorisEngine.Defines
{
    [CreateAssetMenu(fileName ="CharacterData", menuName = "MonorisEngine/Character Data")]
    public class CharacterDataSO : ScriptableObject
    {
        public int id;
        public string charaName;
        public bool isAI; // AI判定
        public TeamType team; // 所属チーム
        public TeamType[] targetTeams; // 攻撃対象

        public int demandTotalBullets; // 白紙弾丸要求数
        public CharacterMonoBeer prefab;
        public Sprite icon;
        [TextArea (3, 8)]
        public string profile;


        // End Of Class
    }

    // End Of Name Space
}