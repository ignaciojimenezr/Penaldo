using UnityEngine;
using Assets.SuperGoalie.Scripts.Managers;

public class BallTargeting : MonoBehaviour
{
    [Header("Ball Settings")]
    public float moveSpeed = 25f; // Increased for faster ball movement
    public float arcHeight = 0f;  // Set to 0 for straight shots (no curve)
    public Transform ballTransform; // Reference to the actual ball GameObject (will find if null)
    
    private Vector3 startPosition;
    private Vector3 targetPosition;
    private bool isMoving = false;
    private float journeyTime;
    private float startTime;

    private Vector3 ballStartPosition;
    private Rigidbody ballRigidbody;
    private bool savedByCollision = false;

    private void Start()
    {
        EnsureBallTransform();
        
        // ALWAYS disable gravity on the ball for straight line movement
        if (ballRigidbody != null)
        {
            ballRigidbody.useGravity = false;
            ballRigidbody.isKinematic = true;
            Debug.Log("Ball gravity DISABLED for straight movement");
        }
        
        startPosition = ballTransform.position;
        ballStartPosition = ballTransform.position;
        Debug.Log("=== BallTargeting STARTED ===");
        Debug.Log($"Ball initial position: {ballStartPosition}");
        Debug.Log($"Ball Rigidbody: {ballRigidbody != null}");
        Debug.Log($"Ball transform: {ballTransform.name}");
    }

    // Ensure references to the actual Ball object are present
    public void EnsureBallTransform()
    {
        // Find the ball transform if not assigned
        if (ballTransform == null)
        {
            // Try to find a ball by tag
            GameObject ball = GameObject.FindGameObjectWithTag("Ball");
            if (ball != null)
            {
                ballTransform = ball.transform;
                ballRigidbody = ball.GetComponent<Rigidbody>();
            }
            else
            {
                // Use self if no ball found
                ballTransform = transform;
                ballRigidbody = GetComponent<Rigidbody>();
                Debug.Log("Using self as ball");
            }
        }
        else
        {
            ballRigidbody = ballTransform.GetComponent<Rigidbody>();
        }
    }

    public void LaunchBall(Vector3 target)
    {
        // Safety: ensure references are set in case this was called first-frame
        EnsureBallTransform();
        
        // Re-enable controller in case it was disabled after a save
        enabled = true;

        targetPosition = target;
        startPosition = ballTransform.position;
        isMoving = true;
        startTime = Time.time;
        
        // Play ball kick sound
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayBallKickedSound();
        }
        
        // Calculate journey time based on distance
        float distance = Vector3.Distance(startPosition, targetPosition);
        journeyTime = distance / moveSpeed;
        
    }

    private void Update()
    {
        if (!isMoving) return;

        float distanceCovered = (Time.time - startTime) * moveSpeed;
        float journeyProgress = distanceCovered / (journeyTime * moveSpeed);

        if (journeyProgress >= 1f)
        {
            // Ball reached target
            ballTransform.position = targetPosition;
            isMoving = false;
            OnBallReachedTarget();
        }
        else
        {
            // Move ball in straight line (no arc)
            Vector3 currentPos = Vector3.Lerp(startPosition, targetPosition, journeyProgress);
            
            ballTransform.position = currentPos;
        }
    }

    private void OnBallReachedTarget()
    {
        Debug.Log($"=== BALL REACHED TARGET at Time={Time.time} ===");
        Debug.Log($"Target position: {targetPosition}");
        Debug.Log($"savedByCollision flag: {savedByCollision}");
        
        if (savedByCollision)
        {
            Debug.Log("✅ SAVE: Keeper touched ball!");
            savedByCollision = false;
            if (GoalGridManager.Instance != null)
            {
                GoalGridManager.Instance.RegisterSaveByCollision();
                return;
            }
        }
        
        Debug.Log("❌ NO SAVE: Ball reached target. This is a GOAL!");
        
        // Show UI immediately on goal - no delay
        CheckResult();
    }
    
    private void CheckResult()
    {
        // End the round after checking if goal was scored
        if (GoalGridManager.Instance != null)
        {
            GoalGridManager.Instance.EndRound();
        }
        else
        {
            Debug.LogError("GoalGridManager.Instance is NULL!");
        }
    }

    public bool IsMoving()
    {
        return isMoving;
    }

    public void ResetBall()
    {
        Debug.Log($"=== RESETTING BALL at Time={Time.time} ===");
        Debug.Log($"From position: {ballTransform.position}");
        Debug.Log($"To position: {ballStartPosition}");
        
        isMoving = false;
        ballTransform.position = ballStartPosition;
        
        // Keep gravity disabled and kinematic (ball always moves straight)
        if (ballRigidbody != null)
        {
            ballRigidbody.isKinematic = true;
            ballRigidbody.useGravity = false;
            ballRigidbody.velocity = Vector3.zero;
        }
        
    }

    // Hard stop any movement or scheduled callbacks
    public void Halt()
    {
        isMoving = false;
        CancelInvoke();
        if (ballRigidbody != null)
        {
            ballRigidbody.velocity = Vector3.zero;
            ballRigidbody.angularVelocity = Vector3.zero;
        }
    }

    public void DisableController()
    {
        Halt();
        enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isMoving) return;

        // Robust goalkeeper detection without requiring a specific tag to exist
        bool isGoalkeeper =
            other.GetComponentInParent<GoalkeeperMovement>() != null ||
            other.GetComponent<GoalkeeperMovement>() != null ||
            other.gameObject.name.ToLower().Contains("goalkeeper");

        if (!isGoalkeeper) return;

        Debug.Log($"*** COLLISION DETECTED with {other.gameObject.name} - setting savedByCollision to TRUE ***");
        
        savedByCollision = true;
        isMoving = false;
        Halt();

        // End immediately as a SAVE and reset to penalty spot
        if (GoalGridManager.Instance != null)
        {
            GoalGridManager.Instance.RegisterSaveByCollision();
        }
    }

    // Enable physics so the ball drops naturally (used when a goal is scored)
    public void EnableGravityDrop()
    {
        if (ballRigidbody != null)
        {
            ballRigidbody.isKinematic = false;
            ballRigidbody.useGravity = true;
            ballRigidbody.velocity = Vector3.zero;
            ballRigidbody.angularVelocity = Vector3.zero;
        }
    }
}
