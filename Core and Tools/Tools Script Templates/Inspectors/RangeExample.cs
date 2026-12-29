using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace ToolTemplates.Inspectors
{
    /// <summary>Demonstrates inspector metadata and a radius that stays valid during editing.</summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Tool Templates/Range Example")]
    [HelpURL("https://docs.unity3d.com/Manual/InspectorOptions.html")]
    public class RangeExample : MonoBehaviour
    {
        public float Radius => radius;
        public float Angle => angle;
        public Transform Target => useTarget ? target : null;
        public string Identifier => identifier;
        public string Description => description;
        public string Notes => notes;
        public Color Tint => tint;
        public Gradient Falloff => falloff;

        [Header("Detection")]
        [FormerlySerializedAs("distance")]
        [Tooltip("World space radius in metres.")]
        [SerializeField, Min(0f)] float radius = 3f;
        [SerializeField, Range(0f, 360f)] float angle = 90f;
        [SerializeField] bool useTarget;
        [SerializeField, ShowIf(nameof(useTarget))] Transform target;
        [SerializeField, ReadOnly] float diameter;
        [Separator]
        [SerializeField, Delayed] string identifier;
        [Space(6f)]
        [SerializeField, TextArea(2, 4)] string description;
        [SerializeField, Multiline(2)] string notes;
        [SerializeField, ColorUsage(true, true)] Color tint = Color.cyan;
        [SerializeField, GradientUsage(true)] Gradient falloff;
        [field: SerializeField] public bool ShowPreview { get; private set; } = true;


        void Reset()
        {
            radius = 3f;
            target = transform;
        }

        void OnValidate()
        {
            radius = Mathf.Max(0f, radius);
            diameter = radius * 2f;
        }

        [Button("Reset Angle")]
        public void ResetAngle()
        {
            angle = 90f;
        }
    }

    /// <summary>Displays a field when a sibling boolean is enabled.</summary>
    public class ShowIfAttribute : PropertyAttribute
    {
        public string Condition { get; }


        public ShowIfAttribute(string condition)
        {
            Condition = condition;
        }
    }

    /// <summary>Inserts a horizontal rule before a property.</summary>
    public class SeparatorAttribute : PropertyAttribute
    {
    }

    /// <summary>Exposes a parameterless action in the example inspector.</summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class ButtonAttribute : Attribute
    {
        public string Label { get; }


        public ButtonAttribute(string label)
        {
            Label = label;
        }
    }
}
