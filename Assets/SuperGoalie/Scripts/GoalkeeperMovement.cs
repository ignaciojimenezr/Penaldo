using UnityEngine;

public class GoalkeeperMovement : MonoBehaviour
{
    [Header("Animation Speed Control")]
    public float diveAnimationSpeed = 4000f;  // Bigger = faster dive animation
    
    private Vector3 originalPosition;
    private Vector3 targetPosition;
    private GoalGridManager goalGridManager;
    private Animator goalkeeperAnimator;
    private Assets.SimpleSteering.Scripts.Movement.RPGMovement rpgMovement;
    
    
    private void Start()
    {
        originalPosition = transform.position;
        goalGridManager = GoalGridManager.Instance;
        
        // Grab the components we need from this object
        goalkeeperAnimator = GetComponentInChildren<Animator>();
        rpgMovement = GetComponent<Assets.SimpleSteering.Scripts.Movement.RPGMovement>();
        
        
        if (goalkeeperAnimator != null)
        {
            goalkeeperAnimator.enabled = true;
        }
        
        
        
        
        // Make sure the keeper starts on the goal line (Z = 55) and on the ground
        originalPosition.z = 55f;
        originalPosition.y = 0f; // Goalkeeper should be at ground level (Y=0 is the ground)
        transform.position = originalPosition;
        
    }
    
    
    // Reset the animator speed to 1x
    private void ResetAnimatorSpeed()
    {
        if (goalkeeperAnimator != null)
        {
            goalkeeperAnimator.speed = 1f;
            goalkeeperAnimator.ResetTrigger("Dive");
            goalkeeperAnimator.SetTrigger("Exit");
            
            // Jump the animation back to the Idle state
            goalkeeperAnimator.Play("Idle");
        }
    }

    public void MoveToPosition(string key)
    {
        // Instantly move the keeper to the requested corner and trigger a fast dive animation.
        if (goalGridManager == null) 
        {
            return;
        }
        
        foreach (var position in goalGridManager.goalPositions)
        {
            if (position.key == key.ToLower())
            {
                targetPosition = position.worldPosition;
                
                Vector3 relativePos = targetPosition - transform.position;
                
                float turn = 0f;
                if (relativePos.x < -0.5f)
                    turn = 1f;   // Dive right (to goalkeeper's right)
                else if (relativePos.x > 0.5f)
                    turn = -1f;  // Dive left (to goalkeeper's left)
                else
                    turn = 0f;   // Dive forward
                
                float height = 0f;
                if (targetPosition.y >= 1.6f)
                    height = 1f;   // High dive (top corners - q, r at Y=1.5)
                else if (targetPosition.y >= 0.8f)
                    height = 0.5f; // Medium dive
                else
                    height = 0f;   // Low dive (bottom corners - a, f at Y=0.5)
                
                transform.position = targetPosition;
                
                if (goalkeeperAnimator != null)
                {
                    goalkeeperAnimator.SetFloat("Height", height);
                    goalkeeperAnimator.SetFloat("Turn", turn);
                    goalkeeperAnimator.SetTrigger("Dive");
                    
                    goalkeeperAnimator.speed = diveAnimationSpeed;
                    
                    Invoke(nameof(ResetAnimatorSpeed), 0.5f);
                }
                else
                {
                }
                
                if (rpgMovement != null)
                {
                    rpgMovement.SetSteeringOff();
                }
                
                return;
            }
        }
        
    }

    public void ResetToOriginalPosition()
    {
        // Stop any delayed calls (like ResetAnimatorSpeed)
        CancelInvoke();
        
        transform.position = originalPosition;
        
        // Stop movement and go back to Idle
        if (rpgMovement != null)
        {
            rpgMovement.SetSteeringOff();
        }
        
        // Reset the animator to Idle
        if (goalkeeperAnimator != null)
        {
            goalkeeperAnimator.ResetTrigger("Dive");
            goalkeeperAnimator.SetTrigger("Exit");
            goalkeeperAnimator.speed = 1f; // Reset speed
            
            // Immediately switch to the Idle animation
            goalkeeperAnimator.Play("Idle");
        }
        
    }

    
}
