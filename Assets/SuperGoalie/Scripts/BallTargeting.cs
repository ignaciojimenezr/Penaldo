using UnityEngine;
using Assets.SuperGoalie.Scripts.Managers;

public class BallTargeting : MonoBehaviour
{
    [Header("Ball Settings")]
    public float moveSpeed = 25f; // Increased for faster ball movement
    public float arcHeight = 0f;  // Set to 0 for straight shots (no curve)
    public Transform ballTransform; // Reference to the actual ball GameObject (will find if null)
    
    // variables for the ball movement
    private Vector3 startPosition;
    private Vector3 targetPosition;
    private bool isMoving = false;
    private float journeyTime;
    private float startTime;

    // variables for the ball reset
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
        }
        
        startPosition = ballTransform.position;
        ballStartPosition = ballTransform.position;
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
            }
        }
        else
        {
            ballRigidbody = ballTransform.GetComponent<Rigidbody>();
        }
    }

    public void LaunchBall(Vector3 target)
    {
        // makes sure the ball is in the correct position and has the correct rigidbody
        EnsureBallTransform();
        
        // enables the ball targeting script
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
        
        if (savedByCollision)
        {
            savedByCollision = false;
            if (GoalGridManager.Instance != null)
            {
                GoalGridManager.Instance.RegisterSaveByCollision();
                return;
            }
        }
        
        
        // Show UI on goal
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
        }
    }

    public bool IsMoving()
    {
        return isMoving;
    }

    public void ResetBall()
    {
        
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

    // stops the ball from moving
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
    // disables the ball targeting script
    public void DisableController()
    {
        Halt();
        enabled = false;
    }

    // detects if the ball has collided with the goalkeeper
    private void OnTriggerEnter(Collider other)
    {
        if (!isMoving) return;

        // keeps track of the goalkeeper
        bool isGoalkeeper =
            other.GetComponentInParent<GoalkeeperMovement>() != null ||
            other.GetComponent<GoalkeeperMovement>() != null ||
            other.gameObject.name.ToLower().Contains("goalkeeper");

        if (!isGoalkeeper) return;

        
        savedByCollision = true;
        isMoving = false;
        Halt();

        // ends the round as a save and resets to penalty spot
        if (GoalGridManager.Instance != null)
        {
            GoalGridManager.Instance.RegisterSaveByCollision();
        }
    }

}
