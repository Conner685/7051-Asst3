using UnityEngine;

public class BallSound : MonoBehaviour
{
    [SerializeField] private AudioClip ballSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnCollisionEnter(Collision collision)
    {
        AudioSource.PlayClipAtPoint(ballSound, transform.position);

        if(collision.gameObject.TryGetComponent<EnemyHealth>(out EnemyHealth enemyHealth))
        {
            enemyHealth.TakeHit();
            Destroy(gameObject); // Destroy the ball after hitting the enemy
        }
    }
}
