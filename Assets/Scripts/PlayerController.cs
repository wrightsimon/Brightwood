using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // declare reference variables
    Actions _input;
    CharacterController _controller;
    Animator _animator;
    public Transform camTrans;

    int isWalkingHash;
    int isRunningHash;
    int swordDrawnHash;
    int bowDrawnHash;
    int isAimingHash;

    public float speed = 6.0f;
    public float rotateSpeed = 1.0f;
    public float runMultiplier = 3.0f;
    public float jumpHeight = 3.0f;
    public float gravity = -9.81f;

    // variables to store playyer input values
    Vector2 currentMovementInput;
    Vector3 currentMovement;
    Vector3 currentRunMovement;
    Vector3 velocity;
    bool isMovementPressed;
    bool isRunPressed;
    bool isJumpPressed = false;
    bool isAimPressed = false;
    bool isInteractPressed = false;
    public bool isTouchingInteractable = false;
    float turnSmoothVelocity;

    private bool interactBroadcast;

    void Awake()
    {
        // initially set reference variables
        _input = new Actions();
        _controller = GetComponent<CharacterController>();
        _animator = GetComponent<Animator>();

        // set the parameter hash references
        isWalkingHash = Animator.StringToHash("IsWalking");
        isRunningHash = Animator.StringToHash("IsRunning");
        swordDrawnHash = Animator.StringToHash("SwordDrawn");
        bowDrawnHash = Animator.StringToHash("BowDrawn");
        isAimingHash = Animator.StringToHash("IsAiming");

        // set the player input callbacks
        _input.Player.Move.started += OnMovementInput;
        _input.Player.Move.canceled += OnMovementInput;
        _input.Player.Move.performed += OnMovementInput;
        _input.Player.Run.started += OnRun;
        _input.Player.Run.canceled += OnRun;
        _input.Player.Jump.started += OnJump;
        _input.Player.Jump.canceled += OnJump;
        _input.Player.Jump.performed += OnJump;
        _input.Player.Interact.started += OnInteract;
        _input.Player.Interact.canceled += OnInteract;
        _input.Player.Interact.performed += OnInteract;
        _input.Player.Look.performed += ctx => Look(ctx.ReadValue<Vector2>());
        _input.Player.Attack.performed += ctx => Attack();
        _input.Player.Aim.started += OnAim;
        _input.Player.Aim.canceled += OnAim;
        _input.Player.Aim.performed += OnAim;
        _input.Player.DrawSword.performed += DrawSword;
        _input.Player.DrawBow.performed += DrawBow;
        _input.Player.Sheathe.performed += Sheathe;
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
        HandleInteraction();

        if (isRunPressed)
        {
            Move(currentRunMovement);
        } else if (isMovementPressed) {
            Move(currentMovement);
        }
    }

    void OnMovementInput(InputAction.CallbackContext ctx)
    {
        currentMovementInput = ctx.ReadValue<Vector2>();
        currentMovement.x = currentMovementInput.x;
        currentMovement.z = currentMovementInput.y;
        currentRunMovement.x = currentMovementInput.x * runMultiplier;
        currentRunMovement.y = currentMovementInput.x * runMultiplier;
        isMovementPressed = currentMovementInput.x != 0 || currentMovementInput.y != 0;
    }

    void OnRun(InputAction.CallbackContext ctx)
    {
        isRunPressed = ctx.ReadValueAsButton();
    }

    void OnJump(InputAction.CallbackContext ctx)
    {
        if (_controller.isGrounded)
        {
           
            Debug.Log(currentMovement.y);
            isJumpPressed = ctx.ReadValueAsButton();
            Debug.Log("I'm trying to jump!");
        }
    }

    void OnAim(InputAction.CallbackContext ctx)
    {
        isAimPressed = ctx.ReadValueAsButton();
    }

    void OnInteract(InputAction.CallbackContext ctx)
    {
        isInteractPressed = ctx.ReadValueAsButton();
    }

    void HandleAnimation()
    {
        // get parameter values from animator
        bool isWalking = _animator.GetBool(isWalkingHash);
        bool isRunning = _animator.GetBool(isRunningHash);
        bool isAiming = _animator.GetBool(isAimingHash);
        bool isBowDrawn = _animator.GetBool(bowDrawnHash);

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
            _animator.SetTrigger("Jump");
            _animator.ResetTrigger("Jump");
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

    void HandleInteraction()
    {
        if (isInteractPressed && isTouchingInteractable)
        {
            SetInteractBroadcast(isInteractPressed);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Interactable"))
        {
            isTouchingInteractable = true;
        }
    }

    void SetInteractBroadcast(bool boolean)
    {
        interactBroadcast = boolean;
    }

    public bool GetInteractBroadcast()
    {
        return interactBroadcast; 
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
            
        if (isJumpPressed)
        {
        currentMovement.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        velocity.y += gravity * Time.deltaTime;
        _controller.Move(velocity * Time.deltaTime);
        
    }

    void Look(Vector2 direction)
    {

    }

    void Attack()
    {

    }

    void Aim()
    {

    } 

    void DrawSword(InputAction.CallbackContext ctx)
    {
        if (!_animator.GetBool(bowDrawnHash))
        {
            _animator.SetBool(swordDrawnHash, true);
        }
    }

    void DrawBow(InputAction.CallbackContext ctx)
    {
        if (!_animator.GetBool(swordDrawnHash))
        {
            _animator.SetBool(bowDrawnHash, true);
        }
    }

    void Sheathe(InputAction.CallbackContext ctx)
    {
        if (_animator.GetBool(bowDrawnHash))
        {
            _animator.SetBool(bowDrawnHash, false);
        }
        else if (_animator.GetBool(swordDrawnHash))
        {
            _animator.SetBool(swordDrawnHash, false);
        }
    }
}
