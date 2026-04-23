using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class PlayerMovementRB_AAA : MonoBehaviour
{
    [Header("Input Actions (Input System)")]
    [SerializeField] private InputActionReference moveAction; 
    [SerializeField] private InputActionReference jumpAction; 

    [Header("Movement")]
[SerializeField] private InputActionReference sprintAction;

    [SerializeField] private float acceleration = 30f;

[SerializeField] private float walkSpeed = 3f;
[SerializeField] private float runSpeed = 7f;
    [SerializeField, Range(0f, 1f)] private float airControl = 0.35f;

    [Header("Rotation")]
    [SerializeField] private Transform visual; 
    [SerializeField] private float turnSpeed = 18f;          // visual turn speed
    [SerializeField] private float bodyTurnSpeed = 25f;      // body rotate to camera forward

    [Header("Jump")]
    [SerializeField] private float jumpImpulse = 7f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckExtra = 0.08f;

    [Header("Camera")]
    [SerializeField] private Transform cameraTransform;

    [Header("Animation")]
    [SerializeField] public Animator animator;           
    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    private Rigidbody rb;
    private CapsuleCollider capsule;
    private bool jumpQueued;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        // to lock cursor fbdya
        Cursor.lockState = CursorLockMode.Locked;
    }

IEnumerator Start()
{
    yield return new WaitForFixedUpdate(); // IMPORTANT (not just 1 frame)

    if (PlayerPrefs.HasKey("PlayerResX"))
    {
        float x = PlayerPrefs.GetFloat("PlayerResX");
        float y = PlayerPrefs.GetFloat("PlayerResY");
        float z = PlayerPrefs.GetFloat("PlayerResZ");
        float rotY = PlayerPrefs.GetFloat("PlayerResRotY");

        Vector3 pos = new Vector3(x, y, z);

        rb.position = pos;
        rb.rotation = Quaternion.Euler(0, rotY, 0);

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        PlayerPrefs.DeleteKey("PlayerResX");
        PlayerPrefs.DeleteKey("PlayerResY");
        PlayerPrefs.DeleteKey("PlayerResZ");
        PlayerPrefs.DeleteKey("PlayerResRotY");
    }
}

    private void Update()
    {

        if (!Application.isFocused) return;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnEnable()
    {
        if (sprintAction != null) sprintAction.action.Enable();
        if (moveAction != null) moveAction.action.Enable();

        if (jumpAction != null)
        {
            jumpAction.action.Enable();
            jumpAction.action.performed += OnJumpPerformed;
        }
    }

    private void OnDisable()
    {
        if (sprintAction != null) sprintAction.action.Disable();
        if (jumpAction != null)
            jumpAction.action.performed -= OnJumpPerformed;

        if (moveAction != null) moveAction.action.Disable();
        if (jumpAction != null) jumpAction.action.Disable();
    }
    private void OnJumpPerformed(InputAction.CallbackContext _)
    {
        jumpQueued = true; 
    }

    private void FixedUpdate()
    {
        Vector2 input = moveAction != null ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;

        // camera
        Vector3 moveDir = GetCameraRelativeDirection(input);

        bool grounded = IsGrounded();
        float control = grounded ? 1f : airControl;

        Vector3 currentVel = rb.linearVelocity;

bool isSprinting = sprintAction != null && sprintAction.action.IsPressed();

float currentSpeed = isSprinting ? runSpeed : walkSpeed;

Vector3 targetVelXZ = moveDir * currentSpeed;
        Vector3 desiredVel = new Vector3(targetVelXZ.x, currentVel.y, targetVelXZ.z);
        
        float maxDelta = acceleration * control * Time.fixedDeltaTime;
        rb.linearVelocity = Vector3.MoveTowards(currentVel, desiredVel, maxDelta);

        // Animation 
        if (animator != null)
        {
            Vector3 vel = rb.linearVelocity;
            float speed01 = new Vector2(vel.x, vel.z).magnitude; 
            animator.SetFloat(SpeedHash, speed01);
        }

        //l body dyal player idor ghir mli ikon kayt7rek
        
        if (moveDir.sqrMagnitude > 0.0001f)
            AlignBodyToCamera();

        RotateVisual(moveDir);

        // Jump
        if (jumpQueued && grounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpImpulse, ForceMode.Impulse);
            animator.SetBool("IsJumping", true);
        }

        jumpQueued = false;
        animator.SetBool("IsJumping", !grounded);

        // katmne3 rotat likayji men collision
        rb.angularVelocity = Vector3.zero;
    }
    private void AlignBodyToCamera()
    {
        if (cameraTransform == null) return;

        Vector3 forward = cameraTransform.forward;
        forward.y = 0f;

        if (forward.sqrMagnitude < 0.0001f) return;

        Quaternion target = Quaternion.LookRotation(forward, Vector3.up);
        rb.MoveRotation(Quaternion.Slerp(rb.rotation, target, bodyTurnSpeed * Time.fixedDeltaTime));
    }

    private Vector3 GetCameraRelativeDirection(Vector2 input)
    {
        if (input.sqrMagnitude < 0.0001f)
            return Vector3.zero;

        if (cameraTransform == null)
            return new Vector3(input.x, 0f, input.y).normalized;

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 dir = right * input.x + forward * input.y;
        return dir.normalized;
    }

    private void RotateVisual(Vector3 moveDir)
    {
        if (visual == null) return;
        if (moveDir.sqrMagnitude < 0.0001f) return;

        Quaternion target = Quaternion.LookRotation(moveDir, Vector3.up);
        visual.rotation = Quaternion.Slerp(visual.rotation, target, turnSpeed * Time.fixedDeltaTime);
    }

    private bool IsGrounded()
    {
        float radius = capsule.radius * 0.95f;
        float height = Mathf.Max(capsule.height, radius * 2f);

        Vector3 center = transform.TransformPoint(capsule.center);
        float castDistance = (height * 0.5f - radius) + groundCheckExtra;

        return Physics.SphereCast(
            center,
            radius,
            Vector3.down,
            out _,
            castDistance,
            groundLayer,
            QueryTriggerInteraction.Ignore
        );
    }
}