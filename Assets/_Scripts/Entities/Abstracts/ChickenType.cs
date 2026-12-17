using UnityEngine;

public class ChickhenType : MonoBehaviour
{
    [Header("Materials")]
    [SerializeField] public Material[] Materials;

    [Header("Renderer")]
    [SerializeField] public Renderer _targetRenderer;

    private void Awake()
    {
        _targetRenderer = GetComponent<Renderer>();
        int randomIndex = Random.Range(1, 5);
        if (randomIndex < 4)
            _targetRenderer.material = Materials[0];
        else
            _targetRenderer.material = Materials[1];
        ;

    }
}
