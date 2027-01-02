using MonorisEngine.Defines;

namespace MonorisEngine.Core
{
    public class CharacterParameter : IParameter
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

        public CharacterParameter(ref CharacterContext ctx)
        {
            param = ctx.MyStats.baseParam;
            
            // 配列の中身のコピー（※参照渡しにはしない）
            var arr = ctx.MyStats.baseParam.ailmentResistMult_Arr;
            ailmentResistMult_Arr = (float[])arr.Clone();
            
            // 最大値の代入
            SetStatus(StatusType.STR, param.STR); 
            SetStatus(StatusType.AGI, param.AGI); 
            SetStatus(StatusType.DEX, param.DEX); 
            SetStatus(StatusType.INT, param.INT); 
            SetStatus(StatusType.VIT, param.VIT); 
            SetStatus(StatusType.LUK, param.LUK); 
            SetGauge(GaugeType.HP, param.maxHP);
            SetGauge(GaugeType.Stamina, param.maxStamina);
            SetGauge(GaugeType.Break, param.maxHP * param.brokenEnterHPMult);
            SetGauge(GaugeType.Special, param.maxSpecialGauge);
            SetGauge(GaugeType.Guard, param.maxGuardGauge);
            SetGauge(GaugeType.Anger, param.maxAngerGauge);
            
            // 状態異常耐性値の代入
            for (int i = 0; i < param.ailmentResistMult_Arr.Length; i++)
            {
                SetAilmentResistMult(i, param.ailmentResistMult_Arr[i]);
            }
        }
        

        public void ResetAllStatusAndGauge(ref CharacterContext ctx)
        {
            param = ctx.MyStats.baseParam;
            STR =  param.STR;
            AGI = param.AGI;
            DEX = param.DEX;
            INT = param.INT;
            VIT = param.VIT;
            LUK = param.LUK;
            maxHP = param.maxHP;
            maxStamina = param.maxStamina;
            maxBreakGauge = param.maxHP * param.brokenEnterHPMult;
            maxSpecialGauge = param.maxSpecialGauge;
            maxGuardGauge = param.maxGuardGauge;
            maxAngerGauge = param.maxAngerGauge;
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

        public float GetMaxGaugeValue(GaugeType type)
        {
            float maxValue = type switch
            {
                GaugeType.HP => param.maxHP,
                GaugeType.Stamina => param.maxStamina,
                GaugeType.Special => param.maxSpecialGauge,
                GaugeType.Break => param.maxHP * param.brokenEnterHPMult,
                GaugeType.Guard => param.maxGuardGauge,
                GaugeType.Anger => param.maxAngerGauge,
                _ => none
            };
            
            return maxValue;
        }

        public void SetMaxGaugeValue(GaugeType type, float value)
        {
            switch(type)
            {
                case GaugeType.HP: maxHP = value; break;
                case GaugeType.Stamina: maxStamina = value; break;
                case GaugeType.Special: maxSpecialGauge = value; break;
                case GaugeType.Break: maxBreakGauge = value; break;
                case GaugeType.Guard: maxGuardGauge = value; break;
                case GaugeType.Anger: maxAngerGauge = value; break;
                case GaugeType.None:
                default:
                    break;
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


// End Of Name Space
}