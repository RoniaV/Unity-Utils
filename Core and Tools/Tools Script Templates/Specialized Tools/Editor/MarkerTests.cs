#if UNITY_INCLUDE_TESTS
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ToolTemplates.Specialized
{
    /// <summary>Checks an editor operation without saving assets or scenes.</summary>
    public class MarkerTests
    {
        [Test]
        public void UndoRestoresLocalPosition()
        {
            GameObject marker = new GameObject("Test marker");
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();

            try
            {
                Undo.RecordObject(marker.transform, "Move marker");
                marker.transform.localPosition = Vector3.up;
                Undo.FlushUndoRecordObjects();
                Assert.AreEqual(Vector3.up, marker.transform.localPosition);
                Undo.RevertAllDownToGroup(group);
                Assert.AreEqual(Vector3.zero, marker.transform.localPosition);
            }
            finally
            {
                Object.DestroyImmediate(marker);
            }
        }
    }
}
#endif
