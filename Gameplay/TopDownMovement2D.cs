using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Top-down 2D movement for a character, driven by a Rigidbody2D. The Animator is optional.</summary>
[RequireComponent(typeof(Rigidbody2D))]
public class TopDownMovement2D : MonoBehaviour
{
    public float Speed { get; private set; }

    [Header("Movement")]
    [SerializeField] float baseSpeed = 2f;
    [Header("Input")]
    [SerializeField] InputAction movementAction;
    [Header("Animations (optional)")]
    [SerializeField] Animator animator;
    [SerializeField] string horizontalParameter = "Horizontal";
    [SerializeField] string verticalParameter = "Vertical";
    [SerializeField] string idleParameter = "Idle";

    private Rigidbody2D body;
    private Vector2 inputValue;
    private int horizontalHash;
    private int verticalHash;
    private int idleHash;


    void Reset()
    {
        // Default controls, so the script works as soon as it is added: WASD, arrow keys and gamepad stick
        movementAction = new InputAction("Move", InputActionType.Value, expectedControlType: "Vector2");
        movementAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        movementAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");
        movementAction.AddBinding("<Gamepad>/leftStick");

        // Top-down movement does not use gravity or rotation
        Rigidbody2D rigidbody2D = GetComponent<Rigidbody2D>();
        rigidbody2D.gravityScale = 0f;
        rigidbody2D.freezeRotation = true;
    }

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        Speed = baseSpeed;

        if (animator == null)
            animator = GetComponent<Animator>();

        horizontalHash = Animator.StringToHash(horizontalParameter);
        verticalHash = Animator.StringToHash(verticalParameter);
        idleHash = Animator.StringToHash(idleParameter);
    }

    void OnEnable()
    {
        movementAction.Enable();
    }

    void Update()
    {
        inputValue = movementAction.ReadValue<Vector2>();
        UpdateAnimator();
    }

    void FixedUpdate()
    {
        body.MovePosition(body.position + inputValue.normalized * Speed * Time.fixedDeltaTime);
    }

    void OnDisable()
    {
        movementAction.Disable();
    }

    public void SetSpeed(float newSpeed)
    {
        Speed = newSpeed;
    }

    public void ResetSpeed()
    {
        Speed = baseSpeed;
    }

    private void UpdateAnimator()
    {
        if (animator == null)
            return;

        bool isMoving = inputValue.sqrMagnitude > 0f;
        animator.SetBool(idleHash, !isMoving);

        if (!isMoving)
            return;

        Vector2 direction = inputValue.normalized;
        animator.SetFloat(horizontalHash, direction.x);
        animator.SetFloat(verticalHash, direction.y);
    }
}
