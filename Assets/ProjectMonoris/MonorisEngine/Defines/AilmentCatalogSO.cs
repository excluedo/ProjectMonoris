using UnityEngine;
using System.Collections.Generic;
using Sirenix.OdinInspector;

namespace MonorisEngine.Defines
{
    [CreateAssetMenu(fileName = "AilmentCatalog", menuName = "MonorisEngine/Ailment Catalog")]
    public class AilmentCatalogSO : ScriptableObject
    {
        [Searchable]
        public List<AilmentDataSO> ailmentList = new();

        public AilmentDataSO GetAilmentById(int id)
        {
            return ailmentList.Find(a => a.id == id);
        }

        // End Of Class
    }

    // End Of Name Space
}