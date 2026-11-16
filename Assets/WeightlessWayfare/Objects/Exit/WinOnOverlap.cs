using UnityEngine;

namespace WeightlessWayfare
{
    public class WinOnOverlap : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            if (LevelController.instance)
            {
                LevelController.instance.Win();
            }
        }
    }
}
