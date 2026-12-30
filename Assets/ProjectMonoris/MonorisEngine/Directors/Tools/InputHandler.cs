using UnityEngine;
using UnityEngine.InputSystem;
using MonorisEngine.Directors;
using MonorisEngine.Core;


namespace MonorisEngine.Directors.Tools
{

    public class InputHandler : IInput
    {
        GameDirector instance;

        PlayerInput playerInput;

        readonly InputAction moveTrigger;
        readonly InputAction scopeTrigger;
        readonly InputAction jumpButton;
        readonly InputAction dodgeButton;
        readonly InputAction attackButton;
        readonly InputAction smashButton;
        readonly InputAction specialButton;
        readonly InputAction guardButton;
        readonly InputAction flareButton;
        readonly InputAction gearButton;


        public InputHandler(GameDirector _instance, PlayerInput _input)
        {
            instance = _instance;
            playerInput = _input;

            moveTrigger = playerInput.actions["Move"];
            scopeTrigger = playerInput.actions["Scope"];
            jumpButton = playerInput.actions["Jump"];
            dodgeButton = playerInput.actions["Sprint"];
            attackButton = playerInput.actions["Attack"];
            smashButton = playerInput.actions["Smash"];
            specialButton = playerInput.actions["Special"];
            guardButton = playerInput.actions["Guard"];
            flareButton = playerInput.actions["Flare"];
            gearButton = playerInput.actions["Gear"];

            OnEnable();
        }


        public void OnEnable()
        {
            moveTrigger.performed += OnMove;
            moveTrigger.canceled += OnMove;
            scopeTrigger.performed += OnScope;
            scopeTrigger.canceled += OnScope;

            jumpButton.performed += OnJump;
            jumpButton.canceled += OnJump;
            dodgeButton.performed += OnDodge;
            dodgeButton.canceled += OnDodge;

            attackButton.performed += OnAttack;
            attackButton.canceled += OnAttack;
            smashButton.performed += OnSmash;
            smashButton.canceled += OnSmash;
            specialButton.performed += OnSpecial;
            specialButton.canceled += OnSpecial;

            guardButton.performed += OnGuard;
            guardButton.canceled += OnGuard;
            flareButton.performed += OnFlare;
            flareButton.canceled += OnFlare;
            gearButton.performed += OnGear;
            gearButton.canceled += OnGear;
        }

        public void OnDisable()
        {
            moveTrigger.performed -= OnMove;
            moveTrigger.canceled -= OnMove;

            scopeTrigger.performed -= OnScope;
            scopeTrigger.canceled -= OnScope;

            jumpButton.performed -= OnJump;
            jumpButton.canceled -= OnJump;

            dodgeButton.performed -= OnDodge;
            dodgeButton.canceled -= OnDodge;

            attackButton.performed -= OnAttack;
            attackButton.canceled -= OnAttack;

            smashButton.performed -= OnSmash;
            smashButton.canceled -= OnSmash;

            specialButton.performed -= OnSpecial;
            specialButton.canceled -= OnSpecial;

            guardButton.performed -= OnGuard;
            guardButton.canceled -= OnGuard;

            flareButton.performed -= OnFlare;
            flareButton.canceled -= OnFlare;

            gearButton.performed -= OnGear;
            gearButton.canceled -= OnGear;
        }

        void OnMove(InputAction.CallbackContext con)
        {
            instance.input.moveInput = con.ReadValue<Vector2>();
        }
        void OnScope(InputAction.CallbackContext con)
        {
            instance.input.scopeInput = con.ReadValue<Vector2>();
        }
        void OnJump(InputAction.CallbackContext con)
        {
            if (con.performed) { instance.input.isJumpPress = true; instance.input.isJumpDown = true; }
            if (con.canceled) { instance.input.isJumpPress = false; instance.input.isJumpRelease = true; }
        }
        void OnDodge(InputAction.CallbackContext con)
        {
            if (con.performed) { instance.input.isDodgePress = true; instance.input.isDodgeDown = true; }
            if (con.canceled) { instance.input.isDodgePress = false; instance.input.isDodgeRelease = true; }
        }
        void OnAttack(InputAction.CallbackContext con)
        {
            if (con.performed) { instance.input.isAttackPress = true; instance.input.isAttackDown = true; }
            if (con.canceled) { instance.input.isAttackPress = false; instance.input.isAttackRelease = true; }
        }
        void OnSmash(InputAction.CallbackContext con)
        {
            if (con.performed) { instance.input.isSmashPress = true; instance.input.isSmashDown = true; }
            if (con.canceled) { instance.input.isSmashPress = false; instance.input.isSmashRelease = true; }
        }
        void OnSpecial(InputAction.CallbackContext con)
        {
            if (con.performed) { instance.input.isSpecialPress = true; instance.input.isSpecialDown = true; }
            if (con.canceled) { instance.input.isSpecialPress = false; instance.input.isSpecialRelease = true; }
        }
        void OnGuard(InputAction.CallbackContext con)
        {
            if (con.performed) { instance.input.isGuardPress = true; instance.input.isGuardDown = true; }
            if (con.canceled) { instance.input.isGuardPress = false; instance.input.isGuardRelease = true; }
        }
        void OnFlare(InputAction.CallbackContext con)
        {
            if (con.performed) { instance.input.isFlarePress = true; instance.input.isFlareDown = true; }
            if (con.canceled) { instance.input.isFlarePress = false; instance.input.isFlareRelease = true; }
        }
        void OnGear(InputAction.CallbackContext con)
        {
            if (con.performed) { instance.input.isGearPress = true; instance.input.isGearDown = true; }
            if (con.canceled) { instance.input.isGearPress = false; instance.input.isGearRelease = true; }
        }

    }


}
