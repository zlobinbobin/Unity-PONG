using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Score Settings")]
    [SerializeField] private int maxScore = 10;
    
    [Header("UI References")]
    [SerializeField] private Text player1ScoreText;
    [SerializeField] private Text player2ScoreText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Text winnerText;

    private int player1Score = 0;
    private int player2Score = 0;

    void Start()
    {
        UpdateScoreUI();
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    public void PlayerScored(int playerNumber)
    {
        if (playerNumber == 1)
        {
            player1Score++;
        }
        else if (playerNumber == 2)
        {
            player2Score++;
        }

        UpdateScoreUI();
        CheckGameOver();
    }

    private void UpdateScoreUI()
    {
        if (player1ScoreText != null)
            player1ScoreText.text = player1Score.ToString();
            
        if (player2ScoreText != null)
            player2ScoreText.text = player2Score.ToString();
    }

    private void CheckGameOver()
    {
        if (player1Score >= maxScore || player2Score >= maxScore)
        {
            Time.timeScale = 0; // Pause the game
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
                if (winnerText != null)
                {
                    winnerText.text = player1Score > player2Score ? "Player 1 Wins!" : "Player 2 Wins!";
                }
            }
        }
    }

    public void RestartGame()
    {
        player1Score = 0;
        player2Score = 0;
        UpdateScoreUI();
        Time.timeScale = 1; // Resume the game
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
        
        // Find and reset the ball
        Ball ball = FindObjectOfType<Ball>();
        if (ball != null)
            ball.InitializeBall();
    }
}