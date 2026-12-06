using DG.Tweening;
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
        private Light[] lights;
        [Space]
        [SerializeField]
        private Material lightOffMaterial;
        [SerializeField]
        private Material lightOnMaterial;
        [Space]
        [SerializeField]
        private Color lightOffColor;
        [SerializeField]
        private Color lightOnColor;
        [Space]
        [SerializeField]
        private AudioClip soundOnOpened;
        [SerializeField]
        private float soundOnOpenedVolume = 1f;
        [SerializeField]
        private AudioClip soundOnClosed;
        [SerializeField]
        private float soundOnClosedVolume = 1f;
        [SerializeField]
        private GameObject[] setActiveWhenOn;

        public void SetDoorOpened(bool newOpen)
        {
            if (newOpen == open) return;

            open = newOpen;
            var tween = door.transform.DOScaleY(0f, 0.3f);
            if (!newOpen) tween.From();
            if (open)
            {
                if (soundOnOpened) SoundEffectManager.PlaySound(soundOnOpened, soundOnOpenedVolume);
            }
            else
            {
                if (soundOnClosed) SoundEffectManager.PlaySound(soundOnClosed, soundOnClosedVolume);
            }
            foreach (var renderer in lightRenderers)
            {
                renderer.sharedMaterial = open ? lightOnMaterial : lightOffMaterial;
            }
            foreach (var light in lights)
            {
                light.color = open ? lightOnColor : lightOffColor;
            }
            if (setActiveWhenOn != null)
            {
                foreach (var item in setActiveWhenOn)
                {
                    item.SetActive(newOpen);
                }
            }
        }
    }
}
