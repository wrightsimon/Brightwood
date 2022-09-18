using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
[DisallowMultipleComponent]
public class InputController : MonoBehaviour
{
    // declare reference variables
    Actions _input;
    Animator _animator;
    CharacterController _controller;
    Player _player;
    PlayerWeaponController _playerWeaponController;
    public Menu _menu;
    public GameObject MainCamera;
    public GameObject aimCamera;
    public Transform camTrans;

    int isWalkingHash;
    int isRunningHash;
    int weaponDrawnHash;
    int isAimingHash;
    int isJumpingHash;

    public float speed = 6.0f;
    public float rotateSpeed = 1.0f;
    public float runMultiplier = 3.0f;
    public float jumpHeight = 3.0f;
    

    // variables to store player input values
    Vector2 currentMovementInput;
    Vector3 currentMovement;
    Vector3 currentRunMovement;
    Vector3 velocity;
    bool isMovementPressed;
    bool isRunPressed;
    bool isJumpPressed;
    bool isBowDrawn = false;
    bool isAimPressed = false;
    float turnSmoothVelocity;
    float gravity = -9.81f;
    bool IsInteracting;
    public float maxComboTime = 0.2f;
    public float currentComboTime;

    private bool interactBroadcast;

    void Awake()
    {
        // initially set reference variables
        _input = new Actions();
        _animator = GetComponent<Animator>();
        _controller = GetComponent<CharacterController>();
        _player = GetComponent<Player>();
        _playerWeaponController = GetComponent<PlayerWeaponController>();

        // set the parameter hash references
        isWalkingHash = Animator.StringToHash("IsWalking");
        isRunningHash = Animator.StringToHash("IsRunning");
        weaponDrawnHash = Animator.StringToHash("WeaponDrawn");
        isAimingHash = Animator.StringToHash("IsAiming");
        isJumpingHash = Animator.StringToHash("IsJumping");

        // set the player input callbacks
        _input.Player.Move.started += OnMovementInput;
        _input.Player.Move.canceled += OnMovementInput;
        _input.Player.Move.performed += OnMovementInput;
        _input.Player.Run.started += OnRunInput;
        _input.Player.Run.performed += OnRunInput;
        _input.Player.Run.canceled += OnRunInput;
        _input.Player.Jump.started += OnJumpInput;
        _input.Player.Jump.performed += OnJumpInput;
        _input.Player.Jump.canceled += OnJumpInput;
        _input.Player.Aim.started += OnAimInput;
        _input.Player.Aim.canceled += OnAimInput;
        _input.Player.Aim.performed += OnAimInput;
        _input.Player.Dodge.performed += Dodge;
        _input.Player.Attack.performed += Attack;
        _input.Player.DrawSword.performed += DrawSword;
        _input.Player.DrawBow.performed += DrawBow;
        _input.Player.Sheathe.performed += Sheathe;
        _input.Player.Interact.performed += Interact;
        _input.Player.OpenMenu.performed += OpenMenu;

        _input.UI.CloseMenu.performed += CloseMenu;
    }

    void OnEnable()
    {
        _input.Player.Enable();
    }

    void OnDisable()
    {
        _input.Player.Disable();
    }

    void Update()
    {
        HandleAnimation();
        HandleGravity();

        if (isMovementPressed) {
            Move(currentMovement);
        }
        if (isJumpPressed) {
            Jump();
        }
        
        currentComboTime -= Time.deltaTime;
        if (currentComboTime <= 0) {
            _animator.SetInteger("comboCounter", 0);
        }
    }

    void OnMovementInput(InputAction.CallbackContext ctx)
    {
        currentMovementInput = ctx.ReadValue<Vector2>();
        currentMovement.x = currentMovementInput.x;
        currentMovement.z = currentMovementInput.y;
        currentRunMovement.x = currentMovementInput.x * runMultiplier;
        currentRunMovement.z = currentMovementInput.y * runMultiplier;
        isMovementPressed = currentMovementInput.x != 0 || currentMovementInput.y != 0;
    }

    void OnRunInput(InputAction.CallbackContext ctx)
    {
        isRunPressed = ctx.ReadValueAsButton();
    }

    void OnJumpInput(InputAction.CallbackContext ctx)
    {
        isJumpPressed = ctx.ReadValueAsButton();
    }

    void OnAimInput(InputAction.CallbackContext ctx)
    {
        isAimPressed = ctx.ReadValueAsButton();
    }

    void HandleAnimation()
    {
        // get parameter values from animator
        bool isWalking = _animator.GetBool(isWalkingHash);
        bool isRunning = _animator.GetBool(isRunningHash);
        bool isAiming = _animator.GetBool(isAimingHash);
        bool isJumping = _animator.GetBool(isJumpingHash);

        if (_animator.GetLayerWeight(1) == 1) 
        {
            isBowDrawn = _animator.GetBool(weaponDrawnHash);
        } else if (_animator.GetLayerWeight(1) < 1) 
        {
            isBowDrawn = false;
        }

        // start walking if movement pressed is true and not already walking
        if (isMovementPressed && !isWalking)
        {
            _animator.SetBool(isWalkingHash, true);
        }
        // stop walking if isMovementPressed is false and currently walking
        if (!isMovementPressed && isWalking)
        {
            _animator.SetBool(isWalkingHash, false);
        }

        // start running if movement is pressed, run is pressed, and not already running
        if (isMovementPressed && isRunPressed && !isRunning)
        {
            _animator.SetBool(isRunningHash, true);
        }

        //stop running if movement or run pressed are false and currently running
        else if ((!isMovementPressed || !isRunPressed) && isRunning)
        {
            _animator.SetBool(isRunningHash, false);
        }

        //Jump if jump is pressed
        if (isJumpPressed)
        {
            _animator.SetBool(isJumpingHash, true);
        }

        // stop jumping if landed
        if (_controller.velocity.y <= 0) {
            _animator.SetBool(isJumpingHash, false);
        }

        // start aiming is aim is pressed
        if (isAimPressed && isBowDrawn)
        {
            _animator.SetBool(isAimingHash, true);
        }

        // stop aiming if aim is released
        if (!isAimPressed)
        {
            _animator.SetBool(isAimingHash, false);
        }
    }

    void HandleGravity() {
        velocity.y += gravity * Time.deltaTime;
        
        if (_controller.isGrounded) {
            velocity.y = -0.5f;
        }

        _controller.Move(new Vector3(0f, velocity.y * Time.deltaTime, 0f));
    }

    void Move(Vector3 direction)
    {
      
        direction = direction.normalized;

        float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + camTrans.eulerAngles.y;
        float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, rotateSpeed);
        transform.rotation = Quaternion.Euler(0f, angle, 0f);

        Vector3 move = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
        if (isRunPressed)
        {
            _controller.Move(move.normalized * speed * runMultiplier * Time.deltaTime);
        }
        else
        {
            _controller.Move(move.normalized * speed * Time.deltaTime);
        }

        _controller.Move(velocity * Time.deltaTime);
        
    }

    void Jump() {
        velocity.y = Mathf.Sqrt(jumpHeight * -3.0f * gravity);
        _controller.Move(new Vector3(0f, velocity.y * Time.deltaTime, 0f));
    }

    void Look(Vector2 direction)
    {

    }

    void Dodge(InputAction.CallbackContext context) 
    {
        _animator.SetTrigger("Roll");
    }

    void Attack(InputAction.CallbackContext context)
    {
        if (_player.target != null)
            _player.LookAtTarget();
        _animator.SetTrigger("Attack");
        if (_playerWeaponController.GetEquippedWeaponInterface() != null) 
            {
                _playerWeaponController.PerformWeaponAttack();
            }
    }

    void Aim()
    {
        if (isAimPressed) {
            aimCamera.SetActive(true);
        } else {
            aimCamera.SetActive(false);
        }
    } 

    void DrawSword(InputAction.CallbackContext ctx)
    {
        if (_animator.GetLayerWeight(2) != 1) {
            Sheathe(ctx);
            _animator.SetLayerWeight(2, 1.0f);
            _animator.SetLayerWeight(0, 0f);
            DrawWeapon();
        }
    }

    void DrawBow(InputAction.CallbackContext ctx)
    {
        if (_animator.GetLayerWeight(1) != 1) {
            Sheathe(ctx);
            _animator.SetLayerWeight(1, 1.0f);
            _animator.SetLayerWeight(0, 0f);
            DrawWeapon();
        }
    }

    void DrawWeapon() {
        if (!_animator.GetBool(weaponDrawnHash)) {
            _animator.SetTrigger("DrawWeapon");
            _animator.SetBool(weaponDrawnHash, true);
        }
    }

    void Sheathe(InputAction.CallbackContext ctx)
    {
        if (_animator.GetBool(weaponDrawnHash))
        {
            _animator.SetTrigger("SheatheWeapon");
            _animator.SetBool(weaponDrawnHash, false);
        }
        _animator.SetLayerWeight(1, 0f);
        _animator.SetLayerWeight(2, 0f);
    }

    void Interact(InputAction.CallbackContext context) {
        if (_player.target != null)
            _player.LookAtTarget();
        IsInteracting = context.ReadValueAsButton();
    }

    public bool getInteractBroadcast() {
        return this.IsInteracting;
    }
    
    public void setInteract(bool newValue) {
        IsInteracting = newValue;
    }

    void OpenMenu(InputAction.CallbackContext context) {
        _menu.OpenMenu();
        SwitchToUI();
    }

    public void SwitchToUI() {
        _input.Player.Disable();
        _input.UI.Enable();
    }

    void CloseMenu(InputAction.CallbackContext context) {
        _menu.CloseMenu();
        SwitchOffUI();
    }

    public void SwitchOffUI() {
        _input.UI.Disable();
        _input.Player.Enable();
    }
}
