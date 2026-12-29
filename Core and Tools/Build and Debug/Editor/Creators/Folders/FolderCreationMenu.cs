using UnityEditor;

namespace UnityUtils.Creators
{
    /// <summary>Creates feature folders in the current Project directory.</summary>
    public static class FolderCreationMenu
    {
        private const string Menu = "Assets/Create/Folders/";


        [MenuItem(Menu + "System", false, 80)]
        private static void CreateSystem()
        {
            FolderCreator.StartCreation("New System", "Scripts");
        }

        [MenuItem(Menu + "3D Object", false, 81)]
        private static void CreateObject3D()
        {
            FolderCreator.StartCreation("New 3D Object", "Scripts", "Prefabs", "3D Models", "Materials");
        }

        [MenuItem(Menu + "2D Object", false, 82)]
        private static void CreateObject2D()
        {
            FolderCreator.StartCreation("New 2D Object", "Scripts", "Prefabs", "Sprites");
        }

        [MenuItem(Menu + "UI", false, 83)]
        private static void CreateUI()
        {
            FolderCreator.StartCreation("New UI", "Scripts", "Prefabs", "Sprites", "Animations");
        }

        [MenuItem(Menu + "Editor Tool", false, 84)]
        private static void CreateEditorTool()
        {
            FolderCreator.StartCreation("New Tool", "Editor");
        }

        [MenuItem(Menu + "Scene", false, 85)]
        private static void CreateScene()
        {
            FolderCreator.StartCreation("New Scene", "Scenes", "Scripts", "Prefabs", "Lighting");
        }

        [MenuItem(Menu + "Complete System", false, 86)]
        private static void CreateCompleteSystem()
        {
            FolderCreator.StartCreation("New System", "Scripts", "Prefabs", "Data", "Animations", "Audio", "Visuals");
        }

        [MenuItem(Menu + "From Preset...", false, 87)]
        private static void CreateFromPreset()
        {
            FolderPresetWindow.Open();
        }
    }
}
