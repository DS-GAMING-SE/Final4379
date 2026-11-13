using DSGameUtils;
using System;
using UnityEngine;
using UnityEngine.Events;

namespace WeightlessWayfare
{
    public class Button : MonoBehaviour, IPushable
    {
        [Header("Functionality")]
        [SerializeField]
        private bool toggle;
        public UnityEvent OnPressed;
        public UnityEvent OnUnpressed;
        [NonSerialized]
        public bool pressed;
        [Header("Visuals")]
        [SerializeField, AutoFillSerializedComponent]
        private MeshRenderer meshRenderer;
        [SerializeField]
        private Light light;
        [SerializeField]
        private Material offMaterial;
        [SerializeField]
        private Color offColor;
        [SerializeField]
        private Material onMaterial;
        [SerializeField]
        private Color onColor;

        private void Start()
        {
            meshRenderer.sharedMaterial = offMaterial;
            light.color = offColor;
        }
        public void Push(Vector2 direction)
        {
            if ((!pressed || toggle) && Vector3.Dot(direction.ToVector3XY(), -transform.up) < -0.5f)
            {
                SetPressed(!pressed);
            }
        }
        public void SetPressed(bool pressed)
        {
            this.pressed = pressed;
            if (pressed)
            {
                meshRenderer.sharedMaterial = onMaterial;
                light.color = onColor;
                OnPressed?.Invoke();
            }
            else
            {
                meshRenderer.sharedMaterial = offMaterial;
                light.color= offColor;
                OnUnpressed?.Invoke();
            }
        }
    }
}
