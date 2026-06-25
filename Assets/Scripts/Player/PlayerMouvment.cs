using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;



public class PlayerMouvment : MonoBehaviour
{
    public float Speed = 5f;
    public float DashSpeed = 15;
    public float DashDuration = 0.15f;
    public float DashCooldown = 0.4f;
    private Rigidbody2D RB;
    private Vector2 MoveInput;

    private InputSystem_Actions InputManager;

    private Animator animator;

    private bool IsDashing = false;
    private bool CanDash = true;

    private Vector2 LastMoveDirection = Vector2.down;


    void Awake()
    {
        RB = GetComponent<Rigidbody2D>();

        animator = GetComponent<Animator>();

        InputManager = new InputSystem_Actions();
        InputManager.Enable();

        InputManager.Player.Move.performed += OnMove;
        InputManager.Player.Move.canceled += OnMove;

        InputManager.Player.Dash.performed += OnDash;


    }

    void OnDisable()
    {
        InputManager.Player.Move.performed -= OnMove;
        InputManager.Player.Move.canceled -= OnMove;

        InputManager.Player.Dash.performed -= OnDash;

        InputManager.Disable();
    }



    void FixedUpdate()
    {

        if (IsDashing)
            return;

        Vector2 movement = MoveInput.normalized;
        RB.linearVelocity = movement * Speed;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        MoveInput = context.ReadValue<Vector2>();

        animator.SetFloat("InputX", MoveInput.x);
        animator.SetFloat("InputY", MoveInput.y);

        if (MoveInput.sqrMagnitude > 0.01f)
        {
            animator.SetBool("IsWalking", true);

            LastMoveDirection = MoveInput.normalized;

            animator.SetFloat("LastInputX", LastMoveDirection.x);
            animator.SetFloat("LastInputY", LastMoveDirection.y);
        }
        else
        {
            animator.SetBool("IsWalking", false);
        }
    }
    public void OnDash(InputAction.CallbackContext context)
    {
        Debug.Log("Dash premuto");
        if (!context.performed)
            return;

        if (!CanDash)
            return;

        Vector2 dashDirection;

        if (MoveInput.sqrMagnitude > 0.01f)
        {
            dashDirection = MoveInput.normalized;
        }
        else
        {
            dashDirection = LastMoveDirection;
        }

        StartCoroutine(DashCoroutine(dashDirection));
    }

    private IEnumerator DashCoroutine(Vector2 dashDirection)
    {
        CanDash = false;
        IsDashing = true;


        animator.SetBool("IsDashing", true);
        animator.SetFloat("DashX", dashDirection.x);
        animator.SetFloat("DashY", dashDirection.y);

        RB.linearVelocity = dashDirection * DashSpeed;

        yield return new WaitForSeconds(DashDuration);

        IsDashing = false;

        animator.SetBool("IsDashing", false);

        yield return new WaitForSeconds(DashCooldown);

        CanDash = true;
    }


}

