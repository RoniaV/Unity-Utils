using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace UnityUtils.Creators
{
    /// <summary>Creates a named folder and its distinct child paths after the user confirms the name.</summary>
    public class FolderCreator : ProjectNameAction
    {
        [SerializeField] string[] paths;


        public static void StartCreation(string defaultName, params string[] paths)
        {
            string error = GetError(defaultName, paths);

            if (error != null)
            {
                Debug.LogWarning(error);
                return;
            }

            FolderCreator action = CreateInstance<FolderCreator>();
            action.paths = paths;
            action.Begin(defaultName, EditorGUIUtility.IconContent("Folder Icon").image as Texture2D);
        }

        public static string GetError(string name, string[] paths)
        {
            if (!IsValidName(name))
                return "Use a valid folder name without separators or leading and trailing spaces.";

            if (paths == null || paths.Length == 0)
                return "Add at least one relative path.";

            Dictionary<string, string> names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (string path in paths)
            {
                if (string.IsNullOrWhiteSpace(path))
                    return "Remove empty paths from the preset.";

                string relative = "";

                foreach (string part in path.Split('/'))
                {
                    if (!IsValidName(part))
                        return $"Invalid folder in '{path}'. Use relative names separated by /.";

                    relative = relative.Length == 0 ? part : $"{relative}/{part}";

                    if (names.TryGetValue(relative, out string existing) && existing != relative)
                        return $"Use consistent capitalization for '{existing}' and '{relative}'.";

                    names[relative] = relative;
                }
            }

            return null;
        }

        public static string CreateChild(string parent, string name)
        {
            string guid = AssetDatabase.CreateFolder(parent, name);

            if (string.IsNullOrEmpty(guid))
                throw new IOException($"Could not create {parent}/{name}.");

            return AssetDatabase.GUIDToAssetPath(guid);
        }

        protected override void Create(string folder, string name)
        {
            string error = GetError(name, paths);

            if (error != null)
            {
                Debug.LogWarning(error);
                return;
            }

            string root = null;

            try
            {
                root = CreateChild(folder, name);

                foreach (string path in paths)
                {
                    string parent = root;

                    foreach (string part in path.Split('/'))
                    {
                        string child = $"{parent}/{part}";
                        parent = AssetDatabase.IsValidFolder(child) ? child : CreateChild(parent, part);
                    }
                }

                ProjectWindowUtil.ShowCreatedAsset(AssetDatabase.LoadAssetAtPath<DefaultAsset>(root));
            }
            catch (IOException exception)
            {
                Debug.LogError($"{exception.Message} Check {root ?? folder} for partially created folders.");
            }
        }

        private static bool IsValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Trim() != name || name.StartsWith(".") || name.EndsWith("."))
                return false;

            if (name.EndsWith("~") || name.EndsWith(".meta", StringComparison.OrdinalIgnoreCase))
                return false;

            return !Regex.IsMatch(name, @"[\\/:*?""<>|\x00-\x1f]|^(CON|PRN|AUX|NUL|COM[1-9]|LPT[1-9])(\.|$)", RegexOptions.IgnoreCase);
        }
    }
}
