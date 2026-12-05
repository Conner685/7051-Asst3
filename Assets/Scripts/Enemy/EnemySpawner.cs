using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private float respawnDelay = 5f;
    [SerializeField] private AudioClip respawnSound;
    [SerializeField, Range(0f, 1f)] private float respawnVolume = 1f;
    [SerializeField] private Transform player;
    [SerializeField] private float minDistanceFromPlayer = 8f;

    private const int MaxTries = 20;

    // Called by EnemyHealth when the enemy dies.
    public void Respawn(GameObject enemy)
    {
        StartCoroutine(RespawnAfterDelay(enemy));
    }

    private IEnumerator RespawnAfterDelay(GameObject enemy)
    {
        yield return new WaitForSeconds(respawnDelay);

        Vector3 spot = PickRandomSpot();

        enemy.SetActive(true);
        enemy.GetComponent<NavMeshAgent>().Warp(spot);
        AudioSource.PlayClipAtPoint(respawnSound, Camera.main.transform.position, respawnVolume);
    }
    private Vector3 PickRandomSpot()
    {
        NavMeshTriangulation navMesh = NavMesh.CalculateTriangulation();
        int triangleCount = navMesh.indices.Length / 3;

        Vector3 best = Vector3.zero;
        float bestDistance = -1f;

        for (int i = 0; i < MaxTries; i++)
        {
            int t = Random.Range(0, triangleCount);
            Vector3 a = navMesh.vertices[navMesh.indices[t * 3]];
            Vector3 b = navMesh.vertices[navMesh.indices[t * 3 + 1]];
            Vector3 c = navMesh.vertices[navMesh.indices[t * 3 + 2]];
            Vector3 centre = (a + b + c) / 3f;

            float distance = Vector3.Distance(centre, player.position);
            if (distance >= minDistanceFromPlayer)
            {
                return centre;
            }
            if (distance > bestDistance)
            {
                bestDistance = distance;
                best = centre;
            }
        }
        return best;
    }
}
