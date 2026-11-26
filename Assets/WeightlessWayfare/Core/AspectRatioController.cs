using UnityEngine;
using DSGameUtils;

namespace WeightlessWayfare
{
    public class AspectRatioController : MonoBehaviour
    {
        [SerializeField]
        private float targetAspectRatio = 0.6666f;
        [SerializeField, AutoFillSerializedComponent]
        private Camera cam;
        [SerializeField]
        private bool lockToBottom = true;

        private void Awake()
        {
            SetCamera();
        }
        [ContextMenu("Set Camera")]
        public void SetCamera()
        {
            float currentAspectRatio = ((float)Screen.width) / Screen.height;
            if ((int)(currentAspectRatio * 100) / 100f == (int)(targetAspectRatio * 100) / 100f)
            {
                cam.rect = new Rect(0f, 0f, 1f, 1f);
            }
            if (currentAspectRatio > targetAspectRatio)
            {
                float inset = 1f - (targetAspectRatio / currentAspectRatio);
                cam.rect = new Rect(inset / 2f, 0f, 1f - inset, 1f);
            }
            else
            {
                float inset = 1f - (currentAspectRatio / targetAspectRatio);
                cam.rect = new Rect(0f, inset / 2f, 1f, 1f - inset);
            }
            if (lockToBottom)
            {
                cam.rect = new Rect(cam.rect.x, 0f, cam.rect.width, cam.rect.height);
            }
        }
    }
}
