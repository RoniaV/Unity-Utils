using System;
using UnityEngine;

namespace ToolTemplates.Data
{
    /// <summary>Connects publishers and listeners that share this asset.</summary>
    [CreateAssetMenu(menuName = "Tool Templates/Signal Channel")]
    public class SignalChannel : ScriptableObject
    {
        public event Action Raised;


        public void Raise()
        {
            Raised?.Invoke();
        }

        [ContextMenu("Raise In Play Mode")]
        private void RaiseFromInspector()
        {
            if (Application.isPlaying)
                Raise();
        }
    }
}
