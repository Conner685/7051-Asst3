using UnityEngine;
using TMPro;

// Displays time and results. RoundManager owns the countdown and transitions.
public class Timer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;

    public void DisplayTime(float remainingSeconds)
    {
        int seconds = Mathf.CeilToInt(Mathf.Max(0f, remainingSeconds));
        if (timerText != null) timerText.text = $"{seconds / 60:00}:{seconds % 60:00}";
    }


    public void DisplayResult(string result)
    {
        DisplayTime(0f);
        if (timerText != null) timerText.text = result;
    }
}
