
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;
    public float gravity = -9.81f;
    public float jumpHeight = 2f;

    [SerializeField]
    private Animator animator;
    [SerializeField, Range(-20f, 20f)]
    [Tooltip("Forward upper-body correction while running. Zero uses the original animation posture.")]
    private float runForwardLean = 8f;

    private CharacterController controller;
    private float verticalVelocity;
    private Transform spine;
    private float runPoseWeight;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        if (animator != null)
        {
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            if (animator.isHuman)
            {
                spine = animator.GetBoneTransform(HumanBodyBones.Spine);
            }
        }
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        Vector3 direction = Vector3.zero;

        // WASD movement
        if (Keyboard.current.wKey.isPressed)
            direction.z += 1;

        if (Keyboard.current.sKey.isPressed)
            direction.z -= 1;

        if (Keyboard.current.aKey.isPressed)
            direction.x -= 1;

        if (Keyboard.current.dKey.isPressed)
            direction.x += 1;

        direction = direction.normalized;

        // Character rotation
        if (direction.magnitude > 0.1f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        // Ground check
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        bool jumped = false;

        // Jump
        if (controller.isGrounded &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            verticalVelocity =
                Mathf.Sqrt(jumpHeight * -2f * gravity);
            jumped = true;
        }

        // Apply gravity
        verticalVelocity += gravity * Time.deltaTime;

        // Move player
        Vector3 movement = direction * moveSpeed;
        movement.y = verticalVelocity;

        controller.Move(movement * Time.deltaTime);
        if (animator != null)
        {
            animator.SetFloat("MoveSpeed", direction.magnitude);
            animator.SetBool("Grounded", !jumped && controller.isGrounded);
        }
    }

    private void LateUpdate()
    {
        if (animator == null || spine == null || !animator.isActiveAndEnabled || Time.deltaTime <= 0f)
        {
            return;
        }

        AnimatorStateInfo current = animator.GetCurrentAnimatorStateInfo(0);
        bool running = current.IsName("Run");
        if (animator.IsInTransition(0))
        {
            running = animator.GetNextAnimatorStateInfo(0).IsName("Run");
        }

        runPoseWeight = Mathf.MoveTowards(runPoseWeight, running ? 1f : 0f, Time.deltaTime * 15f);
        spine.rotation = Quaternion.AngleAxis(runForwardLean * runPoseWeight, transform.right) * spine.rotation;
    }
}
