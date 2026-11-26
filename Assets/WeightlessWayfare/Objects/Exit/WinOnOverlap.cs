using UnityEngine;

namespace WeightlessWayfare
{
    public class WinOnOverlap : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            if (GameController.instance)
            {
                GameController.instance.Win();
            }
        }
    }
}
