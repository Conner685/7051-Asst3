using UnityEngine;
using UnityEngine.InputSystem;
public class MusicManager : MonoBehaviour
{
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip dayMusic;
    [SerializeField] private AudioClip nightMusic;

    [SerializeField] private DayNightToggle dayNightToggle;
    [SerializeField] private FogToggle fogToggle;

    [Header("Enemy distance volume")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform enemy;
    [SerializeField] private float nearDistance = 5f;
    [SerializeField] private float farDistance = 30f;
    [SerializeField, Range(0f, 1f)] private float minVolume = 0.2f;
    [SerializeField, Range(0f, 1f)] private float maxVolume = 1f;

    [Header("Fog")]
    [SerializeField, Range(0f, 1f)] private float fogVolumeScale = 0.5f;

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.mKey.wasPressedThisFrame)
        {
            musicSource.mute = !musicSource.mute;
        }

        AudioClip wanted = dayNightToggle.IsDay ? dayMusic : nightMusic;
        if (musicSource.clip != wanted)
        {
            musicSource.clip = wanted;
            musicSource.Play();
        }

        // Louder as the enemy gets closer
        float distance = Vector3.Distance(player.position, enemy.position);
        float closeness = Mathf.InverseLerp(farDistance, nearDistance, distance);
        float volume = Mathf.Lerp(minVolume, maxVolume, closeness);

        // Fog halves whatever the volume would be otherwise
        if (fogToggle.IsFoggy)
        {
            volume *= fogVolumeScale;
        }

        musicSource.volume = volume;
    }
}
