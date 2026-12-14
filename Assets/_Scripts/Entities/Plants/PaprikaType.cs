
using UnityEngine;

public class PaprikaType : MonoBehaviour
{
    [Header("Materials")]
    [SerializeField] private Material[] Materials = new Material[3];

    [Header("Renderer")]
    [SerializeField] private Renderer TargetRenderer;

    private void Start()
    {
        if (TargetRenderer == null)
            TargetRenderer = GetComponentInChildren<Renderer>();

        if (TargetRenderer == null || Materials.Length < 3)
        {
            Debug.LogWarning("Missing Renderer or Materials!");
            return;
        }

        int randomIndex = Random.Range(0, 3);

        TargetRenderer.material = Materials[randomIndex];
    }
}
