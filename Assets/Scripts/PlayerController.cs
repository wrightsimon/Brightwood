using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    Actions _input;
    CharacterController _controller;
    Animator _animator;

    public Transform cam;

    int isWalkingHash;
    int isRunningHash;
    int swordDrawnHash;
    int bowDrawnHash;

    public float speed = 6.0f;
    public float rotateSpeed = 1.0f;
    public float runMultiplier = 3.0f;
    public float gravity = -9.81f;

    Vector2 currentMovementInput;
    Vector3 currentMovement;
    Vector3 currentRunMovement;
    Vector3 velocity;
    bool isMovementPressed;
    bool isRunPressed;
    float turnSmoothVelocity;

    void Awake()
    {
        _input = new Actions();
        _controller = GetComponent<CharacterController>();
        _animator = GetComponent<Animator>();

        isWalkingHash = Animator.StringToHash("IsWalking");
        isRunningHash = Animator.StringToHash("IsRunning");
        swordDrawnHash = Animator.StringToHash("SwordDrawn");
        bowDrawnHash = Animator.StringToHash("BowDrawn");

        _input.Player.Move.started += OnMovementInput;
        _input.Player.Move.canceled += OnMovementInput;
        _input.Player.Move.performed += OnMovementInput;
        _input.Player.Run.started += OnRun;
        _input.Player.Run.canceled += OnRun;
        _input.Player.Look.performed += ctx => Look(ctx.ReadValue<Vector2>());
        _input.Player.Attack.performed += ctx => Attack();
        _input.Player.Aim.performed += ctx => Aim();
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

    void HandleGravity()
    {
        // apply gravity depending on if the character is grounded or not
        if(_controller.isGrounded)
        {
            float groundedGravity = -0.5f;
            currentMovement.y = groundedGravity;
            currentRunMovement.y = groundedGravity;
        } else {
            float gravity = -9.8f;
            currentMovement.y += gravity;
            currentRunMovement.y += gravity;
        }
    }

    void HandleAnimation()
    {
        // get parameter values from animator
        bool isWalking = _animator.GetBool(isWalkingHash);
        bool isRunning = _animator.GetBool(isRunningHash);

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
    }

    void Move(Vector3 direction)
    {
      
            direction = direction.normalized;

            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + cam.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, rotateSpeed);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            Vector3 move = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            _controller.Move(move.normalized * speed * Time.deltaTime);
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
