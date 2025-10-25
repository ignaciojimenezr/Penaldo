using System;
using UnityEngine;

namespace Assets.SuperGoalie.Scripts.Entities
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(SphereCollider))]
    public class Ball : MonoBehaviour
    {
        [Tooltip("The gravity acting on the ball")]
        public float gravity = 9f;

        public delegate void BallLaunched(float flightTime, float velocity, Vector3 initial, Vector3 target);
        public BallLaunched OnBallLaunched;

        public Rigidbody Rigidbody { get; set; }
        public SphereCollider SphereCollider { get; set; }

        private void Awake()
        {
            //get the components
            Rigidbody = GetComponent<Rigidbody>();
            SphereCollider = GetComponent<SphereCollider>();

            // set the gravity of the ball (Apple Picker style - only Y-axis)
            Physics.gravity = new Vector3(0f, -gravity, 0f);
            
            // Constrain movement to X/Y plane (Apple Picker style)
            Rigidbody.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotationZ;
        }

        public void Stop()
        {
            Rigidbody.angularVelocity = Vector3.zero;
            Rigidbody.velocity = Vector3.zero;
        }

        public Vector3 FuturePosition(float time)
        {
            // Apple Picker style - simple 2D physics
            Vector3 velocity = Rigidbody.velocity;
            
            // Only consider X/Y movement (ignore Z)
            Vector3 velocity2D = new Vector3(velocity.x, velocity.y, 0f);

            // Simple physics calculation (Apple Picker style)
            float futurePositionY = Position.y + (velocity.y * time + 0.5f * -gravity * Mathf.Pow(time, 2));
            float futurePositionX = Position.x + velocity.x * time;

            // Return 2D position (Z stays at 0)
            return new Vector3(futurePositionX, futurePositionY, 0f);
        }

        public void Launch(float power, Vector3 final)
        {
            // Apple Picker style - simple 2D launch
            Vector3 initial = Position;
            
            // Only consider X/Y distance (ignore Z)
            Vector3 toTarget2D = new Vector3(final.x - initial.x, final.y - initial.y, 0f);
            
            // Simple time calculation based on horizontal distance
            float time = toTarget2D.magnitude / power;
            
            // Simple 2D velocity calculation
            Vector3 velocity2D = toTarget2D.normalized * power;
            velocity2D.y = toTarget2D.y / time + (0.5f * gravity * time);
            
            // Set velocity (Z component stays 0)
            Rigidbody.velocity = new Vector3(velocity2D.x, velocity2D.y, 0f);

            //invoke the ball launched event
            BallLaunched temp = OnBallLaunched;
            if (temp != null)
                temp.Invoke(time, power, initial, final);
        }

        public void Instance_OnBallLaunch(float power, Vector3 target)
        {
            //launch the ball
            Launch(power, target);
        }

        public Quaternion Rotation
        {
            get
            {
                return transform.rotation;
            }

            set
            {
                transform.rotation = value;
            }
        }

        public Vector3 Position
        {
            get
            {
                return transform.position;
            }

            set
            {
                // Apple Picker style - constrain Z position to 0
                transform.position = new Vector3(value.x, value.y, 0f);
            }
        }
    }
}
