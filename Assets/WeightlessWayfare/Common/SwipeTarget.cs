using DSGameUtils;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

namespace WeightlessWayfare
{
    public class SwipeTarget : MonoBehaviour
    {
        public float minDot = 0.9f;
        public float radius { get { return _radius; } set { _radius = value; sqrRadius = value * value; } }
        [SerializeField]
        private float _radius = 3f;
        private float sqrRadius;
        public float softRadius { get { return _softRadius; } set { _softRadius = value; sqrSoftRadius = value * value; } }
        [SerializeField]
        private float _softRadius = 2f;
        private float sqrSoftRadius;
        [SerializeField, Range(0f, 360f)]
        private float direction = 0;
        [SerializeField, Range(0f, 360f)]
        private float fov = 360;

        private void Start()
        {
            sqrRadius = _radius * radius;
            sqrSoftRadius = _softRadius * softRadius;
        }
        private void OnEnable()
        {
            InstanceTracker.Add(this);
        }
        private void OnDisable()
        {
            InstanceTracker.Remove(this);
        }
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, radius);
            if (softRadius > 0)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(transform.position, softRadius + radius);
            }
            if (fov < 360)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(transform.position, transform.position + (Quaternion.AngleAxis(direction + (fov / 2), Vector3.forward) * Vector2.right) * (radius + softRadius));
                Gizmos.color = Color.green;
                Gizmos.DrawLine(transform.position, transform.position + (Quaternion.AngleAxis(direction, Vector3.forward) * Vector2.right) * (radius + softRadius));
                Gizmos.color = Color.red;
                Gizmos.DrawLine(transform.position, transform.position + (Quaternion.AngleAxis(direction - (fov / 2), Vector3.forward) * Vector2.right) * (radius + softRadius));
            }
        }
        public bool TryAdjustSwipe(Vector3 origin, Vector2 swipe, out Vector2 adjustedSwipe)
        {
            adjustedSwipe = swipe;
            float swipeDot = minDot;
            float sqrDistance = (transform.position - origin).sqrMagnitude;
            if (sqrDistance < sqrSoftRadius + sqrRadius)
            {
                Debug.Log(Vector3.Angle((transform.position - origin).normalized, Quaternion.AngleAxis(direction, Vector3.back) * Vector2.right));
                if (Vector3.Angle((transform.position - origin).normalized, Quaternion.AngleAxis(direction, Vector3.back) * Vector2.right) < fov / 2)
                {
                    if (sqrSoftRadius > 0 && sqrDistance > sqrSoftRadius)
                    {
                        swipeDot = Mathf.Lerp(minDot, 1f, (sqrDistance - sqrRadius) / sqrSoftRadius);
                    }
                    if (Vector3.Dot(swipe.normalized, (transform.position - origin).normalized) > swipeDot)
                    {
                        adjustedSwipe = (transform.position - origin).normalized * swipe.magnitude;
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
