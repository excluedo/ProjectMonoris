using UnityEngine;


namespace MonorisEngine.Defines
{

    [CreateAssetMenu(fileName = "BattleUIPreferences", menuName = "Preferences/BattleUIPreferences")]
    public class BattleUIPreferences : ScriptableObject
    {
        public float comboTimeout;
        public int maxChargedStocks;
        public int stockGainHitCount;
    }


}
