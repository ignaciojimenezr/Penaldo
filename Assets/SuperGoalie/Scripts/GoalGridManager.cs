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
        public bool isOccupied = false;
    }

    [Header("Goal Grid Positions - Inside Goal Corners (Penalty Saves)")]
    // Baseline positions for readability; Y will be adjusted at launch using topCornerY/bottomCornerY
    public GoalPosition[] goalPositions = new GoalPosition[]
    {
        new GoalPosition { key = "q", worldPosition = new Vector3(-1.5f, 1.5f, 55f) },   // Top-left baseline
        new GoalPosition { key = "r", worldPosition = new Vector3(1.5f, 1.5f, 55f) },    // Top-right baseline
        new GoalPosition { key = "a", worldPosition = new Vector3(-1.5f, 0.5f, 55f) },   // Bottom-left baseline
        new GoalPosition { key = "f", worldPosition = new Vector3(1.5f, 0.5f, 55f) }     // Bottom-right baseline
    };

        [Header("Per-Key Fine-Tune Offsets (additive, world units)")]
        public Vector3 offsetQ = Vector3.zero;
        public Vector3 offsetR = Vector3.zero;
        public Vector3 offsetA = Vector3.zero;
        public Vector3 offsetF = Vector3.zero;

        [Header("Corner Heights (editable)")]
        public float topCornerY = 1.8f;
        public float bottomCornerY = 0.5f;

    [Header("Game Settings")]
    public float ballSpeed = 10f;
    [Tooltip("Enable progressive shot speed (overrides BallTargeting.moveSpeed each round)")]
    public bool useProgressiveSpeed = true;
    public float startingShotSpeed = 10f;
    public float speedIncreasePerRound = 1.5f;
    public float maxShotSpeed = 25f;
    public float goalkeeperReactionTime = 2f; // Time goalkeeper has to react
    public float ballLaunchDelay = 1f; // Delay before ball launches
    public int maxGoalsAllowed = 3; // Game ends after this many goals
    public int currentGoals = 0;
    public int currentSaves = 0;

    [Header("References - DRAG GAME OBJECTS HERE")]
    public BallTargeting ballTargeting;
    public GameObject goalkeeperGameObject;  // Changed to GameObject
    public TextMeshProUGUI scoreText;  // Drag the Score text UI element here from Canvas
    public GameObject youLostUI;  // Drag the "You Lost SIUUU" UI panel here from Canvas
    public GameObject cr7Image;  // Drag the CR7 image GameObject here from Canvas (left)
    public GameObject cr7Image2;  // Drag the CR7 image GameObject here from Canvas (right)
    
    private GoalkeeperMovement goalkeeperMovement;

    private GoalPosition selectedTarget;
    private GoalPosition goalkeeperChoice;
    private bool gameActive = false;
    private bool ballLaunched = false;
    private bool gameOver = false;
    private int roundsLaunched = 0;
    private bool roundEnding = false; // Prevent multiple EndRound calls

    private void UpdateScoreDisplay()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {currentSaves}";
        }
    }

    public static GoalGridManager Instance { get; private set; }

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
        // Disable the old GoalTrigger to prevent automatic goal sound
        var goalTrigger = FindObjectOfType<Assets.SuperGoalie.Scripts.Triggers.GoalTrigger>();
        if (goalTrigger != null)
        {
            goalTrigger.gameObject.SetActive(false);
        }
        
        // Get the GoalkeeperMovement component from the TrinActionObject
        if (goalkeeperGameObject != null)
        {
            goalkeeperMovement = goalkeeperGameObject.GetComponent<GoalkeeperMovement>();
            if (goalkeeperMovement == null)
            {
                Debug.LogError("GoalkeeperMovement component not found on goalkeeper!");
            }
        }
        
        // Ensure ballTargeting points to the Ball's component
        GameObject ball = GameObject.FindGameObjectWithTag("Ball");
        if (ball != null)
        {
            var bt = ball.GetComponent<BallTargeting>();
            if (bt != null)
            {
                ballTargeting = bt;
            }
            else
            {
                Debug.LogError("Ball has no BallTargeting component.");
            }
        }
        else
        {
            Debug.LogError("No GameObject with tag 'Ball' found.");
        }

        // Ensure no pending invokes from previous play sessions
        CancelInvoke();
        
        // Start the game automatically
        StartNewRound();
    }

    public void StartNewRound()
    {
        Debug.Log($"=== StartNewRound CALLED - gameActive={gameActive}, currentGoals={currentGoals}, roundEnding={roundEnding} ===");
        
        // Never start new round if the game stopped due to a goal
        if (!gameActive && currentGoals > 0)
        {
            Debug.Log("*** BLOCKING: Game stopped due to goal - refusing to start new round. ***");
            return;
        }
        
        if (gameOver)
        {
            Debug.Log("Game Over! Restart to play again.");
            return;
        }

        // Cancel any stray invokes before scheduling a new round
        CancelInvoke();
        
        Debug.Log("StartNewRound PROCEEDING...");

        // Reset goalkeeper to original position
        if (goalkeeperMovement != null)
        {
            goalkeeperMovement.ResetToOriginalPosition();
        }

        // Select a random target position for the ball
        selectedTarget = goalPositions[Random.Range(0, goalPositions.Length)];
        goalkeeperChoice = null;
        gameActive = true;
        ballLaunched = false;
        roundEnding = false; // Reset the guard flag

        
        // Auto-launch ball after 1.5 seconds (total cycle time will be ~3 seconds)
        Invoke(nameof(LaunchBall), 1.5f);
    }

    public void LaunchBall()
    {
        if (ballTargeting != null && !ballLaunched)
        {
            // Ensure ball targeting references are valid (handles scene reloads / stray objects)
            ballTargeting.EnsureBallTransform();
            
            // Progressive speed control
            if (useProgressiveSpeed)
            {
                float currentSpeed = Mathf.Clamp(startingShotSpeed + roundsLaunched * speedIncreasePerRound, startingShotSpeed, maxShotSpeed);
                ballTargeting.moveSpeed = currentSpeed;
            }

            // Normalize target heights to ensure clear top/bottom corners
            Vector3 adjustedTarget = selectedTarget.worldPosition;
            if (selectedTarget.key == "q" || selectedTarget.key == "r")
            {
                adjustedTarget.y = topCornerY; // top corners (raised)
            }
            else if (selectedTarget.key == "a" || selectedTarget.key == "f")
            {
                adjustedTarget.y = bottomCornerY; // bottom corners
            }

            // Apply per-key fine-tune offsets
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
        // Check for goalkeeper input anytime (player can move goalie at any time)
        CheckGoalkeeperInput();
    }

    private void CheckGoalkeeperInput()
    {
        foreach (var position in goalPositions)
        {
            if (Input.GetKeyDown(position.key))
            {
                goalkeeperChoice = position;
                
                // Move goalkeeper to chosen position
                if (goalkeeperMovement != null)
                {
                    goalkeeperMovement.MoveToPosition(position.key);
                }
                else
                {
                    Debug.LogError("GoalkeeperMovement is NULL!");
                }
                break;
            }
        }
    }

    public void EndRound()
    {
        // Prevent multiple calls to EndRound
        if (roundEnding)
        {
            Debug.Log($"*** WARNING: EndRound already called (roundEnding={roundEnding}), ignoring duplicate call. This prevents game from ending! ***");
            return;
        }
        roundEnding = true;
        Debug.Log($"ENDROUND: goalkeeperChoice={goalkeeperChoice?.key ?? "null"}, selectedTarget={selectedTarget.key}, Will check if match...");
        
        // Stop any pending invokes immediately
        CancelInvoke();
        
        if (goalkeeperChoice != null && goalkeeperChoice.key == selectedTarget.key)
        {
            currentSaves++;
            Debug.Log($"✅ SAVE! Keeper at {goalkeeperChoice.key} == Ball target {selectedTarget.key}. Score: {currentSaves}");
            UpdateScoreDisplay();
            
            // On save, reset ball quickly and proceed
            if (ballTargeting != null)
            {
                // Ensure no stray callbacks/movement affect ball before resetting
                ballTargeting.Halt();
                ballTargeting.ResetBall();
            }
            
            // Reset goalkeeper immediately after save (don't wait for next round)
            if (goalkeeperMovement != null)
            {
                goalkeeperMovement.ResetToOriginalPosition();
            }
            
            // Start next round
            Invoke(nameof(StartNewRound), 0.3f);
        }
        else
        {
            currentGoals++;
            Debug.Log($"❌ GOAL! Keeper at {goalkeeperChoice?.key ?? "null"} != Ball target {selectedTarget.key}. Stopping game!");
            Debug.Log($"*** GOAL STATE: currentGoals={currentGoals}, Setting gameActive=false ***");
            
            // EXPLICITLY cancel any pending Invoke calls (including StartNewRound delays from previous saves)
            Debug.Log($"*** Cancelling all pending Invoke calls ***");
            CancelInvoke(nameof(StartNewRound));
            CancelInvoke(nameof(LaunchBall));
            CancelInvoke(); // Cancel everything just to be sure
            
            // Play goal sound when keeper misses
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlayGoalScoredSound();
            }
            
            // STOP the loop immediately. Do not reset or move the ball; leave it where it scored
            if (ballTargeting != null)
            {
                ballTargeting.DisableController();
            }
            
            // Reset score to 0 when a goal is scored
            currentSaves = 0;
            UpdateScoreDisplay();
            
            // Show "You Lost SIUUU" UI
            if (youLostUI != null)
            {
                try
                {
                    youLostUI.SetActive(true);
                    Debug.Log("*** YOU LOST UI SHOWN ***");
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"Error showing You Lost UI: {e.Message}");
                }
            }
            else
            {
                Debug.LogError("youLostUI is NULL - cannot show 'You Lost' screen!");
            }
            
            // Show CR7 image (left)
            if (cr7Image != null)
            {
                try
                {
                    cr7Image.SetActive(true);
                    Debug.Log("*** CR7 IMAGE SHOWN ***");
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"Error showing CR7 image: {e.Message}");
                }
            }
            else
            {
                Debug.LogWarning("cr7Image is NULL - CR7 image not assigned!");
            }
            
            // Show CR7 image (right)
            if (cr7Image2 != null)
            {
                try
                {
                    cr7Image2.SetActive(true);
                    Debug.Log("*** CR7 IMAGE2 SHOWN ***");
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"Error showing CR7 image2: {e.Message}");
                }
            }
            else
            {
                Debug.LogWarning("cr7Image2 is NULL - CR7 image2 not assigned!");
            }
            
            // Ensure we do not schedule any more rounds
            gameActive = false;
        }
    }

    private void ResetBallInternal()
    {
        if (ballTargeting != null)
        {
            ballTargeting.ResetBall();
        }
    }

    // Called by BallTargeting when the ball collides/overlaps with the goalkeeper
    public void RegisterSaveByCollision()
    {
        if (!gameActive) return;
        
        // Mark goalkeeper as being at the correct position (they touched the ball)
        goalkeeperChoice = selectedTarget; // force save condition
        
        // Reset goalkeeper immediately to prevent floating
        if (goalkeeperMovement != null)
        {
            goalkeeperMovement.ResetToOriginalPosition();
        }
        
        EndRound();
        
        // Don't let EndRound reset or continue - we already handled it
        // The save logic in EndRound will increment score and continue game
    }

    public GoalPosition GetSelectedTarget()
    {
        return selectedTarget;
    }

    public bool IsGameActive()
    {
        return gameActive;
    }

    public void ResetGame()
    {
        currentGoals = 0;
        currentSaves = 0;
        gameOver = false;
        gameActive = false;
        roundEnding = false; // Iterate any stuck state
        
        // Hide "You Lost" UI if showing
        if (youLostUI != null)
        {
            youLostUI.SetActive(false);
        }
        
        Debug.Log("Game Reset! Starting fresh...");
        StartNewRound();
    }

    public bool IsGameOver()
    {
        return gameOver;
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
