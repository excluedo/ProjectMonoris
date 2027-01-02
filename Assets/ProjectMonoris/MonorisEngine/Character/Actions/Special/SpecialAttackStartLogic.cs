using UnityEngine;using MonorisEngine.Directors;using MonorisEngine.Core;
using MonorisEngine.Defines;


namespace MonorisEngine.Logic
{
    public class SpecialAttackStartLogic : ISpecialEnter
    {
        readonly AttackSet _attackSet;

        CharacterContext _ctx;
        SpecialAttackType specialAttackType;

        // スタート演出の最低時間（即ボタンを離してもこの時間は待機される）
        [SerializeField] float specialStartupTime;
        float specialStartupCountTimer;

        bool hasSpecialRelease;
        bool hasDodgeDown;
        bool hasJumbDown;
        bool isSpecialStartup;
        bool isStartupEndFrame;

        Vector2 reservedMoveInput;


        public SpecialAttackStartLogic()
        {
            //_hub = components.Hub;
            //_attackSet = attackSet;
            //isSpecialStartup = true;
        }



        public void Tick(ref CharacterContext ctx)
        {
            _ctx = ctx;

            TryBufferInput();

            ProcessOnFrame();
        }



        private void TryBufferInput()
        {
            if (isSpecialStartup) // 発動時の演出時間
            {
                if (_ctx.charaCtx.isSpecialRelease)
                {
                    hasSpecialRelease = true;
                    reservedMoveInput = _ctx.charaCtx.moveInput;
                }
                else if (_ctx.charaCtx.isDodgeDown) hasDodgeDown = true; // ドッジキャンセル先行予約
                else if (_ctx.charaCtx.isJumpDown) hasJumbDown = true; // ジャンプキャンセル先行予約
            }
        }



        private void ProcessOnFrame()
        {
            if (isSpecialStartup)
            {
                specialStartupCountTimer += _ctx.deltaTime;

                if (specialStartupCountTimer >= specialStartupTime)
                {
                    isSpecialStartup = false;
                    isStartupEndFrame = true;
                    specialStartupCountTimer = 0.0f;
                }
            }
            else if (isStartupEndFrame)
            {
                isStartupEndFrame = false;

                if (hasDodgeDown) // ドッジキャンセル先行予約の実行
                {
                    GameDirector.Instance.isSpecialReserved = false;
                    return;
                }
                else if (hasJumbDown) // ジャンプキャンセル先行予約の実行
                {
                    GameDirector.Instance.isSpecialReserved = false;
                    return;
                }
            }
            else if (_ctx.charaCtx.isSpecialRelease || hasSpecialRelease)
            {
                specialAttackType = DeterminSpecialAttack();
                Debug.Log($"specialAttackType = {specialAttackType}");
                // 攻撃実行処理
                _ctx.Systems.Controller.ExecuteSpecialRequest(_ctx, specialAttackType, _attackSet);

                hasSpecialRelease = false;
                GameDirector.Instance.isSpecialReserved = false;
            }
        }




        private SpecialAttackType DeterminSpecialAttack()
        {
            if (_ctx.charaCtx.moveInput.magnitude <= 0.2f)
            {
                return SpecialAttackType.Nt;
            }

            // 【角度の計算】Mathf.Atan2 でラジアンを出して、Mathf.Rad2Deg で「度（-180〜180）」に変換
            float angle;
            if (hasSpecialRelease)
                angle = Mathf.Atan2(reservedMoveInput.y, reservedMoveInput.x) * Mathf.Rad2Deg;
            else
                angle = Mathf.Atan2(_ctx.charaCtx.moveInput.y, _ctx.charaCtx.moveInput.x) * Mathf.Rad2Deg;


            // 0〜360度の方が扱いやすいので、マイナスの角度をプラスに変換する
            if (angle < 0) angle += 360f;

            string rawDirection = angle switch
            {
                >= 45f and < 135f => "HI",
                >= 135f and < 225f => "LEFT",
                >= 225f and < 315f => "LOW",
                _ => "RIGHT"
            };
            Debug.Log($"angle = {angle}");
            Debug.Log($"rawDirection = {rawDirection}");
            float playerDirection = _ctx.charaCtx.characterDirection;

            return rawDirection switch
            {
                "HI" => SpecialAttackType.Hi,
                "LOW" => SpecialAttackType.Lw,
                "RIGHT" => playerDirection > 0.1f ? SpecialAttackType.Fr : SpecialAttackType.Bk,
                "LEFT" => playerDirection > 0.1f ? SpecialAttackType.Bk : SpecialAttackType.Fr,
                _ => SpecialAttackType.Nt
            };
        }

    }


}
