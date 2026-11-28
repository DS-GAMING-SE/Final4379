using UnityEngine;
using DSGameUtils;
using System;
using System.Collections.Generic;
using System.Collections;

namespace WeightlessWayfare
{
    public class DriftMovementController : MonoBehaviour
    {
        [AutoFillSerializedComponent]
        public new Rigidbody rigidbody;
        [Space]
        [SerializeField]
        public AudioClip soundOnImpact;
        [SerializeField]
        public float soundOnImpactVolume = 1f;
        public bool pushOnImpact;
        [Space]
        public float speed;

        [HideInInspector]
        public Vector2 direction;
        [HideInInspector]
        public bool moving;

        public Action<Collider> onHit;
        public void StartMovement(Vector2 direction)
        {
            this.direction = direction.normalized;
            rigidbody.linearVelocity = (speed * direction).ToVector3XY();
            StartCoroutine(SetMovingNextFrame());
        }
        private void FixedUpdate()
        {
            if (moving) rigidbody.linearVelocity = (speed * direction).ToVector3XY();
        }
        private IEnumerator SetMovingNextFrame()
        {
            yield return new WaitForEndOfFrame();
            moving = true;
        }
        private void OnCollisionStay(Collision collision)
        {
            if (moving && collision.impulse.magnitude > 0f && collision.collider)
            {
                Debug.Log(collision.impulse);
                moving = false;
                Debug.Log("Hit " + collision.gameObject.name);
                if (collision.rigidbody) collision.rigidbody.linearVelocity = Vector3.zero;
                if (pushOnImpact && collision.collider.TryGetComponent<IPushable>(out var push))
                {
                    push.Push(direction);
                    Debug.Log("Push " + collision.gameObject.name);
                }
                rigidbody.linearVelocity = Vector3.zero;
                if (soundOnImpact) SoundEffectManager.PlaySound(soundOnImpact, soundOnImpactVolume);
                onHit?.Invoke(collision.collider);
            }
        }

        private void OnValidate()
        {
            rigidbody.useGravity = false;
        }
    }
}
