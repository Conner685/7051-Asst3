using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Unity.Cinemachine;
using DoorScript;
public class PongDoor : MonoBehaviour
{

    [SerializeField] private Door door;
    [Header("Step into Pong")]
    [SerializeField] private Transform portal;          // the Pong picture in the doorway
    [SerializeField] private Texture2D pongPreview;     // first frame of PongScene, seen through the door
    [SerializeField] private float swingTime = 0.8f;    // let the door swing open before stepping in
    [SerializeField] private float stepInTime = 1.2f;   // camera glides into the doorway
    [SerializeField] private float fadeTime = 0.6f;     // last part of the step-in: the picture fills the screen

    private bool entered = false;
    private GameObject player;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !entered)
        {
            entered = true;
            player = other.gameObject;
            door.OpenDoor();
            FreezeEnemy();
            StartCoroutine(StepIntoPong());
        }
    }

    private IEnumerator StepIntoPong()
    {
        // 1. The door swings open and the Pong court shows through it.
        yield return new WaitForSeconds(swingTime);

        // If the enemy killed the player during the swing, KillPlayerOnTouch
        // switched the player off and is restarting the maze: don't go to Pong.
        if (player == null || !player.activeInHierarchy) yield break;

        FreezePlayer();

        // 2. The camera leaves Cinemachine and glides into the doorway,
        //    while the same Pong picture fades in over the whole screen.
        Camera cam = Camera.main;
        CinemachineBrain brain = cam.GetComponent<CinemachineBrain>();
        if (brain != null) brain.enabled = false;

        RawImage overlay = MakeOverlay();
        Vector3 startPos = cam.transform.position;
        Quaternion startRot = cam.transform.rotation;
        // stop just in front of the picture, looking straight at it
        // (0.5 m keeps it past the camera's near clipping plane)
        Vector3 endPos = portal.position - portal.forward * 0.5f;
        Quaternion endRot = Quaternion.LookRotation(portal.forward, Vector3.up);

        for (float t = 0f; t < stepInTime; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / stepInTime);
            cam.transform.SetPositionAndRotation(Vector3.Lerp(startPos, endPos, k),
                                                 Quaternion.Slerp(startRot, endRot, k));
            float fade = Mathf.InverseLerp(stepInTime - fadeTime, stepInTime, t);
            if (overlay != null) overlay.color = new Color(1f, 1f, 1f, fade);
            yield return null;
        }
        if (overlay != null) overlay.color = Color.white;

        // 3. The screen now shows exactly what PongScene starts with.
        SceneManager.LoadScene("PongScene");
    }

    // Full-screen copy of the Pong picture, made at runtime (the door is part of the
    // maze prefab, so it can't point at a canvas in the scene).
    private RawImage MakeOverlay()
    {
        if (pongPreview == null) return null;
        GameObject canvasObject = new GameObject("PongFade", typeof(Canvas));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100; // above the HUD

        GameObject imageObject = new GameObject("Picture", typeof(RectTransform), typeof(RawImage));
        imageObject.transform.SetParent(canvasObject.transform, false);
        RectTransform rect = imageObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        RawImage image = imageObject.GetComponent<RawImage>();
        image.texture = pongPreview;
        image.raycastTarget = false;
        image.color = new Color(1f, 1f, 1f, 0f);
        return image;
    }

    // Stop the player walking (and stop the walk animation driving root motion).
    private void FreezePlayer()
    {
        CharacterLocomotion locomotion = player.GetComponent<CharacterLocomotion>();
        if (locomotion != null) locomotion.enabled = false;
        Animator animator = player.GetComponent<Animator>();
        if (animator != null)
        {
            animator.SetFloat("InputX", 0f);
            animator.SetFloat("InputY", 0f);
        }
    }

    // The door is a safe zone: stop the enemy while the door opens.
    // The maze (and this door) is a prefab, so it can't hold a slot pointing at
    // the enemy in the scene; it finds the enemy when the player walks in instead.
    private void FreezeEnemy()
    {
        EnemyNav enemy = FindFirstObjectByType<EnemyNav>(); // only finds an active (alive) enemy
        if (enemy != null)
        {
            enemy.GetComponent<NavMeshAgent>().isStopped = true;
        }
    }
}
