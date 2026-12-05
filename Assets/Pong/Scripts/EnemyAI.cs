using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
public class EnemyAI : MonoBehaviour
{
    [SerializeField] private Ball ball;
    [SerializeField] private Collider northWall;
    [SerializeField] private Collider southWall;
    private float moveSpeed = 15f;
    private float deadZone = 0.2f;
    private float smoothTime = 0.25f;
    private Rigidbody rb;
    private float minZ;
    private float maxZ;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (ball == null)
            ball = FindFirstObjectByType<Ball>();

        if (northWall == null)
            northWall = GameObject.Find("NWall")?.GetComponent<Collider>();

        if (southWall == null)
            southWall = GameObject.Find("SWall")?.GetComponent<Collider>();

        if (ball == null || northWall == null || southWall == null)
        {
            Debug.LogError("Assign Ball, NWall, and SWall to EnemyAI.", this);
            enabled = false;
            return;
        }

        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.constraints = RigidbodyConstraints.FreezePositionX
            | RigidbodyConstraints.FreezePositionY
            | RigidbodyConstraints.FreezeRotation;

        Collider paddle = GetComponent<Collider>();
        float offsetZ = paddle.bounds.center.z - rb.position.z;
        float halfLength = paddle.bounds.extents.z;

        minZ = southWall.bounds.max.z + halfLength - offsetZ + 0.02f;
        maxZ = northWall.bounds.min.z - halfLength - offsetZ - 0.02f;
    }

    private void FixedUpdate()
    {
        // RoundManager freezes the paddle during announcements.
        if (rb.constraints == RigidbodyConstraints.FreezeAll)
            return;

        if (ball == null)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }

        float targetZ = Mathf.Clamp(ball.transform.position.z, minZ, maxZ);
        if (Mathf.Abs(targetZ - rb.position.z) <= deadZone)
            targetZ = rb.position.z;

        // Ease toward the target instead of jumping straight to full speed.
        // Use actual velocity so collisions and round resets do not leave
        // a stale smoothing velocity behind.
        float velocity = rb.linearVelocity.z;
        float nextZ = Mathf.SmoothDamp(rb.position.z, targetZ, ref velocity,
            Mathf.Max(0.01f, smoothTime), Mathf.Max(0f, moveSpeed), Time.fixedDeltaTime);
        nextZ = Mathf.Clamp(nextZ, minZ, maxZ);

        rb.linearVelocity = new Vector3(
            0f,
            0f,
            (nextZ - rb.position.z) / Time.fixedDeltaTime
        );
    }

    private void OnDisable()
    {
        if (rb != null)
            rb.linearVelocity = Vector3.zero;
    }
}
