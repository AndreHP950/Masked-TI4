
using UnityEngine;

public class TextureOffset : MonoBehaviour
{
    public Vector2 offset = new Vector2(0.1f, 0f);

    private MeshRenderer meshRenderer;
    private Material material;

    private Vector2 currentOffset;

    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        material = meshRenderer.material;
    }

    void Update()
    {
        currentOffset += offset * Time.deltaTime;

        
        material.SetVector("_Offset", currentOffset);
    }
}
