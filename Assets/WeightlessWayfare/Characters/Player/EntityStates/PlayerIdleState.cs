using DSGameUtils;
using UnityEngine;

namespace WeightlessWayfare.EntityStates.Player
{
    public class PlayerIdleState : EntityState
    {
        [ConfigSerializeField]
        public AudioClip flightAudio { get { return (AudioClip)config.serializedObjects[0]; } }
        [ConfigSerializeField]
        public GameObject flightEffectPrefab { get { return (GameObject)config.serializedObjects[1]; } }
        public override void OnEnter()
        {
            base.OnEnter();
            animator.Play("Idle");
            InputHandler.instance.Swipe += Swipe;
        }

        private void Swipe(Vector2 obj)
        {
            obj = AdjustSwipe(obj);
            SpriteUtils.SetSpriteForward(transform, obj.normalized, sprite);
            if (flightAudio) SoundEffectManager.PlaySound(flightAudio, 0.6f);
            if (WeightlessWayfare.GameController.instance) WeightlessWayfare.GameController.instance.PlayerAction();
            if (flightEffectPrefab) EffectManager.SimpleEffect(flightEffectPrefab, gameObject.transform.position, Quaternion.LookRotation(-obj.normalized));
            if (Physics.SphereCast(transform.position, 0.1f, obj, out var info, 1f, LayerCatalog.objectMask))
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
        private Vector2 AdjustSwipe(Vector2 orig)
        {
            foreach (var target in InstanceTracker.GetList<SwipeTarget>())
            {
                if (target.TryAdjustSwipe(transform.position, orig, out var adjustedSwipe))
                {
                    return adjustedSwipe;
                }
            }
            return orig;
        }

        public override void OnExit()
        {
            if (InputHandler.instance) InputHandler.instance.Swipe -= Swipe;
            base.OnExit();
        }
    }
}
