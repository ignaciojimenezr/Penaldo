using UnityEngine;
using System.Collections;

public class GoalkeeperMovement : MonoBehaviour
{
    [Header("Animation Speed Control")]
    public float diveAnimationSpeed = 4000f;  // How fast the dive animation plays (5x speed)
    
    private Vector3 originalPosition;
    private Vector3 targetPosition;
    private GoalGridManager goalGridManager;
    private Animator goalkeeperAnimator;
    private Assets.SimpleSteering.Scripts.Movement.RPGMovement rpgMovement;
    private Assets.SuperGoalie.Scripts.Entities.GoalKeeper goalKeeper;
    private Assets.SuperGoalie.Scripts.FSMs.GoalKeeperFSM fsm;
    
    private void Start()
    {
        originalPosition = transform.position;
        goalGridManager = GoalGridManager.Instance;
        
        // Get components
        goalkeeperAnimator = GetComponentInChildren<Animator>();
        rpgMovement = GetComponent<Assets.SimpleSteering.Scripts.Movement.RPGMovement>();
        goalKeeper = GetComponent<Assets.SuperGoalie.Scripts.Entities.GoalKeeper>();
        fsm = GetComponent<Assets.SuperGoalie.Scripts.FSMs.GoalKeeperFSM>();
        
        if (goalkeeperAnimator != null)
        {
            goalkeeperAnimator.enabled = true;
            Debug.Log("Animator found and enabled!");
        }
        else
        {
            Debug.LogError("Animator NOT found!");
        }
        
        if (rpgMovement != null)
        {
            Debug.Log($"RPGMovement found! Speed: {rpgMovement.Speed}");
        }
        else
        {
            Debug.LogError("RPGMovement NOT found!");
        }
        
        // Ensure Z position is at goal line (55)
        originalPosition.z = 55f;
        originalPosition.y = 0f; // Goalkeeper should be at ground level (Y=0 is the ground)
        transform.position = originalPosition;
        
        Debug.Log($"Goalkeeper starting position: {originalPosition}");
    }
    
    private void Update()
    {
        // Movement is now instant, this is just for cleanup if needed
    }
    
    private void ResetAnimatorSpeed()
    {
        if (goalkeeperAnimator != null)
        {
            goalkeeperAnimator.speed = 1f;
            goalkeeperAnimator.ResetTrigger("Dive");
            goalkeeperAnimator.SetTrigger("Exit");
            
            // Force return to idle state
            goalkeeperAnimator.Play("Idle");
        }
    }

    public void MoveToPosition(string key)
    {
        if (goalGridManager == null) 
        {
            Debug.LogError("GoalGridManager not found!");
            return;
        }
        
        // Find the position for this key
        foreach (var position in goalGridManager.goalPositions)
        {
            if (position.key == key.ToLower())
            {
                targetPosition = position.worldPosition;
                
                Debug.Log($"=== Triggering dive to {key} at {targetPosition} ===");
                Debug.Log($"Goalkeeper current position: {transform.position}");
                
                // Calculate animation parameters based on the target position
                // Use world position directly (goalkeeper is rotated 180 degrees, so local space is inverted)
                Vector3 relativePos = targetPosition - transform.position;
                Debug.Log($"Relative position (world): {relativePos}");
                
                // Calculate Turn parameter (-1 for left, 0 for center, 1 for right)
                // Goalkeeper faces backwards, so X is inverted
                float turn = 0f;
                if (relativePos.x < -0.5f)
                    turn = 1f;   // Dive right (to goalkeeper's right)
                else if (relativePos.x > 0.5f)
                    turn = -1f;  // Dive left (to goalkeeper's left)
                else
                    turn = 0f;   // Dive forward
                
                // Calculate Height parameter (0 for low, 1 for high) based on TARGET Y position
                float height = 0f;
                if (targetPosition.y >= 1.6f)
                    height = 1f;   // High dive (top corners - q, r at Y=1.5)
                else if (targetPosition.y >= 0.8f)
                    height = 0.5f; // Medium dive
                else
                    height = 0f;   // Low dive (bottom corners - a, f at Y=0.5)
                
                // INSTANTLY move to target position (ignore animation timing)
                transform.position = targetPosition;
                
                // Start the dive animation to play in background
                
                // Set animation parameters
                if (goalkeeperAnimator != null)
                {
                    goalkeeperAnimator.SetFloat("Height", height);
                    goalkeeperAnimator.SetFloat("Turn", turn);
                    goalkeeperAnimator.SetTrigger("Dive");
                    
                    // SPEED UP the dive animation
                    goalkeeperAnimator.speed = diveAnimationSpeed;
                    
                    Debug.Log($"Triggered Dive with Height={height}, Turn={turn}, Speed={diveAnimationSpeed}x");
                    
                    // Reset speed after a short delay
                    Invoke(nameof(ResetAnimatorSpeed), 0.5f);
                }
                else
                {
                    Debug.LogError("Animator is NULL - cannot play dive animation!");
                }
                
                // Disable RPGMovement if it exists (we'll handle movement manually)
                if (rpgMovement != null)
                {
                    rpgMovement.SetSteeringOff();
                }
                
                return;
            }
        }
        
        Debug.LogError($"Position for key '{key}' not found!");
    }

    public void ResetToOriginalPosition()
    {
        // Cancel any pending invoke calls (like ResetAnimatorSpeed)
        CancelInvoke();
        
        Debug.Log($"BEFORE RESET: transform.position = {transform.position}");
        transform.position = originalPosition;
        Debug.Log($"AFTER RESET: transform.position = {transform.position}, originalPosition = {originalPosition}");
        
        // Stop movement and return to idle
        if (rpgMovement != null)
        {
            rpgMovement.SetSteeringOff();
        }
        
        // Reset to idle animation
        if (goalkeeperAnimator != null)
        {
            goalkeeperAnimator.ResetTrigger("Dive");
            goalkeeperAnimator.SetTrigger("Exit");
            goalkeeperAnimator.speed = 1f; // Reset speed
            
            // Force return to idle state immediately
            goalkeeperAnimator.Play("Idle");
        }
        
        Debug.Log("Goalkeeper reset to original position");
    }

    public bool IsMoving()
    {
        // Not using this anymore since movement is instant
        return false;
    }
}
