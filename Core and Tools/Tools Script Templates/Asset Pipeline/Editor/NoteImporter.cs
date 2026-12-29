using System.IO;
using UnityEditor.AssetImporters;
using UnityEngine;

namespace ToolTemplates.Assets
{
    /// <summary>Imports a plain text source file as a TextAsset.</summary>
    [ScriptedImporter(1, "toolnote")]
    public class NoteImporter : ScriptedImporter
    {
        public override void OnImportAsset(AssetImportContext context)
        {
            TextAsset note = new TextAsset(File.ReadAllText(context.assetPath));
            context.AddObjectToAsset("note", note);
            context.SetMainObject(note);
        }
    }
}
