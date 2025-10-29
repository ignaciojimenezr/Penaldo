using UnityEngine;
using TMPro;
using Assets.SuperGoalie.Scripts.Managers;

public class GoalGridManager : MonoBehaviour
{
    [System.Serializable]
    public class GoalPosition
    {
        public string key;
        public Vector3 worldPosition;
    }

    [Header("Goal Corners - Where the keeper can dive")]
    // Four simple spots in the goal. We'll shoot at one of these.
    public GoalPosition[] goalPositions = new GoalPosition[]
    {
        new GoalPosition { key = "q", worldPosition = new Vector3(-1.5f, 1.5f, 55f) },   // q = top left corner
        new GoalPosition { key = "r", worldPosition = new Vector3(1.5f, 1.5f, 55f) },    // r = top right corner
        new GoalPosition { key = "a", worldPosition = new Vector3(-1.5f, 0.5f, 55f) },   // a = bottom left corner
        new GoalPosition { key = "f", worldPosition = new Vector3(1.5f, 0.5f, 55f) }     // f = bottom right corner
    };

        [Header("Corner Adjustments")]
        public Vector3 offsetQ = Vector3.zero;
        public Vector3 offsetR = Vector3.zero;
        public Vector3 offsetA = Vector3.zero;
        public Vector3 offsetF = Vector3.zero;

        [Header("How High the Corners Are")]
        public float topCornerY = 1.8f;
        public float bottomCornerY = 0.5f;

    [Header("Game Settings")]
    public bool useProgressiveSpeed = true;
    public float startingShotSpeed = 10f;
    public float speedIncreasePerRound = 1.5f;
    public float maxShotSpeed = 25f;
    public int currentGoals = 0;
    public int currentSaves = 0;

    [Header("References - DRAG GAME OBJECTS HERE")]
    public BallTargeting ballTargeting;
    public GameObject goalkeeperGameObject;  // The keeper object in the scene
    public TextMeshProUGUI scoreText;  // UI text that shows the score
    public GameObject youLostUI;  // Panel we show when a goal is scored
    public GameObject cr7Image;  // Fun image on the left side
    public GameObject cr7Image2;  // Fun image on the right side
    
    private GoalkeeperMovement goalkeeperMovement;

    private GoalPosition selectedTarget;
    private GoalPosition goalkeeperChoice;
    private bool gameActive = false;
    private bool ballLaunched = false;
    private int roundsLaunched = 0;
    private bool roundEnding = false;

    private void UpdateScoreDisplay()
    {
        // Update the score UI with the number of saves.
        if (scoreText != null)
        {
            scoreText.text = $"Score: {currentSaves}";
        }
    }

    public static GoalGridManager Instance { get; private set; }


    //ensures that there is only one instance of the GoalGridManager
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // disables the old goal trigger
        var goalTrigger = FindObjectOfType<Assets.SuperGoalie.Scripts.Triggers.GoalTrigger>();
        if (goalTrigger != null)
        {
            goalTrigger.gameObject.SetActive(false);
        }
        
        // gets the goalkeeper movement script from the goalkeeper game object
        if (goalkeeperGameObject != null)
        {
            goalkeeperMovement = goalkeeperGameObject.GetComponent<GoalkeeperMovement>();
        }
        
        // gets the ball targeting script from the ball game object
        GameObject ball = GameObject.FindGameObjectWithTag("Ball");
        if (ball != null)
        {
            var bt = ball.GetComponent<BallTargeting>();
            if (bt != null)
            {
                ballTargeting = bt;
            }
        }

        CancelInvoke();
        
        StartNewRound();
    }

    public void StartNewRound()
    {
        // Prepare for a new shot: reset keeper, choose a random corner, and schedule the launch.
        if (!gameActive && currentGoals > 0)
        {
            return;
        }

        CancelInvoke();
        

        if (goalkeeperMovement != null)
        {
            goalkeeperMovement.ResetToOriginalPosition();
        }

        selectedTarget = goalPositions[Random.Range(0, goalPositions.Length)];
        goalkeeperChoice = null;
        gameActive = true;
        ballLaunched = false;
        roundEnding = false; // Reset the guard flag

        Invoke(nameof(LaunchBall), 1.5f);
    }

    public void LaunchBall()
    {
        // Launch the ball toward the selected corner speeding up each round.
        if (ballTargeting != null && !ballLaunched)
        {
            ballTargeting.EnsureBallTransform();
            
            if (useProgressiveSpeed)
            {
                float currentSpeed = Mathf.Clamp(startingShotSpeed + roundsLaunched * speedIncreasePerRound, startingShotSpeed, maxShotSpeed);
                ballTargeting.moveSpeed = currentSpeed;
            }

            Vector3 adjustedTarget = selectedTarget.worldPosition;
            if (selectedTarget.key == "q" || selectedTarget.key == "r")
            {
                adjustedTarget.y = topCornerY;
            }
            else if (selectedTarget.key == "a" || selectedTarget.key == "f")
            {
                adjustedTarget.y = bottomCornerY;
            }

            switch (selectedTarget.key)
            {
                case "q":
                    adjustedTarget += offsetQ;
                    break;
                case "r":
                    adjustedTarget += offsetR;
                    break;
                case "a":
                    adjustedTarget += offsetA;
                    break;
                case "f":
                    adjustedTarget += offsetF;
                    break;
            }

            ballTargeting.LaunchBall(adjustedTarget);
            ballLaunched = true;
            roundsLaunched++;
        }
    }

    private void Update()
    {
        // Poll keys so the player can move the keeper.
        CheckGoalkeeperInput();
    }

    private void CheckGoalkeeperInput()
    {
        // If the player pressed a corner key, move the keeper there immediately.
        foreach (var position in goalPositions)
        {
            if (Input.GetKeyDown(position.key))
            {
                goalkeeperChoice = position;
                
                if (goalkeeperMovement != null)
                {
                    goalkeeperMovement.MoveToPosition(position.key);
                }
                break;
            }
        }
    }

    public void EndRound()
    {
        // award save with points or  lose the game by scoring a goal, reset keeper/ball on save, or show UI on goal.
        if (roundEnding)
        {
            return;
        }
        roundEnding = true;
        
        CancelInvoke();
        
        if (goalkeeperChoice != null && goalkeeperChoice.key == selectedTarget.key)
        {
            currentSaves++;
            UpdateScoreDisplay();
            
            if (ballTargeting != null)
            {
                ballTargeting.Halt();
                ballTargeting.ResetBall();
            }
            
            if (goalkeeperMovement != null)
            {
                goalkeeperMovement.ResetToOriginalPosition();
            }
            
            Invoke(nameof(StartNewRound), 0.3f);
        }
        else
        {
            currentGoals++;
            
            CancelInvoke(nameof(StartNewRound));
            CancelInvoke(nameof(LaunchBall));
            CancelInvoke(); // Cancel everything just to be sure
            
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlayGoalScoredSound();
            }
            
            if (ballTargeting != null)
            {
                ballTargeting.DisableController();
            }
            
            currentSaves = 0;
            UpdateScoreDisplay();
            
            if (youLostUI != null)
            {
                youLostUI.SetActive(true);
            }
            
            if (cr7Image != null)
            {
                cr7Image.SetActive(true);
            }
            
            if (cr7Image2 != null)
            {
                cr7Image2.SetActive(true);
            }
            
            gameActive = false;
        }
    }

    // Called by BallTargeting when the ball collides/overlaps with the goalkeeper
    public void RegisterSaveByCollision()
    {
        // Called when the moving ball overlaps the keeper; count this as a save.
        if (!gameActive) return;
        
        goalkeeperChoice = selectedTarget; // force save condition
        
        if (goalkeeperMovement != null)
        {
            goalkeeperMovement.ResetToOriginalPosition();
        }
        
        EndRound();
    }

    public GoalPosition GetSelectedTarget()
    {
        return selectedTarget;
    }

    public bool IsGameActive()
    {
        return gameActive;
    }

    public int GetCurrentGoals()
    {
        return currentGoals;
    }

    public int GetCurrentSaves()
    {
        return currentSaves;
    }
}
