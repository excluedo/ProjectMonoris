using UnityEngine;

namespace MonorisEngine.Core
{
    public static class ModifierKeyIssuer
    {
        public static int statusShiftModifierKey = 1; // ０はキー未使用判定に使うのでカウントは１からスタート

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Register()
        {
            statusShiftModifierKey = 1;
        }
        
        public static int GetStatusShiftModifierKey()
        {
            return statusShiftModifierKey++;
        }
    }
}