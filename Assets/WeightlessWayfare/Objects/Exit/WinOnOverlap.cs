using UnityEngine;

namespace WeightlessWayfare
{
    public class WinOnOverlap : MonoBehaviour
    {
        [SerializeField]
        public AudioClip sound;
        [SerializeField]
        public float soundVolume = 1f;

        private void OnTriggerEnter(Collider other)
        {
            if (GameController.instance)
            {
                if (sound) SoundEffectManager.PlaySound(sound, soundVolume);
                GameController.instance.Win();
            }
        }
    }
}
