using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class KillPlayerOnTouch : MonoBehaviour
{
    [SerializeField] private TMP_Text deathText;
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
        if(collision.gameObject.CompareTag("Player"))
        {
            // Kill the player
            collision.gameObject.SetActive(false);
            deathText.gameObject.SetActive(true);

            // coroutine to reload the scene after a delay
            StartCoroutine(ReloadAfterDelay(2f));
        }
    }

    private IEnumerator ReloadAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
