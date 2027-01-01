using UnityEditor;
using UnityEngine;

namespace UnityUtils.Creators
{
    /// <summary>Adds the object structures to the GameObject menu and to the Hierarchy context menu.</summary>
    public static class GameObjectCreationMenu
    {
        private const string Menu = "GameObject/Structures/";


        [MenuItem(Menu + "Visible Object", false, 10)]
        private static void CreateVisibleObject(MenuCommand command)
        {
            GameObjectCreator.Create(command, "Visible Object", "Visuals");
        }

        [MenuItem(Menu + "Weapon", false, 10)]
        private static void CreateWeapon(MenuCommand command)
        {
            GameObjectCreator.Create(command, "Weapon", "Visuals", "FirePoint");
        }

        [MenuItem(Menu + "Camera Rig", false, 10)]
        private static void CreateCameraRig(MenuCommand command)
        {
            GameObjectCreator.Create(command, "Camera Rig", root =>
            {
                GameObject pivot = GameObjectCreator.AddChild("Pivot", root);
                GameObject camera = GameObjectCreator.AddChild("Camera", pivot);

                camera.AddComponent<Camera>();
                camera.transform.localPosition = Vector3.back * 5f;
            });
        }

        [MenuItem(Menu + "Waypoint Path", false, 10)]
        private static void CreateWaypointPath(MenuCommand command)
        {
            GameObjectCreator.Create(command, "Waypoint Path", "Point 0", "Point 1");
        }

        [MenuItem(Menu + "UI Screen", false, 10)]
        private static void CreateUIScreen(MenuCommand command)
        {
            GameObjectCreator.Create(command, "UI Screen", root =>
            {
                // The Canvas is only added if the screen is not already inside one
                if (root.GetComponentInParent<Canvas>() == null)
                {
                    root.AddComponent<Canvas>();
                    root.AddComponent<UnityEngine.UI.CanvasScaler>();
                    root.AddComponent<UnityEngine.UI.GraphicRaycaster>();
                }

                GameObjectCreator.AddChild("Background", root, true);
                GameObjectCreator.AddChild("Content", root, true);
                GameObjectCreator.AddChild("Overlay", root, true);
            });
        }

        [MenuItem(Menu + "Scene Organization", false, 10)]
        private static void CreateSceneOrganization(MenuCommand command)
        {
            GameObjectCreator.Create(command, "Scene", "Systems", "Environment", "Characters", "Gameplay", "UI", "Audio");
        }
    }
}
