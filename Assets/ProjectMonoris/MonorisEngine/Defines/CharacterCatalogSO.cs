using UnityEngine;
using System.Collections.Generic;
using Sirenix.OdinInspector;

namespace MonorisEngine.Defines
{
    [CreateAssetMenu(fileName = "CharacterCatalog", menuName = "MonorisEngine/Character Catalog")]
    public class CharacterCatalogSO : ScriptableObject
    {
        [Searchable]
        public List<CharacterDataSO> characterList = new List<CharacterDataSO>();

        public CharacterDataSO GetCharacterById(int id)
        {
            return characterList.Find(c => c.id == id);
        }

        // End Of Class
    }

    // End Of Name Space
}