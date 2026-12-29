using UnityEditor;
using UnityEngine;

namespace UnityUtils.Creators
{
    /// <summary>Creates scene hierarchies from the GameObject menu or a Hierarchy context click.</summary>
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
            GameObjectCreator.CreateRig(command);
        }

        [MenuItem(Menu + "Waypoint Path", false, 10)]
        private static void CreatePath(MenuCommand command)
        {
            GameObjectCreator.Create(command, "Waypoint Path", "Point 0", "Point 1");
        }

        [MenuItem(Menu + "UI Screen", false, 10)]
        private static void CreateScreen(MenuCommand command)
        {
            GameObjectCreator.CreateScreen(command);
        }

        [MenuItem(Menu + "Scene Organization", false, 10)]
        private static void CreateSceneGroups(MenuCommand command)
        {
            GameObjectCreator.Create(command, "Scene", "Systems", "Environment", "Characters", "Gameplay", "UI", "Audio");
        }

        [MenuItem(Menu + "Create Parent From Selection", false, 10)]
        private static void Group()
        {
            GameObjectCreator.ScheduleGroup(false);
        }

        [MenuItem(Menu + "Create Parent From Selection", true)]
        private static bool CanGroup()
        {
            return GameObjectCreator.CanGroup(Selection.transforms, false);
        }

        [MenuItem(Menu + "Create Visual Parent", false, 10)]
        private static void Wrap()
        {
            GameObjectCreator.ScheduleGroup(true);
        }

        [MenuItem(Menu + "Create Visual Parent", true)]
        private static bool CanWrap()
        {
            return GameObjectCreator.CanGroup(Selection.transforms, true);
        }
    }
}
