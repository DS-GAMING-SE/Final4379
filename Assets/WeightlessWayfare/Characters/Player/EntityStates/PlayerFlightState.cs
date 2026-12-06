using DG.Tweening;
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
            sprite.transform.localScale = new Vector3(1.5f, 0.75f, 1f);
            sprite.transform.DOScale(Vector3.one, 0.4f);
        }

        private void EndFlightOnHit(Collider collider)
        {
            sprite.transform.DOPunchScale(new Vector3(-0.5f, 0.2f, 0f), 0.3f, 3, 0.1f);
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
