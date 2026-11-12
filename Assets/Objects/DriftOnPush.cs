using UnityEngine;
using DSGameUtils;

namespace WeightlessWayfare
{
    public class DriftOnPush : MonoBehaviour, IPushable
    {
        [AutoFillSerializedComponent]
        public DriftMovementController driftMovementController;

        public void Push(Vector2 direction)
        {
            driftMovementController.StartMovement(direction);
        }
    }
}
