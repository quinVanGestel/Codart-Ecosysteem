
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

    private List<GameObject> selectedList;
    private int selectedObjectIndex = 0;

    [Header("Spawning")]
    public float SpawnHeight = 24f;

    [Header("Random Rotation")]
    public float RandomRotation = 360f;

    [Header("Object Limit")]
    public int EcoSystemCap = 50;

    private List<GameObject> _inEcosystem = new List<GameObject>();

    public void SelectSpawnableObject(int index, string type)
    {
        switch (type)
        {
            case "Plants":
                selectedList = Plants;
                break;

            case "MeatEaters":
                selectedList = MeatEaters;
                break;

            case "PlantEaters":
                selectedList = PlantEaters;
                break;

            default:
                Debug.LogWarning("Invalid organism type: " + type);
                return;
        }

        if (index < 0 || index >= selectedList.Count)
        {
            Debug.LogWarning("Invalid spawn object index!");
            return;
        }

        if (selectedList[index] == null)
        {
            Debug.LogWarning("Selected organism is null!");
            return;
        }

        selectedObjectIndex = index;

        Debug.Log("Selected: " + selectedList[index].name + " | Type: " + type);
    }

    public void SpawnAt(Vector2 screenPosition)
    {
        _inEcosystem.RemoveAll(obj => obj == null);

        if (selectedList == null || selectedList.Count == 0)
            return;

        if (selectedObjectIndex >= selectedList.Count ||
            selectedList[selectedObjectIndex] == null)
            return;

        if (_inEcosystem.Count >= EcoSystemCap)
            return;

        if (_placementChecker == null)
            return;

        if (!_placementChecker.TryGetPlacement(
            screenPosition,
            _inEcosystem,
            out Vector3 spawnPosition))
            return;

        spawnPosition.y = transform.position.y + SpawnHeight;

        Vector3 rotation = selectedList[selectedObjectIndex].transform.eulerAngles;
        rotation.y += Random.Range(0f, RandomRotation);

        GameObject newObject = Instantiate(
            selectedList[selectedObjectIndex],
            spawnPosition,
            Quaternion.Euler(rotation)
        );

        _inEcosystem.Add(newObject);

        CarnivoreTest[] carnivores = FindObjectsOfType<CarnivoreTest>();

        foreach (CarnivoreTest carnivore in carnivores)
        {
            carnivore.GetAnimalWithTag();
        }

        _soundManager?.Placesfx(selectedObjectIndex);
    }

    public int GetOrganismCount()
    {
        _inEcosystem.RemoveAll(obj => obj == null);
        return _inEcosystem.Count;
    }

    void OnGUI()
    {
        GUI.Label(
            new Rect(10, 40, 300, 30),
            "Organisms: " + GetOrganismCount() + " / " + EcoSystemCap
        );

        if (selectedList != null &&
            selectedObjectIndex < selectedList.Count &&
            selectedList[selectedObjectIndex] != null)
        {
            GUI.Label(
                new Rect(10, 70, 300, 30),
                "Selected: " + selectedList[selectedObjectIndex].name
            );
        }
    }
}
