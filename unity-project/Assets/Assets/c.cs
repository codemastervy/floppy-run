using UnityEngine;

public class c : MonoBehaviour
{
    void Start()
    {
        // Find the material with the name "ImportedMaterial"
        Material mat = Resources.Load<Material>("ImportedMaterial");

        // Change the color of the material to black
        mat.color = Color.black;
    }
}
