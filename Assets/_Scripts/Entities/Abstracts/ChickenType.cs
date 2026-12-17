using UnityEngine;

public class ChickhenType : MonoBehaviour
{
    [Header("Materials")]
    [SerializeField] public Material[] Materials;

    [Header("Renderer")]
    [SerializeField] public Renderer TargetRenderer;

    private void Awake()
    {
        int randomIndex = Random.Range(0, 2);
        TargetRenderer.material = Materials[randomIndex];
    }
}
