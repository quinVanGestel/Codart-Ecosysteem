
using UnityEngine;
using System.Collections.Generic;

public class OrganismSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlacementChecker _placementChecker;
    [SerializeField] private SoundManager _soundManager;

    [Header("Organism Lists")]
    public List<GameObject> Plants = new List<GameObject>();
    public List<GameObject> MeatEaters = new List<GameObject>();
    public List<GameObject> PlantEaters = new List<GameObject>();

    private GameObject selectedPrefab;
    private int selectedObjectIndex = -1;

    [Header("Spawning")]
    [SerializeField] private float SpawnOffset = 0.02f;

    [Header("Random Rotation")]
    public float RandomRotation = 360f;

    [Header("Object Limit")]
    public int EcoSystemCap = 50;

    private List<GameObject> _inEcosystem = new List<GameObject>();

    public void SelectSpawnableObject(int index, string type)
    {
        List<GameObject> list = null;

        switch (type)
        {
            case "Plants":
                list = Plants;
                break;

            case "MeatEaters":
                list = MeatEaters;
                break;

            case "PlantEaters":
                list = PlantEaters;
                break;

            default:
                Debug.LogWarning("Invalid organism type: " + type);
                return;
        }

        if (index < 0 || index >= list.Count || list[index] == null)
        {
            Debug.LogWarning("Invalid spawn object index!");
            return;
        }

        selectedPrefab = list[index];
        selectedObjectIndex = index;

        Debug.Log("Selected: " + selectedPrefab.name);
    }

    public void SpawnAt(Vector2 screenPosition)
    {
        _inEcosystem.RemoveAll(obj => obj == null);

        if (selectedPrefab == null)
            return;

        if (_inEcosystem.Count >= EcoSystemCap)
            return;

        if (_placementChecker == null)
        {
            Debug.LogWarning("PlacementChecker missing!");
            return;
        }

        if (!_placementChecker.TryGetPlacement(
            screenPosition,
            _inEcosystem,
            out Vector3 spawnPosition))
        {
            return;
        }

        // Preserve the actual ground position.
        spawnPosition += Vector3.up * SpawnOffset;

        // Random Y rotation.
        Vector3 rotation = selectedPrefab.transform.eulerAngles;
        rotation.y += Random.Range(0f, RandomRotation);

        // Spawn organism.
        GameObject newObject = Instantiate(
            selectedPrefab,
            spawnPosition,
            Quaternion.Euler(rotation)
        );

        _inEcosystem.Add(newObject);

        // Play placement sound.
        if (_soundManager != null)
            _soundManager.Placesfx(selectedObjectIndex);
    }

    public int GetOrganismCount()
    {
        _inEcosystem.RemoveAll(obj => obj == null);
        return _inEcosystem.Count;
    }

    private void OnGUI()
    {
        GUI.Label(
            new Rect(10, 40, 300, 30),
            "Organisms: " + GetOrganismCount() + " / " + EcoSystemCap
        );

        if (selectedPrefab != null)
        {
            GUI.Label(
                new Rect(10, 100, 300, 30),
                "Selected: " + selectedPrefab.name
            );
        }
    }
}
