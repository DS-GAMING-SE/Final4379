using DSGameUtils;
using System;
using UnityEngine;
using UnityEngine.Events;

namespace WeightlessWayfare
{
    public class ButtonObject : MonoBehaviour, IPushable
    {
        [Header("Functionality")]
        [SerializeField]
        private bool toggle;
        public UnityEvent OnPressed;
        public UnityEvent OnUnpressed;
        public UnityEvent<bool> PressChanged;
        [NonSerialized]
        public bool pressed;
        [Header("Visuals")]
        [SerializeField, AutoFillSerializedComponent]
        private MeshRenderer meshRenderer;
        [SerializeField]
        private new Light light;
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
            if (pressed == this.pressed) return;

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
            PressChanged?.Invoke(pressed);
        }
    }
}
