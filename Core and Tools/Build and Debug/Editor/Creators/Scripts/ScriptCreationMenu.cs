using UnityEditor;

namespace UnityUtils.Creators
{
    /// <summary>Adds the script templates to the Project window Create menu.</summary>
    public static class ScriptCreationMenu
    {
        private const string Menu = "Assets/Create/Scripts/";


        [MenuItem(Menu + "MonoBehaviour", false, 110)]
        private static void CreateMonoBehaviour()
        {
            ScriptCreator.StartCreation(ScriptTemplates.MonoBehaviour, "NewBehaviour");
        }

        [MenuItem(Menu + "Scriptable Object", false, 111)]
        private static void CreateScriptableObject()
        {
            ScriptCreator.StartCreation(ScriptTemplates.ScriptableObject, "NewData");
        }

        [MenuItem(Menu + "C# Class", false, 112)]
        private static void CreateClass()
        {
            ScriptCreator.StartCreation(ScriptTemplates.Class, "NewClass");
        }

        [MenuItem(Menu + "Abstract Class", false, 113)]
        private static void CreateAbstractClass()
        {
            ScriptCreator.StartCreation(ScriptTemplates.AbstractClass, "NewBase");
        }

        [MenuItem(Menu + "Interface", false, 114)]
        private static void CreateInterface()
        {
            ScriptCreator.StartCreation(ScriptTemplates.Interface, "INewInterface");
        }

        [MenuItem(Menu + "Editor Window", false, 115)]
        private static void CreateEditorWindow()
        {
            ScriptCreator.StartCreation(ScriptTemplates.EditorWindow, "NewWindow", true);
        }

        [MenuItem(Menu + "Menu Item", false, 116)]
        private static void CreateMenuItem()
        {
            ScriptCreator.StartCreation(ScriptTemplates.MenuItem, "NewCommand", true);
        }
    }
}
