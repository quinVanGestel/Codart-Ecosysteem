
using UnityEngine;

public class OrganismManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private OrganismSpawner _organismSpawner;

    public void Carrot()
    {
        SelectOrganism(0);
    }

    public void Paprika()
    {
        SelectOrganism(1);
    }

    public void Wolf()
    {
        SelectOrganism(2);
    }

    private void SelectOrganism(int index)
    {
        if (_organismSpawner == null)
        {
            Debug.LogError("OrganismSpawner is not assigned!");
            return;
        }

        _organismSpawner.SelectSpawnableObject(index);
    }
}
