using UnityEngine;using System.Collections.Generic;
using Sirenix.OdinInspector;
using MonorisEngine.Defines;
using MonorisEngine.Controllers;
using MonorisEngine.Logic;
using System;

namespace MonorisEngine.Core
{

    public class CharacterStatusAuthority : IStatusAuthority
    {
        public List<ActionType> disableAction_List {get; private set;} // 禁止アクションリスト
        public Dictionary<DelayAppliedActionType, float> 
            delayedAction_ToPerFrame_Dict {get; private set;}
        
        
        public CharacterStatusAuthority(ref CharacterContext ctx)
        {

        }


        void DisableAction(ActionType type, int key)
        {
            
        }

        void DelayApply(DelayAppliedActionType type, float perFrame, int key)
        {
            
        }

        
        
        
        void OnHappyDelete(ref CharacterContext ctx)
        {
        }

        // End Of Class
    }

    public enum DelayAppliedActionType
    {
        Attacking, GunAim, Bullet, StandingUp, Refreshing, RefreshEnter,  
    }
    
// End Of Name Space
}
