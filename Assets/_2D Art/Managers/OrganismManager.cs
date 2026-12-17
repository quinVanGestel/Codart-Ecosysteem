
using UnityEngine;

public class OrganismManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private OrganismSpawner _organismSpawner;

    [Header("Organism Settings")]
    [SerializeField] private int Index;
    [SerializeField] private string Type;

    public void SelectOrganism()
    {
        if (_organismSpawner == null)
        {
            Debug.LogError("OrganismSpawner is not assigned!");
            return;
        }

        _organismSpawner.SelectSpawnableObject(Index, Type);
    }
}
