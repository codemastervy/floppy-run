using UnityEngine;
using TMPro;

public class FireTextEffect : MonoBehaviour
{
    public float flickerSpeed = 1.0f;
    public float displacementAmount = 0.1f;
    public Transform startObject;
    public Transform endObject;

    private TMP_Text textMeshPro;
    private float timer = 0f;

    void Start()
    {
        textMeshPro = GetComponent<TMP_Text>();
    }

    void Update()
    {
        timer += Time.deltaTime * flickerSpeed;

        TMP_TextInfo textInfo = textMeshPro.textInfo;
        float displacementMultiplier = Mathf.Sin(timer);

        for (int i = 0; i < textInfo.characterCount; i++)
        {
            TMP_CharacterInfo charInfo = textInfo.characterInfo[i];

            if (!charInfo.isVisible)
                continue;

            int materialIndex = charInfo.materialReferenceIndex;
            int vertexIndex = charInfo.vertexIndex;

            Vector3[] vertices = textMeshPro.textInfo.meshInfo[materialIndex].vertices;

            for (int j = 0; j < 4; j++)
            {
                int vertexOffset = vertexIndex + j;
                Vector3 originalPosition = vertices[vertexOffset];

                float normalizedPosition = Mathf.InverseLerp(startObject.position.y, endObject.position.y, originalPosition.y);
                float displacement = displacementMultiplier * displacementAmount;
                Vector3 newPosition = originalPosition + new Vector3(0f, displacement * normalizedPosition, 0f);

                vertices[vertexOffset] = newPosition;
            }
        }

        for (int i = 0; i < textMeshPro.textInfo.meshInfo.Length; i++)
        {
            TMP_MeshInfo meshInfo = textMeshPro.textInfo.meshInfo[i];
            meshInfo.mesh.vertices = meshInfo.vertices;
            textMeshPro.UpdateGeometry(meshInfo.mesh, i);
        }
    }
}
