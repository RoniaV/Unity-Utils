using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace UnityUtils.Creators
{
    /// <summary>Expands a local text template only after the new script has a valid name.</summary>
    public class ScriptCreator : ProjectNameAction
    {
        [SerializeField] string template;
        [SerializeField] string targetType;
        [SerializeField] bool editorOnly;


        public static void StartCreation(string key, string name, bool editorOnly = false, Type target = null)
        {
            ScriptCreator action = CreateInstance<ScriptCreator>();
            string scriptPath = AssetDatabase.GetAssetPath(MonoScript.FromScriptableObject(action));
            string path = Path.GetDirectoryName(scriptPath).Replace('\\', '/') + "/Templates/" + key + ".cs.txt";
            TextAsset asset = AssetDatabase.LoadAssetAtPath<TextAsset>(path);

            if (asset == null || !asset.text.Contains("#NAME#"))
            {
                Debug.LogError($"Missing template or #NAME# token at {path}.");
                DestroyImmediate(action);
                return;
            }

            action.template = asset.text;
            action.editorOnly = editorOnly;
            action.targetType = target == null ? "" : "global::" + target.FullName.Replace('+', '.');
            action.Begin(name + ".cs", EditorGUIUtility.IconContent("cs Script Icon").image as Texture2D);
        }

        public static string GetIdentifier(string fileName, bool isInterface)
        {
            string name = Regex.Replace(Path.GetFileNameWithoutExtension(fileName), @"\s+", "");

            if (!Regex.IsMatch(name, @"^[A-Za-z][A-Za-z0-9_]*$"))
                return null;

            name = char.ToUpperInvariant(name[0]) + name.Substring(1);

            if (isInterface && !(name.Length > 1 && name[0] == 'I' && char.IsUpper(name[1])))
                name = "I" + name;

            return Regex.IsMatch(name, @"^(CON|PRN|AUX|NUL|COM[1-9]|LPT[1-9])$", RegexOptions.IgnoreCase) ? null : name;
        }

        protected override void Create(string folder, string name)
        {
            string typeName = GetIdentifier(name, template.Contains("interface #NAME#"));

            if (typeName == null)
            {
                Debug.LogWarning("Start the name with a letter. Use letters A-Z, digits and underscores.");
                return;
            }

            int editorIndex = Array.FindIndex(folder.Split('/'), part => string.Equals(part, "Editor", StringComparison.OrdinalIgnoreCase));

            try
            {
                if (editorOnly && editorIndex < 0)
                    folder = AssetDatabase.IsValidFolder(folder + "/Editor") ? folder + "/Editor" : FolderCreator.CreateChild(folder, "Editor");
                else if (!editorOnly && editorIndex >= 0)
                    folder = string.Join("/", folder.Split('/'), 0, editorIndex);

                string baseName = typeName;
                int suffix = 1;

                while (File.Exists($"{folder}/{typeName}.cs") || File.Exists($"{folder}/{typeName}.cs.meta") ||
                       AssetDatabase.LoadMainAssetAtPath($"{folder}/{typeName}.cs") != null)
                    typeName = baseName + suffix++;

                string path = $"{folder}/{typeName}.cs";
                string source = template.Replace("#NAME#", typeName)
                    .Replace("#TITLE#", ObjectNames.NicifyVariableName(typeName))
                    .Replace("#TARGET#", targetType)
                    .Replace("#EXTENSION#", typeName.ToLowerInvariant());

                using (FileStream stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write))
                using (StreamWriter writer = new StreamWriter(stream, new UTF8Encoding(false)))
                    writer.Write(source);

                AssetDatabase.ImportAsset(path);
                ProjectWindowUtil.ShowCreatedAsset(AssetDatabase.LoadAssetAtPath<MonoScript>(path));
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
            {
                Debug.LogError($"Could not create {typeName} in {folder}. {exception.Message}");
            }
        }
    }
}
