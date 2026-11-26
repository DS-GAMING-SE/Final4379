using UnityEngine;

namespace WeightlessWayfare.EntityStates.Player
{
    public class PlayerFlightState : EntityState
    {
        public override void OnEnter()
        {
            base.OnEnter();
            animator.Play("Flight");
            driftMovementController.StartMovement(transform.right);
            driftMovementController.onHit += EndFlightOnHit;
        }

        private void EndFlightOnHit(Collider collider)
        {
            outer.SetNextStateToMain();
        }
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            transform.right = driftMovementController.direction;
        }

        public override void OnExit()
        {
            driftMovementController.onHit -= EndFlightOnHit;
            base.OnExit();
        }
    }
}
