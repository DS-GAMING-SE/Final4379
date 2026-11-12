using UnityEngine;
using DSGameUtils;
using System;
using System.Collections.Generic;

namespace WeightlessWayfare
{
    public class DriftMovementController : MonoBehaviour
    {
        [AutoFillSerializedComponent]
        public new Rigidbody rigidbody;

        public bool pushOnImpact;
        public float speed;

        [HideInInspector]
        public Vector2 direction;
        [HideInInspector]
        public bool moving;
        private bool setMovingNextFrame;

        private List<Collider> recentHitColliders = new List<Collider>();

        public Action<Collider> onHit;
        public void StartMovement(Vector2 direction)
        {
            setMovingNextFrame = true;
            this.direction = direction.normalized;
            rigidbody.linearVelocity = (speed * direction).ToVector3XY();
        }
        private void FixedUpdate()
        {
            if (moving) rigidbody.linearVelocity = (speed * direction).ToVector3XY();
        }
        private void LateUpdate()
        {
            if (setMovingNextFrame)
            {
                setMovingNextFrame = false;
                moving = true;
            }
        }
        private void OnCollisionStay(Collision collision)
        {
            if (moving && collision.impulse.magnitude > (rigidbody.mass * speed) * 0.1f && collision.collider && !recentHitColliders.Contains(collision.collider))
            {
                Debug.Log(collision.impulse);
                moving = false;
                recentHitColliders.Add(collision.collider);
                Debug.Log("Hit " + collision.gameObject.name);
                if (collision.rigidbody) collision.rigidbody.linearVelocity = Vector3.zero;
                if (pushOnImpact && collision.collider.TryGetComponent<IPushable>(out var push))
                {
                    push.Push(direction);
                    Debug.Log("Push " + collision.gameObject.name);
                }
                rigidbody.linearVelocity = Vector3.zero;
                onHit?.Invoke(collision.collider);
            }
        }
        private void OnCollisionExit(Collision collision)
        {
            if (collision.collider) recentHitColliders.Remove(collision.collider);
        }

        private void OnValidate()
        {
            rigidbody.useGravity = false;
        }
    }
}
