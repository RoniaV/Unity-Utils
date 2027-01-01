namespace UnityUtils.Creators
{
    /// <summary>Text of the scripts that ScriptCreator generates. #NAME# is the class name and #TITLE# is the same name with spaces.</summary>
    public static class ScriptTemplates
    {
        public const string MonoBehaviour = @"using UnityEngine;

/// <summary>Controls #TITLE#.</summary>
public class #NAME# : MonoBehaviour
{
}
";

        public const string ScriptableObject = @"using UnityEngine;

/// <summary>Stores the data of #TITLE#.</summary>
[CreateAssetMenu(fileName = ""#NAME#"", menuName = ""Scriptable Objects/#TITLE#"")]
public class #NAME# : ScriptableObject
{
}
";

        public const string Class = @"/// <summary>Describes #TITLE#.</summary>
public class #NAME#
{
}
";

        public const string AbstractClass = @"/// <summary>Base class for #TITLE#.</summary>
public abstract class #NAME#
{
}
";

        public const string Interface = @"/// <summary>Defines what #TITLE# has to implement.</summary>
public interface #NAME#
{
}
";

        public const string EditorWindow = @"using UnityEditor;
using UnityEngine;

/// <summary>Editor window for #TITLE#.</summary>
public class #NAME# : EditorWindow
{
    void OnGUI()
    {
    }

    [MenuItem(""Window/#TITLE#"")]
    private static void Open()
    {
        GetWindow<#NAME#>(""#TITLE#"");
    }
}
";

        public const string MenuItem = @"using UnityEditor;

/// <summary>Adds the #TITLE# command to the menu bar.</summary>
public static class #NAME#
{
    [MenuItem(""Tools/#TITLE#"")]
    private static void Run()
    {
    }
}
";
    }
}
