using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameUI : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI gameStatusText;
    public Button restartButton;

    private GoalGridManager goalGridManager;

    private void Start()
    {
        goalGridManager = GoalGridManager.Instance;
        
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(RestartGame);
        }
    }

    private void Update()
    {
        if (goalGridManager != null)
        {
            UpdateUI();
        }
    }

    private void UpdateUI()
    {
        // Update score text
        if (scoreText != null)
        {
            scoreText.text = $"Saves: {goalGridManager.GetCurrentSaves()}\nGoals: {goalGridManager.GetCurrentGoals()}/3";
        }

        // Update game status
        if (gameStatusText != null)
        {
            if (goalGridManager.IsGameOver())
            {
                gameStatusText.text = "GAME OVER!\nYou Lost!";
                gameStatusText.color = Color.red;
            }
            else if (goalGridManager.IsGameActive())
            {
                gameStatusText.text = "Press keys to move goalkeeper\nClick ball to launch";
                gameStatusText.color = Color.white;
            }
            else
            {
                gameStatusText.text = "Get Ready...";
                gameStatusText.color = Color.yellow;
            }
        }

        // Show/hide restart button
        if (restartButton != null)
        {
            restartButton.gameObject.SetActive(goalGridManager.IsGameOver());
        }
    }

    private void RestartGame()
    {
        if (goalGridManager != null)
        {
            goalGridManager.ResetGame();
        }
    }
}
