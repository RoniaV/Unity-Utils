using UnityEditor;

namespace UnityUtils.Creators
{
    /// <summary>Offers runtime and editor scripts in the Project creation menu.</summary>
    public static class ScriptCreationMenu
    {
        private const string Menu = "Assets/Create/Scripts/";
        private const string EditorMenu = Menu + "Editor/";


        [MenuItem(Menu + "MonoBehaviour", false, 110)]
        private static void CreateMonoBehaviour()
        {
            ScriptCreator.StartCreation("MonoBehaviour", "NewBehaviour");
        }

        [MenuItem(Menu + "Scriptable Object", false, 111)]
        private static void CreateScriptableObject()
        {
            ScriptCreator.StartCreation("ScriptableObject", "NewSettings");
        }

        [MenuItem(Menu + "C# Class", false, 112)]
        private static void CreateClass()
        {
            ScriptCreator.StartCreation("Class", "NewClass");
        }

        [MenuItem(Menu + "Abstract Class", false, 113)]
        private static void CreateAbstractClass()
        {
            ScriptCreator.StartCreation("AbstractClass", "NewBase");
        }

        [MenuItem(Menu + "Abstract MonoBehaviour", false, 114)]
        private static void CreateAbstractBehaviour()
        {
            ScriptCreator.StartCreation("AbstractBehaviour", "NewBaseBehaviour");
        }

        [MenuItem(Menu + "Interface", false, 115)]
        private static void CreateInterface()
        {
            ScriptCreator.StartCreation("Interface", "INewContract");
        }

        [MenuItem(Menu + "Extension Methods", false, 116)]
        private static void CreateExtensions()
        {
            ScriptCreator.StartCreation("Extensions", "TransformExtensions");
        }

        [MenuItem(Menu + "Generic Class", false, 117)]
        private static void CreateGenericClass()
        {
            ScriptCreator.StartCreation("GenericClass", "NewContainer");
        }

        [MenuItem(EditorMenu + "Custom Inspector...", false, 118)]
        private static void CreateCustomInspector()
        {
            ScriptTargetWindow.Open(false);
        }

        [MenuItem(EditorMenu + "Editor Window (IMGUI)", false, 119)]
        private static void CreateIMGUIWindow()
        {
            ScriptCreator.StartCreation("IMGUIWindow", "NewWindow", true);
        }

        [MenuItem(EditorMenu + "Editor Window (UI Toolkit)", false, 120)]
        private static void CreateToolkitWindow()
        {
            ScriptCreator.StartCreation("ToolkitWindow", "NewToolkitWindow", true);
        }

        [MenuItem(EditorMenu + "Property Drawer...", false, 121)]
        private static void CreatePropertyDrawer()
        {
            ScriptTargetWindow.Open(true);
        }

        [MenuItem(EditorMenu + "Property Attribute", false, 122)]
        private static void CreatePropertyAttribute()
        {
            ScriptCreator.StartCreation("PropertyAttribute", "NewAttribute");
        }

        [MenuItem(EditorMenu + "Menu Item", false, 123)]
        private static void CreateMenuItem()
        {
            ScriptCreator.StartCreation("MenuItem", "NewCommand", true);
        }

        [MenuItem(EditorMenu + "Editor Tool", false, 124)]
        private static void CreateEditorTool()
        {
            ScriptCreator.StartCreation("EditorTool", "NewTool", true);
        }

        [MenuItem(EditorMenu + "Scene Overlay", false, 125)]
        private static void CreateSceneOverlay()
        {
            ScriptCreator.StartCreation("SceneOverlay", "NewOverlay", true);
        }

        [MenuItem(EditorMenu + "Asset Postprocessor", false, 126)]
        private static void CreateAssetPostprocessor()
        {
            ScriptCreator.StartCreation("AssetPostprocessor", "NewPostprocessor", true);
        }

        [MenuItem(EditorMenu + "Scripted Importer", false, 127)]
        private static void CreateScriptedImporter()
        {
            ScriptCreator.StartCreation("ScriptedImporter", "NewImporter", true);
        }
    }
}
