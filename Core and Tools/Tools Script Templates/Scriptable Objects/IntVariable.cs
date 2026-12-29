using System;
using UnityEngine;

namespace ToolTemplates.Data
{
    /// <summary>Keeps the live value separate from the serialized starting value.</summary>
    [CreateAssetMenu(menuName = "Tool Templates/Int Variable")]
    public class IntVariable : ScriptableObject
    {
        public event Action<int> Changed;

        public int Value { get; private set; }

        [SerializeField] int initialValue = 10;


        void OnEnable()
        {
            Value = initialValue;
        }

        public void ResetValue()
        {
            Set(initialValue);
        }

        public void Set(int value)
        {
            if (Value == value)
                return;

            Value = value;
            Changed?.Invoke(value);
        }
    }
}
