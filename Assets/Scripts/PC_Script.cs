using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PC_Script : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;

    public InputActionAsset inputActionsAsset;
    private InputAction moveAction;
    private InputAction jumpAction;

    private Animator animator;
    private Rigidbody rb;

    private float currentSpeed = 10f;
    public float maxRunSpeed = 6f;      // Your desired top movement speed
    public float acceleration = 8f;     // How quickly your character accelerates
    public float jumpForce = 10f;
    private bool isGrounded = true; // Basic ground check

    private Coroutine speedBoostCoroutine;
    private float speedBoostMultiplier = 1f;

    private Vector3 moveVelocity;
    private Vector3 rideVelocity;
    public bool IsOnLog => rideVelocity != Vector3.zero;

    void OnEnable()
    {
        if (inputActionsAsset == null)
        {
            Debug.LogError("InputActionsAsset is NOT assigned!");
            return;
        }

        InputActionMap gameplayMap = inputActionsAsset.FindActionMap("GamePlay");
        if (gameplayMap != null)
        {
            moveAction = gameplayMap.FindAction("Move");
            jumpAction = gameplayMap.FindAction("Jump");
            if (moveAction != null)
            {
                moveAction.Enable();
                jumpAction.Enable();
                jumpAction.performed += ctx => Jump();
                Debug.Log("Move action found and enabled.");
            }
            else
                Debug.LogError("Move action NOT found in GamePlay Action Map.");
        }
        else
        {
            Debug.LogError("GamePlay Action Map NOT found in InputActionAsset.");
        }
    }

    void OnDisable()
    {
        if (moveAction != null)
            moveAction.Disable();
        if (jumpAction != null)
            jumpAction.Disable();
    }

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        if (animator == null)
            Debug.LogError("Animator component NOT found on this GameObject!");
    }

    void Jump()
    {
        if (isGrounded && rb != null)
        {
            animator.SetTrigger("Jump");
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.contacts.Length > 0)
        {
            isGrounded = true;
        }
    }

    void Update()
    {
        if (moveAction == null || animator == null)
            return;

        // 1. Get input direction
        Vector2 inputVector = moveAction.ReadValue<Vector2>();

        // 2. Build camera-relative directions
        Vector3 camForward = cameraTransform.forward;
        camForward.y = 0f;
        camForward.Normalize();

        Vector3 camRight = cameraTransform.right;
        camRight.y = 0f;
        camRight.Normalize();

        // Movement in world space relative to camera
        Vector3 moveDir = camForward * inputVector.y + camRight * inputVector.x;
        if (moveDir.sqrMagnitude > 1e-4f)
            moveDir.Normalize();

        // 3. Calculate target speed (hold key for max, release for 0)
        float targetSpeed = inputVector.magnitude > 0 ? maxRunSpeed * speedBoostMultiplier : 0f;

        // 4. Smooth speed increase/decrease for progressive animation
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.deltaTime);

        moveVelocity = moveDir * currentSpeed;

        // 5. Move and rotate character
        if (moveDir != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 10f);
        }

        // 6. Set normalized speed for Blend Tree (0=idle, 0.3=walk, 1=run)
        float normalizedSpeed = Mathf.InverseLerp(0f, maxRunSpeed, currentSpeed);
        animator.SetFloat("Speed", normalizedSpeed);
    }

    public void ActivateSpeedBoost(float multiplier, float duration)
    {
        if (speedBoostCoroutine != null)
            StopCoroutine(speedBoostCoroutine);
        speedBoostCoroutine = StartCoroutine(SpeedBoostCoroutine(multiplier, duration));
    }

    private IEnumerator SpeedBoostCoroutine(float multiplier, float duration)
    {
        speedBoostMultiplier = multiplier;
        yield return new WaitForSeconds(duration);
        speedBoostMultiplier = 1f;
    }

    public void SetRideVelocity(Vector3 vel)
    {
        rideVelocity = vel;
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        Vector3 totalVelocity = moveVelocity + rideVelocity;

        if (totalVelocity != Vector3.zero)
            rb.MovePosition(rb.position + totalVelocity * Time.fixedDeltaTime);
    }
}