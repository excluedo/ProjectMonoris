using UnityEngine;
using MonorisEngine.Core;
using MonorisEngine.Defines;

namespace MonorisEngine.Logic
{
    public class RefreshLogic : IRefresh
    {

        public bool TryRefresh(ref CharacterContext ctx)
        {
            return true;
        }


        public void RefreshInitialization(ref CharacterContext ctx)
        {

        }


        public void TickRefreshing(ref CharacterContext ctx)
        {

        }


        public void FinalizeRefresh(ref CharacterContext ctx)
        {
            ctx.Systems.Broadcaster.BroadcastActionFinalize(ref ctx, ActionType.Refresh); // 終了通知
        }

        // End Of Class
    }

    // End Of Name Space
}