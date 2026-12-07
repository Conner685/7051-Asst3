using UnityEngine;
using TMPro;

public class PongScoreManager : MonoBehaviour
{
    [SerializeField] private int playerOneScore;
    [SerializeField] private int playerTwoScore;
    [SerializeField] private TMP_Text playerOneScoreText;
    [SerializeField] private TMP_Text playerTwoScoreText;
    private RoundManager roundManager;

    public int PlayerOneScore => playerOneScore;
    public int PlayerTwoScore => playerTwoScore;

    public void Initialize(RoundManager manager) => roundManager = manager;

    private void OnCollisionEnter(Collision collision) => CheckGoal(collision.collider);
    private void OnTriggerEnter(Collider other) => CheckGoal(other);

    private void CheckGoal(Collider goal)
    {
        if (!isActiveAndEnabled || roundManager == null) return;
        if (goal.gameObject.name == "WWall") roundManager.TryScore(true);
        else if (goal.gameObject.name == "EWall") roundManager.TryScore(false);
    }

    public void AddPoint(bool playerOneScored)
    {
        if (playerOneScored) playerOneScore++;
        else playerTwoScore++;
        RefreshScoreText();
        gameObject.GetComponent<Ball>().ResetPosition();
        Debug.Log($"Score: Player One {playerOneScore} - {playerTwoScore} Player Two", this);
    }

    public void ResetScores()
    {
        playerOneScore = 0;
        playerTwoScore = 0;
        RefreshScoreText();
    }

    private void RefreshScoreText()
    {
        if (playerOneScoreText != null) playerOneScoreText.text = playerOneScore.ToString("00");
        if (playerTwoScoreText != null) playerTwoScoreText.text = playerTwoScore.ToString("00");
    }
}
