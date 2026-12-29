using UnityEditor;
using UnityEngine;
#if UNITY_6000_5_OR_NEWER
using NameAction = UnityEditor.ProjectWindowCallback.AssetCreationEndAction;
using ObjectId = UnityEngine.EntityId;
#else
using NameAction = UnityEditor.ProjectWindowCallback.EndNameEditAction;
using ObjectId = System.Int32;
#endif

namespace UnityUtils.Creators
{
    /// <summary>Starts a Project window rename and waits for Unity to confirm the final path.</summary>
    public abstract class ProjectNameAction : NameAction
    {
        protected void Begin(string fileName, Texture2D icon)
        {
            ProjectWindowUtil.StartNameEditingIfProjectWindowExists(default(ObjectId), this, fileName, icon, null);
        }

        public override void Action(ObjectId id, string pathName, string resourceFile)
        {
            string path = pathName.Replace('\\', '/');
            int separator = path.LastIndexOf('/');

            if (separator < 0 || !path.StartsWith("Assets/") || !AssetDatabase.IsValidFolder(path.Substring(0, separator)))
            {
                Debug.LogWarning("Choose a destination inside Assets.");
                return;
            }

            Create(path.Substring(0, separator), path.Substring(separator + 1));
        }

        protected abstract void Create(string folder, string name);
    }
}
