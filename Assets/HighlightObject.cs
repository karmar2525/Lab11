using UnityEngine;

public class HighlightObject : MonoBehaviour
{
    private Renderer objectRenderer;
    private Color originalColor;

    void Start()
    {
        objectRenderer = GetComponent<Renderer>();
        originalColor = objectRenderer.material.color;
    }

    void OnTriggerEnter(Collider other)
    {
        objectRenderer.material.color = Color.yellow;
    }

    void OnTriggerExit(Collider other)
    {
        objectRenderer.material.color = originalColor;
    }
}