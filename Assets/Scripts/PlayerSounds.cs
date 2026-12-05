using UnityEngine;

public class PlayerSounds : MonoBehaviour
{
    [SerializeField] private AudioClip[] walkSounds;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip wallBumpSound;
    [SerializeField] private float stepInterval = 0.5f;
    private float timer = 0f;
    private Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        timer = stepInterval; 
    }

    // Update is called once per frame
    void Update()
    {
        if (IsWalking())
        {
            timer += Time.deltaTime;
            if (timer >= stepInterval)
            {
                audioSource.PlayOneShot(walkSounds[Random.Range(0, walkSounds.Length)]);
                timer = 0f;
            }
        }
        else
        {
            timer = stepInterval;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (Mathf.Abs(collision.GetContact(0).normal.y) < 0.5f
            && !collision.gameObject.TryGetComponent<EnemyHealth>(out _)
            && !collision.gameObject.TryGetComponent<BallSound>(out _))
        {
            AudioSource.PlayClipAtPoint(wallBumpSound, transform.position);
        }
    }

    private bool IsWalking()
    {
        return animator.velocity.magnitude > 0.1f;
    }

}
