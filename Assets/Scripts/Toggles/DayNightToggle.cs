using UnityEngine;
using UnityEngine.InputSystem;
public class DayNightToggle : MonoBehaviour
{
    [SerializeField] private bool startAsDay = true;
    private bool isDay;

    void Start()
    {
        isDay = startAsDay;
        ApplyDayNight();
    }

    void Update()
    {
        if (Keyboard.current.nKey.wasPressedThisFrame)
        {
            isDay = !isDay;
            ApplyDayNight();
        }
    }


    private void ApplyDayNight()
    {
        float day = isDay ? 1f : 0f;
        Shader.SetGlobalFloat("_DayNight", day);
    }

    public bool IsDay => isDay;
}
