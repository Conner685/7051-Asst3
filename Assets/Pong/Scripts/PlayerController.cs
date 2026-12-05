using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public enum PlayerControls { Player1, Player2 }

    [SerializeField] private PlayerControls controls = PlayerControls.Player1;
    [SerializeField] private float moveSpeed = 15f;
    [SerializeField] private Collider northWall;
    [SerializeField] private Collider southWall;
    private float minZ;
    private float maxZ;
    private InputActions inputActions;
    private InputAction movement;
    Rigidbody rb;

    private void Awake()
    {
        inputActions = new InputActions();
        rb = GetComponent<Rigidbody>();

        // Keep the paddle at its starting height on the XZ playing field.
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionY
            | RigidbodyConstraints.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        // Optional Inspector references; use this scene's wall names by default.
        if (northWall == null) northWall = GameObject.Find("NWall")?.GetComponent<Collider>();
        if (southWall == null) southWall = GameObject.Find("SWall")?.GetComponent<Collider>();
        Collider paddleCollider = GetComponent<Collider>();
        if (northWall == null || southWall == null || paddleCollider == null)
        {
            Debug.LogError("Assign NWall, SWall and a paddle collider before playing.", this);
            enabled = false;
            return;
        }

        // A small contact clearance avoids pushing into the walls.
        float offsetZ = paddleCollider.bounds.center.z - rb.position.z;
        float halfLength = paddleCollider.bounds.extents.z;
        minZ = southWall.bounds.max.z + halfLength - offsetZ + 0.02f;
        maxZ = northWall.bounds.min.z - halfLength - offsetZ - 0.02f;
        if (minZ > maxZ)
        {
            Debug.LogError("The paddle does not fit between the assigned walls.", this);
            enabled = false;
        }
    }

    private void OnEnable()
    {
        movement = controls == PlayerControls.Player1
            ? inputActions.Player1.Movement
            : inputActions.Player2.Movement;
        movement.Enable();
    }

    private void FixedUpdate()
    {
        Vector2 input = Vector2.ClampMagnitude(movement.ReadValue<Vector2>(), 1f);
        // Set speed directly so releasing the keys stops the paddle.
        // W/S (or up/down arrows) move along Z. X and height stay locked.
        float targetZ = Mathf.Clamp(rb.position.z + input.y * moveSpeed * Time.fixedDeltaTime,
            minZ, maxZ);
        rb.linearVelocity = new Vector3(0f, 0f, (targetZ - rb.position.z) / Time.fixedDeltaTime);
    }

    private void OnDisable()
    {
        movement?.Disable();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    private void OnDestroy()
    {
        inputActions?.Dispose();
    }
}



