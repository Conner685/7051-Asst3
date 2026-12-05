using UnityEngine;
using UnityEngine.InputSystem;
public class FogToggle : MonoBehaviour
{
    private bool isFoggy;
    private const float noFogValue = 0f;
    private const float fogValue = 1f;

    void Start()
    {
        isFoggy = false;
        Shader.SetGlobalFloat("_FogOn", noFogValue);
    }

    void Update()
    {
        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            isFoggy = !isFoggy;
            Shader.SetGlobalFloat("_FogOn", isFoggy ? fogValue : noFogValue);
        }
    }

    public bool IsFoggy => isFoggy;
}