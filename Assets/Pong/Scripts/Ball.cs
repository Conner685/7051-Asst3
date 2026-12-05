using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
public class Ball : MonoBehaviour
{
    private float moveSpeed = 8f;
    private float speedMagnitudeThreshold = 0.0001f;
    private float maxBounceAngle = 55f;

    private Rigidbody rb;
    private Vector3 startPosition;
    private Quaternion startRotation;
    private RigidbodyConstraints playConstraints;
    private bool moving;
    private float startingSpeed;

    public float Speed => moveSpeed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        startingSpeed = moveSpeed;
        startPosition = rb.position;
        startRotation = rb.rotation;
        playConstraints = rb.constraints;
    }

    private void FixedUpdate()
    {
        if (!moving) return;

        Vector3 velocity = rb.linearVelocity;
        velocity.y = 0f;

        if (velocity.sqrMagnitude > speedMagnitudeThreshold)
        {
            rb.linearVelocity = velocity.normalized * moveSpeed;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        ReturnFromPaddle(collision);
    }

    private void OnCollisionStay(Collision collision)
    {
        ReturnFromPaddle(collision, true);
    }

    private void ReturnFromPaddle(
        Collision collision,
        bool onlyIfStuck = false)
    {
        if (!moving || !isActiveAndEnabled) return;

        PlayerController paddle =
            collision.collider.GetComponentInParent<PlayerController>();

        if (paddle == null) return;

        // Send the ball toward the centre of the board.
        float across =
            paddle.transform.position.x < startPosition.x ? 1f : -1f;

        if (onlyIfStuck &&
            rb.linearVelocity.x * across >= moveSpeed * 0.4f)
        {
            return;
        }

        Bounds bounds = collision.collider.bounds;

        float offset = Mathf.Clamp(
            (rb.position.z - bounds.center.z) /
            Mathf.Max(bounds.extents.z, 0.01f),
            -1f,
            1f
        );

        float angle =
            offset * Mathf.Clamp(maxBounceAngle, 0f, 60f) * Mathf.Deg2Rad;

        rb.linearVelocity = new Vector3(
            across * Mathf.Cos(angle),
            0f,
            Mathf.Sin(angle)
        ) * moveSpeed;
    }

    public void StopMotion()
    {
        moving = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    public bool TrySetSpeed(float value)
    {
        if (float.IsNaN(value) || float.IsInfinity(value) || value < 1f || value > 20f)
            return false;

        ApplySpeed(value);
        return true;
    }

    public void ResetSpeed() => ApplySpeed(startingSpeed);

    private void ApplySpeed(float value)
    {
        moveSpeed = value;
        // Preserve direction, and leave a stopped ball stopped until its serve.
        if (!moving) return;
        Vector3 velocity = rb.linearVelocity;
        velocity.y = 0f;
        if (velocity.sqrMagnitude > speedMagnitudeThreshold)
            rb.linearVelocity = velocity.normalized * moveSpeed;
    }

    public void ResetPosition()
    {
        StopMotion();
        rb.position = startPosition;
        rb.rotation = startRotation;
    }

    public void Serve(bool towardPlayerOne)
    {
        rb.constraints = playConstraints;
        moving = true;

        // Player 1 is on the right; Player 2 is on the left.
        float x = towardPlayerOne ? 1f : -1f;
        float z = Random.Range(0, 2) == 0 ? -0.5f : 0.5f;

        rb.linearVelocity =
            new Vector3(x, 0f, z).normalized * moveSpeed;
    }
}
