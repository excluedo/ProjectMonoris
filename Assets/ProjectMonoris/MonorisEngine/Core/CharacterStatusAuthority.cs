using UnityEngine;using System.Collections.Generic;
using Sirenix.OdinInspector;
using MonorisEngine.Defines;
using MonorisEngine.Controllers;
using MonorisEngine.Logic;
using System;
using ADBannerView = UnityEngine.iOS.ADBannerView;

namespace MonorisEngine.Core
{

    public class CharacterStatusAuthority
    {
        BaseParam param;
        CurrentStatusParameter status;
        
        // 状態異常耐性
        [Range(0, 100)] float ailmentResistMult;

        
        public CharacterStatusAuthority(ref CharacterContext ctx)
        {
            status = new CurrentStatusParameter(ref ctx);
            
            // 最大値の代入
            param = ctx.MyStats.baseParam;
            status.SetStatus(StatusType.STR, param.STR); 
            status.SetStatus(StatusType.AGI, param.AGI); 
            status.SetStatus(StatusType.DEX, param.DEX); 
            status.SetStatus(StatusType.INT, param.INT); 
            status.SetStatus(StatusType.VIT, param.VIT); 
            status.SetStatus(StatusType.LUK, param.LUK); 
            status.SetGauge(GaugeType.HP, param.maxHP);
            status.SetGauge(GaugeType.Stamina, param.maxStamina);
            status.SetGauge(GaugeType.Break, param.maxHP * param.brokenEnterHPMult);
            status.SetGauge(GaugeType.Special, param.maxSpecialGauge);
            status.SetGauge(GaugeType.Guard, param.maxGuardGauge);
            status.SetGauge(GaugeType.Anger, param.maxAngerGauge);
            
            ctx.Systems.Broadcaster.OnStatusShift += StatusShift;
            ctx.Systems.Broadcaster.OnGaugeShift += GaugeShift;
            ctx.Systems.Broadcaster.OnHappyDelete += OnHappyDelete;

        }


        void StatusShift(ref CharacterContext ctx, ref StatusShiftNotify notify)
        {
           int baseValue = status.GetStatus(notify.type);
            
           int shiftValue = notify.shiftType switch
           {
               StatusShiftType.Add => Mathf.RoundToInt(baseValue + notify.value),
               StatusShiftType.SetMultiple => Mathf.RoundToInt(baseValue * notify.value),
               _ => baseValue
           };
           
           status.SetStatus(notify.type, shiftValue);
        }
        
        
        void GaugeShift(ref CharacterContext ctx, ref GaugeShiftNotify notify)
        {
            var param = ctx.MyStats.baseParam;
            float baseValue = status.GetGauge(notify.type);
            bool isSet = false;

            switch (notify.shiftType)
            {
                case GaugeShiftType.Add: baseValue = notify.value; break;
                case GaugeShiftType.AddCurrentMultiple: 
            }
            
            float shiftValue = notify.shiftType switch
            {
                GaugeShiftType.Add => notify.value,
                GaugeShiftType.AddCurrentMultiple => status.GetGauge(notify.type) * notify.value,
                GaugeShiftType.AddMaxMultiple => param.
                
                
            };
        }
        
        
        void CaluculateAdd
        

        void OnHappyDelete(ref CharacterContext ctx)
        {
            ctx.Systems.Broadcaster.OnStatusShift -= StatusShift;
            ctx.Systems.Broadcaster.OnGaugeShift -= GaugeShift;
            ctx.Systems.Broadcaster.OnHappyDelete -= OnHappyDelete;
        }



        // End Of Class
    }

    public class CurrentStatusParameter : IStatus
    {
        BaseParam param;
        
        // 基礎能力値
        int none;
        int STR;
        int AGI;
        int DEX;
        int INT;
        int VIT;
        int LUK;

        // 各種ゲージ
        float HP; // HP
        float stamina; // スタミナ
        float breakGauge; // ブレイクゲージ
        float specialGauge; // 必殺ゲージ量
        float guardGauge; // ガードゲージ
        float angerGauge; // 怒りゲージ
        
        float maxHP;
        float maxStamina;
        float maxBreakGauge;
        float maxSpecialGauge;
        float maxGuardGauge;
        float maxAngerGauge;
        
        // 状態異常抵抗値（配列番号と状態異常IDはちゃんと揃えてね✨️）
        float[] ailmentResistMult_Arr; 

        public CurrentStatusParameter(ref CharacterContext ctx)
        {
            param = ctx.MyStats.baseParam;
            
            // 配列の中身のコピー（※参照渡しにはしない）
            var arr = ctx.MyStats.baseParam.ailmentResistMult_Arr;
            ailmentResistMult_Arr = (float[])arr.Clone();
        }

        public void ResetStatus(StatusType type)
        {
            switch (type)
            {
                case StatusType.STR: STR = param.STR; break;
                case StatusType.AGI: AGI = param.AGI; break;
                case StatusType.DEX: DEX = param.DEX; break;
                case StatusType.INT: INT = param.INT; break;
                case StatusType.VIT: VIT = param.VIT; break;
                case StatusType.LUK: LUK = param.LUK; break;
            }
        }

        public void ResetMaxGauge(GaugeType type)
        {
            switch (type)
            {
                case GaugeType.HP: HP = param.maxHP; break;
                case GaugeType.Stamina:  stamina = param.maxStamina; break;
                case GaugeType.Break: breakGauge = param.maxHP * param.brokenEnterHPMult; break;
                case GaugeType.Special: specialGauge = param.maxSpecialGauge; break;
                case GaugeType.Guard: guardGauge = param.maxGuardGauge; break;
                case GaugeType.Anger: angerGauge = param.maxAngerGauge; break;
            }
        }
    
        
        public int GetStatus(StatusType type)
        {
            switch (type)
            {
                case StatusType.STR: return STR;
                case StatusType.AGI: return AGI;
                case StatusType.DEX: return DEX;
                case StatusType.INT: return INT;
                case StatusType.VIT: return VIT;
                case StatusType.LUK: return LUK;
            }

            return none;
        }

        public float GetGauge(GaugeType type)
        {
            switch (type)
            {
                case GaugeType.HP: return HP;
                case GaugeType.Stamina: return stamina;
                case GaugeType.Special: return specialGauge;
                case GaugeType.Break: return breakGauge;
                case GaugeType.Guard: return guardGauge;
                case GaugeType.Anger: return angerGauge;
            }
            
            return none;
        }

        public void SetStatus(StatusType type, int value)
        {
            switch (type)
            {
                case StatusType.STR: STR = value; break;
                case StatusType.AGI: AGI = value; break;
                case StatusType.DEX: DEX = value; break;
                case StatusType.INT: INT = value; break;
                case StatusType.VIT: VIT = value; break;
                case StatusType.LUK: LUK = value; break;
            }
        }

        public void SetGauge(GaugeType type, float value)
        {
            switch(type)
            {
                case GaugeType.HP: HP = value; break;
                case GaugeType.Stamina: stamina = value; break;
                case GaugeType.Special: specialGauge = value; break;
                case GaugeType.Break: breakGauge = value; break;
                case GaugeType.Guard: guardGauge = value; break;
                case GaugeType.Anger: angerGauge = value; break;
            }
        }

        public float GetAilmentResistMult(int ailmentId)
        {
            return ailmentResistMult_Arr[ailmentId];
        }

        public void SetAilmentResistMult(int ailmentId, float value)
        {
            ailmentResistMult_Arr[ailmentId] = value;
        }
        
        // End Of Class
    }


    public class StatusShiftCommandBackup
    {
        StatusShiftNotify statusShiftNotify;
        GaugeShiftNotify gaugeShiftNotify;

        public void SetNotify(StatusShiftNotify notify)
        {
            statusShiftNotify = notify;
        }
        
        public void SetNotify(GaugeShiftNotify notify)
        {
            gaugeShiftNotify = notify;
        }
        
        // End Of Class
    }

// End Of Name Space
}
