using UnityEngine;

namespace WeightlessWayfare.EntityStates.Player
{
    public class PlayerIdleState : EntityState
    {
        public override void OnEnter()
        {
            base.OnEnter();
            animator.Play("Idle");
            InputHandler.instance.Swipe += Swipe;
        }

        private void Swipe(Vector2 obj)
        {
            transform.SetSpriteForward(obj, sprite);
            if (Physics.Raycast(transform.position, obj, out var info, 1f, LayerCatalog.objectMask))
            {
                if (info.collider && info.collider.TryGetComponent<IPushable>(out var pushable))
                {
                    pushable.Push(obj.normalized);
                    outer.SetNextState(typeof(PlayerPushState));
                    return;
                }
            }
            outer.SetNextState(typeof(PlayerFlightState));
        }

        public override void OnExit()
        {
            if (InputHandler.instance) InputHandler.instance.Swipe -= Swipe;
            base.OnExit();
        }
    }
}
