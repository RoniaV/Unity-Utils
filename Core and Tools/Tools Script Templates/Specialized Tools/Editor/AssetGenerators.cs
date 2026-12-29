using System.IO;
using UnityEditor;
using UnityEngine;

namespace ToolTemplates.Specialized
{
    /// <summary>Generates a gradient PNG, a quad mesh or a vertical animation clip.</summary>
    public static class AssetGenerators
    {
        private const string Menu = "Assets/Create/Tool Templates/";


        [MenuItem(Menu + "Gradient PNG")]
        private static void CreateGradient()
        {
            string path = EditorUtility.SaveFilePanelInProject("Save gradient", "Gradient", "png", "Choose a project folder.");

            if (string.IsNullOrEmpty(path))
                return;

            path = AssetDatabase.GenerateUniqueAssetPath(path);
            Texture2D texture = new Texture2D(256, 8, TextureFormat.RGBA32, false);

            try
            {
                for (int x = 0; x < texture.width; x++)
                {
                    Color color = Color.Lerp(Color.cyan, Color.magenta, x / (texture.width - 1f));

                    for (int y = 0; y < texture.height; y++)
                        texture.SetPixel(x, y, color);
                }

                texture.Apply();
                File.WriteAllBytes(path, texture.EncodeToPNG());
                AssetDatabase.ImportAsset(path);
                ProjectWindowUtil.ShowCreatedAsset(AssetDatabase.LoadMainAssetAtPath(path));
            }
            finally
            {
                Object.DestroyImmediate(texture);
            }
        }

        [MenuItem(Menu + "Quad Mesh")]
        private static void CreateQuad()
        {
            Mesh mesh = new Mesh
            {
                name = "Quad",
                vertices = new[] { Vector3.zero, Vector3.up, Vector3.up + Vector3.right, Vector3.right },
                uv = new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right },
                triangles = new[] { 0, 1, 2, 0, 2, 3 }
            };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            mesh.RecalculateTangents();
            ProjectWindowUtil.CreateAsset(mesh, "Quad.asset");
        }

        [MenuItem(Menu + "Bounce Clip")]
        private static void CreateClip()
        {
            AnimationClip clip = new AnimationClip { frameRate = 60f };
            EditorCurveBinding binding = EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalPosition.y");
            AnimationCurve curve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));
            AnimationUtility.SetEditorCurve(clip, binding, curve);
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            ProjectWindowUtil.CreateAsset(clip, "Bounce.anim");
        }
    }
}
