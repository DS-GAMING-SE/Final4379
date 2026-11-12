using UnityEngine;

namespace WeightlessWayfare.EntityStates.Player
{
    public class PlayerPushState : EntityState
    {
        private const float DURATION = 0.5f;
        public override void OnEnter()
        {
            base.OnEnter();
            animator.Play("Flight");
        }
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (fixedAge > DURATION)
            {
                outer.SetNextStateToMain();
            }
        }
        public override void OnExit()
        {
            base.OnExit();
        }
    }
}
