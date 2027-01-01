using System.IO;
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
    /// <summary>Starts a rename in the Project window and calls Create when the user confirms the name.</summary>
    public abstract class ProjectNameAction : NameAction
    {
        public override void Action(ObjectId id, string pathName, string resourceFile)
        {
            string folder = Path.GetDirectoryName(pathName).Replace('\\', '/');
            Create(folder, Path.GetFileName(pathName));
        }

        protected void Begin(string defaultName, Texture2D icon)
        {
            ProjectWindowUtil.StartNameEditingIfProjectWindowExists(default(ObjectId), this, defaultName, icon, null);
        }

        protected abstract void Create(string folder, string name);
    }
}
