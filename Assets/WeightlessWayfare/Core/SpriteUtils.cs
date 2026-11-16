using UnityEngine;

namespace WeightlessWayfare
{
    public static class SpriteUtils
    {
        public static void SetSpriteForward(Transform transform, Vector2 forward, SpriteRenderer sprite)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, Vector2.SignedAngle(Vector2.right, forward));
            sprite.flipY = Vector2.Dot(forward.normalized, Vector2.left) > 0;
        }
    }
}
