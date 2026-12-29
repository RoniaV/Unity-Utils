using UnityEditor;
using UnityEditor.ShortcutManagement;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace ToolTemplates.Menus
{
    /// <summary>Shows equivalent dynamic menus in IMGUI and UI Toolkit.</summary>
    public class MenuWindow : EditorWindow
    {
        [MenuItem("Tools/Templates/Selection Menus")]
        [Shortcut("Tool Templates/Selection Menus")]
        private static void Open()
        {
            GetWindow<MenuWindow>("Selection Menus");
        }

        [ClutchShortcut("Tool Templates/Hold Selection Count", typeof(MenuWindow))]
        private static void ShowCount(ShortcutArguments args)
        {
            MenuWindow window = (MenuWindow)args.context;

            if (args.stage == ShortcutStage.Begin)
                window.ShowNotification(new GUIContent($"Selected: {Selection.objects.Length}"));
            else
                window.RemoveNotification();
        }

        public void CreateGUI()
        {
            ToolbarMenu menu = new ToolbarMenu { text = "Selection (UI Toolkit)" };
            menu.menu.AppendAction("Clear", action => Selection.objects = new Object[0],
                action => Selection.objects.Length > 0 ? DropdownMenuAction.Status.Normal : DropdownMenuAction.Status.Disabled);
            menu.menu.AppendSeparator();
            menu.menu.AppendAction("Ping Active", action => EditorGUIUtility.PingObject(Selection.activeObject),
                action => Selection.activeObject != null ? DropdownMenuAction.Status.Normal : DropdownMenuAction.Status.Disabled);
            rootVisualElement.Add(menu);
            rootVisualElement.Add(new IMGUIContainer(DrawMenu));
        }

        private static void DrawMenu()
        {
            if (!GUILayout.Button("Selection (IMGUI)"))
                return;

            GenericMenu menu = new GenericMenu();

            foreach (Object item in Selection.objects)
            {
                Object entry = item;
                menu.AddItem(new GUIContent(entry.name.Replace('/', '-')), entry == Selection.activeObject,
                    () => EditorGUIUtility.PingObject(entry));
            }

            if (Selection.objects.Length == 0)
                menu.AddDisabledItem(new GUIContent("Nothing selected"));

            menu.ShowAsContext();
        }
    }
}
