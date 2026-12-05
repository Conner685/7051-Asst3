using UnityEngine;
using TMPro;
public class ScoreManager : MonoBehaviour
{
    private int scoreNumber = 0;
    [SerializeField] private TMP_Text scoreText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddPoint()
    {
        scoreNumber++;
        scoreText.text = $"Score: {scoreNumber}";
    }
    public void SetScore(int score)
    {
        scoreNumber = score;
        scoreText.text = $"Score: {scoreNumber}";
    }
    public int GetScore()
    { 
        return scoreNumber;
    }
}
