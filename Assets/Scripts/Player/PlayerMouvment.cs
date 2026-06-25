using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerMouvment : MonoBehaviour
{
    public float Speed = 5f;
    private Rigidbody2D RB;
    private Vector2 MoveInput;

    private InputSystem_Actions InputManager;

    private Animator animator;

    void Awake()
    {
        RB = GetComponent<Rigidbody2D>();

        animator = GetComponent<Animator>();

        InputManager = new InputSystem_Actions();
        InputManager.Enable();

        InputManager.Player.Move.performed += OnMove;
        InputManager.Player.Move.canceled += OnMove;

    }



    void FixedUpdate()
    {
        RB.linearVelocity = MoveInput * Speed;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        animator.SetBool("IsWalking", true);

        if (context.canceled)
        {
            animator.SetBool("IsWalking", false);
            animator.SetFloat("LastInputX", MoveInput.x);
            animator.SetFloat("LastInputY", MoveInput.y);
        }
        MoveInput = context.ReadValue<Vector2>();
        animator.SetFloat("InputX", MoveInput.x);
        animator.SetFloat("InputY", MoveInput.y);
    }
}
