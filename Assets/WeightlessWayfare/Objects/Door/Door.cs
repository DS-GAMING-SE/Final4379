using UnityEngine;

namespace WeightlessWayfare
{
    public class Door : MonoBehaviour
    {
        public bool open;
        [SerializeField]
        private GameObject door;

        [Header("Visuals")]
        [SerializeField]
        private MeshRenderer[] lightRenderers;
        [SerializeField]
        private Material lightOffMaterial;
        [SerializeField]
        private Material lightOnMaterial;
        [SerializeField]
        private Light[] lights;
        [SerializeField]
        private Color lightOffColor;
        [SerializeField]
        private Color lightOnColor;

        public void SetDoorOpened(bool newOpen)
        {
            if (newOpen == open) return;

            open = newOpen;
            door.SetActive(!open);
            foreach (var renderer in lightRenderers)
            {
                renderer.sharedMaterial = open ? lightOnMaterial : lightOffMaterial;
            }
            foreach (var light in lights)
            {
                light.color = open ? lightOnColor : lightOffColor;
            }
        }
    }
}
