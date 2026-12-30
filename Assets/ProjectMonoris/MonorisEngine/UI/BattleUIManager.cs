using UnityEngine;using UnityEngine.UI;using TMPro;
using MonorisEngine.Core;
using MonorisEngine.Defines;


namespace MonorisEngine.UI
{

    public class BattleUIManager : IBattleUI
    {
        //[Header("SO : BattleUIPreferences")]
        //[SerializeField] BattleUIPreferences pref;

        //[Header("コンボ表示")]
        //[SerializeField] TextMeshProUGUI comboText;
        BattleUIPreferences battleUIPref;
        TextMeshProUGUI comboText;
        TextMeshProUGUI logicalDPSText;
        TextMeshProUGUI physicalDPSTest;

        // 🔴 Physical DPS 用のポケット
        float physicalDamageSum = 0f;
        float physicalTimer = 0f;
        bool isPhysicalMeasuring = false;

        // 🔵 Logical DPS 用のポケット（空振りでも最速コンボ火力を測る！）
        float logicalDamageSum = 0f;
        float logicalTimer = 0f;
        int logical60FrameCounter = 0; // 60フレーム攻擊が無ければDPS計測しますぞー
        bool isLogicalMeasuring = false;
        

        int currentCombo = 0;
        float comboTimer = 0.0f;

        Image[] stockIcons;
        Color activeColor = Color.white;
        Color inactiveColor = new Color(1, 1, 1, 0.3f);
        int currentStocks = 0;

        Image specialGaugeImage;
        float currentSpecialGauge = 0.0f;
        float maxSpecialGauge = 100.0f;





        public BattleUIManager(BattleUIPreferences _Pref, TextMeshProUGUI _text,
            TextMeshProUGUI _logicalText, TextMeshProUGUI _physicalText,
            Image[] _icon, Image _sgi)
        {
            battleUIPref = _Pref;
            comboText = _text;
            logicalDPSText = _logicalText;
            physicalDPSTest = _physicalText;

            stockIcons = _icon;
            specialGaugeImage = _sgi;

            ResetCombo();
            UpdateStockUI();
            UpdateGaugeUI();
        }




        public void tick(float dt)
        {
            if (currentCombo > 0)
            {
                comboTimer -= dt;
                if (comboTimer <= 0)
                {
                    ResetCombo();
                    ResetPhysicalDPS();
                }
            }

            if (isPhysicalMeasuring)
            {
                physicalTimer += dt;
                float pDPS = physicalTimer > 0 ? (physicalDamageSum / physicalTimer) : 0f;
                physicalDPSTest.text = $"P-DPS : {pDPS:F1}"; // UIに描画
            }

            if (isLogicalMeasuring)
            {
                logicalTimer += dt;
                float lDPS = logicalTimer > 0 ? (logicalDamageSum / logicalTimer) : 0f;
                logicalDPSText.text = $"L-DPS : {lDPS:F1}"; // UIに描画
            }
        }


        public void UpdateDPSContext(ref CharacterContext ctx)
        {
            // 攻擊が始まった瞬間（isAttacking=true）LogicalDPSの計算をキック！
            if (ctx.state.isAttacking)
            {
                if (!isLogicalMeasuring)
                {
                    isLogicalMeasuring = true;
                    logicalTimer = 0f;
                    logicalDamageSum = 0f;
                }

                logical60FrameCounter = 60; // 攻擊・コンボ中は60F猶予をキープ
            }
            else if (isLogicalMeasuring)
            {
                // 攻擊が終わったら、毎フレーム猶予を減算
                logical60FrameCounter--;
                if (logical60FrameCounter <= 0)
                {
                    ResetLogicalDPS(); // 60フレーム攻擊がなければ終了！
                }
            }

            // 最新の計算結果をコンテキストにアタッチ
            float currentPDPS = physicalTimer > 0 ? (physicalDamageSum / physicalTimer) : 0f;
            float currentLDPS = logicalTimer > 0 ? (logicalDamageSum / logicalTimer) : 0f;
            ctx.battleCtx.physicalDPS = isPhysicalMeasuring ? currentPDPS : 0f;
            ctx.battleCtx.logicalDPS = isLogicalMeasuring ? currentLDPS : 0f;
        }




        // 攻擊がヒットしたとき（AttackLogic等からOnHitEnemyが呼ばれたとき）
        public void OnHitEnemy(float specialGaugeGain, int hitSum, float damageDealt)
        {
            // コンボ数を進める
            currentCombo++;
            comboTimer = battleUIPref.comboTimeout;
            comboText.text = currentCombo.ToString() +
                (currentCombo >= 100 ? "Combo!!!" : currentCombo >= 50 ? "Combo!!" : "Combo!");
            comboText.gameObject.SetActive(true);

            // 最初のヒット時に物理DPSタイマーを始動！
            if (!isPhysicalMeasuring)
            {
                isPhysicalMeasuring = true;
                physicalTimer = 0f;
                physicalDamageSum = 0f;
            }

            physicalDamageSum += damageDealt;


            int gainCount = battleUIPref.stockGainHitCount;

            if (gainCount > 0 && currentCombo % gainCount == 0)
            {
                AddChargedStock();
            }

            currentSpecialGauge = Mathf.Clamp(currentSpecialGauge + specialGaugeGain, 0, maxSpecialGauge);
            UpdateGaugeUI();
        }

        // 技を新しく繰り出した瞬間に、Logicalダメージを加算する窓口
        public void AddLogicalDamage(float baseDamage)
        {
            if (isLogicalMeasuring)
            {
                logicalDamageSum += baseDamage;
            }
        }

        private void ResetPhysicalDPS()
        {
            isPhysicalMeasuring = false;
            physicalTimer = 0f;
            physicalDamageSum = 0f;
            physicalDPSTest.text = "P-DPS : 0.0";
        }

        private void ResetLogicalDPS()
        {
            isLogicalMeasuring = false;
            logicalTimer = 0f;
            logicalDamageSum = 0f;
            logicalDPSText.text = "L-DPS : 0.0";
        }

           


        public void AddChargedStock()
        {
            if (currentStocks < battleUIPref.maxChargedStocks)
            {
                currentStocks++;
                UpdateStockUI();
            }
        }

        public bool TryConsumeStock()
        {
            if (currentStocks > 0)
            {
                currentStocks--;
                UpdateStockUI();
                return true;
            }
            return false;
        }




        private void ResetCombo()
        {
            currentCombo = 0;
            comboText.gameObject.SetActive(false);
        }

        private void UpdateStockUI()
        {
            for (int i = 0; i < stockIcons.Length; i++)
            {
                stockIcons[i].color = (i < currentStocks) ? activeColor : inactiveColor;
            }
        }

        private void UpdateGaugeUI()
        {
            specialGaugeImage.fillAmount = currentSpecialGauge / maxSpecialGauge;
        }
    }


}
