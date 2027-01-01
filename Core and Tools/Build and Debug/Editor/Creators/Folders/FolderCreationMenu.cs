using UnityEditor;

namespace UnityUtils.Creators
{
    /// <summary>Adds the feature folder options to the Project window Create menu.</summary>
    public static class FolderCreationMenu
    {
        private const string Menu = "Assets/Create/Folders/";


        [MenuItem(Menu + "System", false, 80)]
        private static void CreateSystem()
        {
            FolderCreator.StartCreation("New System", "Scripts");
        }

        [MenuItem(Menu + "Complete System", false, 81)]
        private static void CreateCompleteSystem()
        {
            FolderCreator.StartCreation("New System", "Scripts", "Prefabs", "Data", "Animations", "Audio", "Visuals");
        }

        [MenuItem(Menu + "3D Object", false, 82)]
        private static void CreateObject3D()
        {
            FolderCreator.StartCreation("New 3D Object", "Scripts", "Prefabs", "3D Models", "Materials");
        }

        [MenuItem(Menu + "2D Object", false, 83)]
        private static void CreateObject2D()
        {
            FolderCreator.StartCreation("New 2D Object", "Scripts", "Prefabs", "Sprites");
        }

        [MenuItem(Menu + "UI", false, 84)]
        private static void CreateUI()
        {
            FolderCreator.StartCreation("New UI", "Scripts", "Prefabs", "Sprites", "Animations");
        }

        [MenuItem(Menu + "Editor Tool", false, 85)]
        private static void CreateEditorTool()
        {
            FolderCreator.StartCreation("New Tool", "Editor");
        }
    }
}
