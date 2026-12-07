using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace DSGameUtils
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
#if UNITY_EDITOR
    [InitializeOnLoad]
#endif
    public class AutoFillSerializedComponent : Attribute
    {
        public bool getInChildren;
        public AutoFillSerializedComponent()
        {
            getInChildren = false;
        }
        public AutoFillSerializedComponent(bool getInChildren)
        {
            this.getInChildren = getInChildren;
        }
#if UNITY_EDITOR
        static AutoFillSerializedComponent()
        {
            ObjectFactory.componentWasAdded -= OnComponentAdded;
            ObjectFactory.componentWasAdded += OnComponentAdded;
        }
        private static void OnComponentAdded(Component component)
        {
            AutoFill(component);
        }
        private static void AutoFill(Component addedComponent)
        {
            if (!addedComponent) { return; }
            Component[] components = addedComponent.gameObject.GetComponents(typeof(MonoBehaviour));
            foreach (var component in components)
            {
                if (!component) continue;
                IEnumerable<FieldInfo> fields = component.GetType().GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                foreach (FieldInfo field in fields)
                {
                    Debug.Log(field.FieldType.Name);
                    AutoFillSerializedComponent autoFillSerializedComponent = field.GetCustomAttribute<AutoFillSerializedComponent>();
                    if (autoFillSerializedComponent != null && typeof(Component).IsAssignableFrom(field.FieldType) && 
                        (field.IsPublic || field.GetCustomAttribute<SerializeField>() != null))
                    {
                        object fieldValue = field.GetValue(component);
                        if (fieldValue == null)
                        {
                            if (!autoFillSerializedComponent.getInChildren) { field.SetValue(component, component.gameObject.GetComponent(field.FieldType)); }
                            else { field.SetValue(component, component.gameObject.GetComponentInChildren(field.FieldType)); }
                        }
                    }
                }
            }
        }
        #endif
    }
}
