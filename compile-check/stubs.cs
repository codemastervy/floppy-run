// The parts of Unity UI and TextMesh Pro the scripts use. Those two are Unity packages, not on NuGet.
using UnityEngine;
using UnityEngine.Events;

namespace UnityEngine.UI
{
    public class Text : MonoBehaviour { public string text { get; set; } }
    public class RawImage : MonoBehaviour { public Texture texture { get; set; } }
    public class Button : MonoBehaviour
    {
        public class ButtonClickedEvent : UnityEvent { }
        public ButtonClickedEvent onClick { get; set; }
    }
}

namespace TMPro
{
    public struct TMP_CharacterInfo { public bool isVisible; public int materialReferenceIndex; public int vertexIndex; }
    public struct TMP_MeshInfo { public Mesh mesh; public Vector3[] vertices; }
    public class TMP_TextInfo { public int characterCount; public TMP_CharacterInfo[] characterInfo; public TMP_MeshInfo[] meshInfo; }
    public abstract class TMP_Text : MonoBehaviour
    {
        public string text { get; set; }
        public TMP_TextInfo textInfo { get; }
        public abstract void UpdateGeometry(Mesh mesh, int index);
    }
    public class TextMeshProUGUI : TMP_Text { public override void UpdateGeometry(Mesh mesh, int index) { } }
}
