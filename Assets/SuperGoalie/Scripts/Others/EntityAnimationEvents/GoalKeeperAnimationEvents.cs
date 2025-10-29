using Assets.SuperGoalie.Scripts.Entities;
using Assets.SuperGoalie.Scripts.States.GoalKeeperStates.Idle.MainState;
using System;
using UnityEngine;

namespace Assets.SuperGoalie.Scripts.Others.EntitiesAnimationEvents
{
    public class GoalKeeperAnimationEvents : MonoBehaviour
    {
        public GoalKeeper Owner;

        public void GoToIdleState()
        {
            Owner.FSM.ChangeState<IdleMainState>();
        }

        public void GoToSleepState()
        {
            // Intentionally left blank; reserved for future animation event
        }

        public void OnAnimatorIK(int layerIndex)
        {
            if (Owner != null && Owner.FSM != null)
            {
                Owner.FSM.OnAnimatorIK(layerIndex);
            }
        }

        private void OnAnimatorMove()
        {
            if (Owner != null && Owner.FSM != null)
            {
                Owner.FSM.OnAnimatorMove();
            }
        }
    }
}
