
using UnityEngine;
using System.Collections.Generic;

public class OrganismSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlacementChecker _placementChecker;
    [SerializeField] private SoundManager _soundManager;

    [Header("Organisms")]
    public List<GameObject> OrganismList = new List<GameObject>();
    private int selectedObjectIndex = 0;

    [Header("Spawning")]
    public float SpawnHeight = 24f;

    [Header("Random Rotation")]
    public float RandomRotation = 360f;

    [Header("Object Limit")]
    public int EcoSystemCap = 50;

    private List<GameObject> _inEcosystem = new List<GameObject>();

    public void SelectSpawnableObject(int index)
    {
        if (index < 0 || index >= OrganismList.Count)
        {
            Debug.LogWarning("Invalid spawn object index!");
            return;
        }

        if (OrganismList[index] == null)
        {
            Debug.LogWarning("Selected organism is null!");
            return;
        }

        selectedObjectIndex = index;

        Debug.Log("Selected: " + OrganismList[index].name);
    }

    public void SpawnAt(Vector2 screenPosition)
    {
        _inEcosystem.RemoveAll(obj => obj == null);

        if (OrganismList.Count == 0)
            return;

        if (selectedObjectIndex >= OrganismList.Count ||
            OrganismList[selectedObjectIndex] == null)
            return;

        if (_inEcosystem.Count >= EcoSystemCap)
            return;

        if (_placementChecker == null)
            return;

        if (!_placementChecker.TryGetPlacement(
            screenPosition,
            _inEcosystem,
            out Vector3 spawnPosition))
        {
            return;
        }

        spawnPosition.y = transform.position.y + SpawnHeight;

        Vector3 rotation =
            OrganismList[selectedObjectIndex].transform.eulerAngles;

        rotation.y += Random.Range(0f, RandomRotation);

        GameObject newObject = Instantiate(
            OrganismList[selectedObjectIndex],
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

        if (OrganismList.Count > 0 &&
            selectedObjectIndex < OrganismList.Count)
        {
            GUI.Label(
                new Rect(10, 70, 300, 30),
                "Selected: " + OrganismList[selectedObjectIndex].name
            );
        }
    }
}
