using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    private int hitCounter = 0;
    private const int maxHits = 3; // Number of hits before the enemy is destroyed

    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private EnemySpawner spawner;
    [SerializeField] private AudioClip deathSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void TakeHit()
    {
        hitCounter++;
        scoreManager.AddPoint(); 

        if (hitCounter >= maxHits)
        {
            Die();
        }
    }

    private void Die()
    {
        // PlayClipAtPoint plays from its own temporary object, so the sound
        // keeps going after this enemy is switched off.
        AudioSource.PlayClipAtPoint(deathSound, transform.position);
        hitCounter = 0; // Reset so the respawned enemy needs 3 hits again

        // The spawner lives on WorldManager, which stays on, so it can run
        // the 5 second timer while this enemy is switched off.
        spawner.Respawn(gameObject);
        gameObject.SetActive(false);
    }
}
