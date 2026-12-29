using UnityEditor;

namespace ToolTemplates.Menus
{
    /// <summary>Frames the selected scene objects in the last active Scene view.</summary>
    public static class FocusSelectionMenu
    {
        private const string Menu = "Tools/Focus Selection";


        [MenuItem(Menu)]
        private static void Execute()
        {
            SceneView.lastActiveSceneView.FrameSelected();
        }

        [MenuItem(Menu, true)]
        private static bool CanExecute()
        {
            return Selection.transforms.Length > 0 && SceneView.lastActiveSceneView != null;
        }
    }
}
