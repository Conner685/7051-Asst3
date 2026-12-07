using UnityEngine;
using UnityEngine.InputSystem;
public class FlashLightToggle : MonoBehaviour
{
    [SerializeField] private Light spotLight;
    private bool isLit;
    private const float flashOff = 0f;
    private const float flashOn = 1f;


    void Start()
    {
        isLit = false;
        spotLight.enabled = isLit;
        Shader.SetGlobalFloat("_LightOn", flashOff);
    }

    void Update()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            isLit = !isLit;
            spotLight.enabled = isLit;
            Shader.SetGlobalFloat("_LightOn", isLit ? flashOn : flashOff);
        }
    }
}