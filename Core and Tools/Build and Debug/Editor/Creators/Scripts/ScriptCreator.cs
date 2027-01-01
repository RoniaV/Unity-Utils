using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace UnityUtils.Creators
{
    /// <summary>Creates a C# script from a template after the user types its name.</summary>
    public class ScriptCreator : ProjectNameAction
    {
        [SerializeField] string template;
        [SerializeField] bool editorOnly;


        public static void StartCreation(string template, string defaultName, bool editorOnly = false)
        {
            ScriptCreator action = CreateInstance<ScriptCreator>();
            action.template = template;
            action.editorOnly = editorOnly;
            action.Begin(defaultName + ".cs", EditorGUIUtility.IconContent("cs Script Icon").image as Texture2D);
        }

        protected override void Create(string folder, string name)
        {
            string typeName = GetTypeName(name);

            if (typeName == null)
            {
                Debug.LogWarning("The name has to start with a letter and use only letters, digits and underscores.");
                return;
            }

            // Editor scripts go in a folder called Editor
            if (editorOnly && !$"/{folder}/".Contains("/Editor/"))
            {
                if (!AssetDatabase.IsValidFolder(folder + "/Editor"))
                    AssetDatabase.CreateFolder(folder, "Editor");

                folder += "/Editor";
            }

            // The class name has to match the file name, so a number is added to the name if the file already exists
            string baseName = typeName;
            int number = 1;

            while (File.Exists($"{folder}/{typeName}.cs"))
                typeName = baseName + number++;

            string path = $"{folder}/{typeName}.cs";
            string source = template
                .Replace("#NAME#", typeName)
                .Replace("#TITLE#", ObjectNames.NicifyVariableName(typeName));

            File.WriteAllText(path, source, new UTF8Encoding(false));
            AssetDatabase.ImportAsset(path);
            ProjectWindowUtil.ShowCreatedAsset(AssetDatabase.LoadAssetAtPath<MonoScript>(path));
        }

        private string GetTypeName(string fileName)
        {
            string name = Regex.Replace(Path.GetFileNameWithoutExtension(fileName), "[^A-Za-z0-9_]", "");

            if (name.Length == 0 || char.IsDigit(name[0]))
                return null;

            name = char.ToUpperInvariant(name[0]) + name.Substring(1);

            // Interfaces start with an I followed by a capital letter
            bool hasInterfacePrefix = name.Length > 1 && name[0] == 'I' && char.IsUpper(name[1]);

            if (template == ScriptTemplates.Interface && !hasInterfacePrefix)
                name = "I" + name;

            return name;
        }
    }
}
