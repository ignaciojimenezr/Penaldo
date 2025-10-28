using UnityEngine;

public class BallClickHandler : MonoBehaviour
{
    private GoalGridManager goalGridManager;

    private void Start()
    {
        goalGridManager = GoalGridManager.Instance;
    }

    private void OnMouseDown()
    {
        if (goalGridManager != null && goalGridManager.IsGameActive())
        {
            goalGridManager.LaunchBall();
            Debug.Log("Ball clicked! Launching...");
        }
    }

    // Alternative method for touch devices
    private void OnTouchDown()
    {
        OnMouseDown();
    }
}
