using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public class RoundManager : MonoBehaviour
{
    private float roundDuration = 60f;
    private float announcementDuration = 3f;
    private float serveDelay = 1f;
    [SerializeField] private Ball ball;
    [SerializeField] private PongScoreManager scoreManager;
    [SerializeField] private Timer timer;

    private double endsAt;
    private bool roundActive;
    private bool waitingForServe;
    private bool serveTowardPlayerOne; // Preserve the initial serve toward Player 2.
    private PaddleState[] paddles;

    private struct PaddleState
    {
        public PlayerController controller;
        public Rigidbody body;
        public Vector3 position;
        public Quaternion rotation;
        public bool wasEnabled;
        public bool wasKinematic;
    }

    private void Start()
    {
        // The maze locks and hides the cursor; free it so Pong's buttons can be clicked.
        // Loading the maze again runs CharacterAiming, which locks it back.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (ball == null) ball = FindFirstObjectByType<Ball>();
        if (scoreManager == null && ball != null) scoreManager = ball.GetComponent<PongScoreManager>();
        if (timer == null) timer = FindFirstObjectByType<Timer>();
        if (ball == null || scoreManager == null || timer == null)
        {
            Debug.LogError("RoundManager needs Ball, ScoreManager and Timer references.", this);
            if (ball != null) ball.StopMotion();
            enabled = false;
            return;
        }

        scoreManager.Initialize(this);
        PlayerController[] players = FindObjectsByType<PlayerController>(FindObjectsSortMode.None);
        paddles = new PaddleState[players.Length];
        for (int i = 0; i < players.Length; i++)
        {
            Rigidbody body = players[i].GetComponent<Rigidbody>();
            paddles[i] = new PaddleState
            {
                controller = players[i], body = body,
                position = players[i].transform.position,
                rotation = players[i].transform.rotation,
                wasEnabled = players[i].enabled,
                wasKinematic = body != null && body.isKinematic
            };
        }
        BeginRound();
    }

    private void Update()
    {
        if (!roundActive) return;
        if (Time.timeAsDouble >= endsAt) EndRound();
        else timer.DisplayTime((float)(endsAt - Time.timeAsDouble));
    }

    public bool TryScore(bool playerOneScored)
    {
        if (!isActiveAndEnabled || !roundActive) return false;
        // Physics callbacks may happen before Update at the deadline.
        if (Time.timeAsDouble >= endsAt)
        {
            EndRound();
            return false;
        }
        if (waitingForServe) return false;
        waitingForServe = true;
        scoreManager.AddPoint(playerOneScored);
        serveTowardPlayerOne = playerOneScored;
        ball.ResetPosition();
        StartCoroutine(ServeAfterGoal());
        return true;
    }

    private IEnumerator ServeAfterGoal()
    {
        yield return new WaitForFixedUpdate();
        yield return new WaitForSeconds(serveDelay);
        if (!roundActive) yield break;
        if (Time.timeAsDouble >= endsAt)
        {
            EndRound();
            yield break;
        }
        waitingForServe = false;
        ball.Serve(serveTowardPlayerOne);
    }

    private void EndRound()
    {
        if (!roundActive) return;
        roundActive = false;
        waitingForServe = false;
        StopAllCoroutines();
        ball.StopMotion();
        for (int i = 0; i < paddles.Length; i++)
        {
            if (paddles[i].controller == null) continue;
            paddles[i].wasEnabled = paddles[i].controller.enabled;
            if (paddles[i].body != null) paddles[i].wasKinematic = paddles[i].body.isKinematic;
            paddles[i].controller.enabled = false;
            if (paddles[i].body != null) paddles[i].body.isKinematic = true;
        }
        string result = scoreManager.PlayerOneScore > scoreManager.PlayerTwoScore ? "Player 1 wins!"
            : scoreManager.PlayerTwoScore > scoreManager.PlayerOneScore ? "Player 2 wins!" : "Draw!";
        timer.DisplayResult(result);
        Debug.Log($"{result} Final score: {scoreManager.PlayerOneScore} - {scoreManager.PlayerTwoScore}", this);
        StartCoroutine(NextRoundAfterAnnouncement());
    }

    private IEnumerator NextRoundAfterAnnouncement()
    {
        yield return new WaitForSeconds(announcementDuration);
        SceneManager.LoadScene("SampleScene");
    }

    private void BeginRound()
    {
        scoreManager.ResetScores();
        foreach (PaddleState paddle in paddles)
        {
            if (paddle.controller == null) continue;
            if (paddle.body != null)
            {
                paddle.body.position = paddle.position;
                paddle.body.rotation = paddle.rotation;
                paddle.body.isKinematic = paddle.wasKinematic;
                if (!paddle.body.isKinematic)
                {
                    paddle.body.linearVelocity = Vector3.zero;
                    paddle.body.angularVelocity = Vector3.zero;
                }
            }
            paddle.controller.enabled = paddle.wasEnabled;
        }
        ball.ResetPosition();
        endsAt = Time.timeAsDouble + Mathf.Max(1f, roundDuration);
        waitingForServe = false;
        roundActive = true;
        timer.DisplayTime(Mathf.Max(1f, roundDuration));
        ball.Serve(serveTowardPlayerOne);
    }
}
