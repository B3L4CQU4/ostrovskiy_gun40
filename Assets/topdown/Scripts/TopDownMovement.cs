using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(Animator))]
public class TopDownMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;

    private Rigidbody2D body;
    private Animator animator;
    private InputAction moveAction;
    private Vector2 direction;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        moveAction = GetComponent<PlayerInput>()
            .actions.FindAction("Move", true);
    }

    private void Update()
    {
        direction = moveAction.ReadValue<Vector2>();
        bool moving = direction != Vector2.zero;
        animator.SetBool("Moving", moving);
        if (!moving)
            return;

        bool horizontal = Mathf.Abs(direction.x) > Mathf.Abs(direction.y);
        animator.SetFloat("FacingX", horizontal ? Mathf.Sign(direction.x) : 0f);
        animator.SetFloat("FacingY", horizontal ? 0f : Mathf.Sign(direction.y));
    }

    private void FixedUpdate()
    {
        body.velocity = direction.normalized * speed;
    }
}
