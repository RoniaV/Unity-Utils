using UnityEditor;
using UnityEngine;

namespace ToolTemplates.Windows
{
    /// <summary>Validates a name and a position before creating a scene marker.</summary>
    public class GroupWizard : ScriptableWizard
    {
        [SerializeField] string markerName = "Marker";
        [SerializeField] Vector3 markerPosition;


        [MenuItem("Tools/Templates/Marker Wizard")]
        private static void Open()
        {
            DisplayWizard<GroupWizard>("Scene Marker", "Create");
        }

        void OnWizardUpdate()
        {
            isValid = !string.IsNullOrWhiteSpace(markerName);
            errorString = isValid ? "" : "Enter a marker name.";
        }

        void OnWizardCreate()
        {
            GameObject marker = new GameObject(markerName);
            marker.transform.position = markerPosition;
            Undo.RegisterCreatedObjectUndo(marker, "Create marker");
            Selection.activeGameObject = marker;
        }
    }
}
