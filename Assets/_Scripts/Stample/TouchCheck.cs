
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using System.Collections.Generic;

using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class TouchCheck : MonoBehaviour
{
    [Header("Touch")]
    public bool MouseAsTouch = true;

    private SoundManager soundManager;

    [Header("Object Spawning")]
    public Camera MainCamera;

    public List<GameObject> OrganismList = new List<GameObject>();

    private int selectedObjectIndex = 0;

    public float SpawnHeight = 24f;
    public float SpawnDistance = 1f;

    [Header("Spawn Delay")]
    public float SpawnDelay = 0.25f;
    public float DelayPerFinger = 0.25f;

    [Header("Random Rotation")]
    public float RandomRotation = 360f;

    [Header("Object Limit")]
    public int EcoSystemCap = 50;

    private Dictionary<int, float> nextSpawnTime =
        new Dictionary<int, float>();

    private List<GameObject> _inEcosystem =
        new List<GameObject>();

    void Awake()
    {
        soundManager = GetComponent<SoundManager>();

        if (soundManager == null)
            Debug.LogWarning("SoundManager not found!");
    }

    void OnEnable()
    {
        EnhancedTouchSupport.Enable();

        if (MouseAsTouch)
            TouchSimulation.Enable();
    }

    void OnDisable()
    {
        if (MouseAsTouch)
            TouchSimulation.Disable();

        EnhancedTouchSupport.Disable();
    }

    void Update()
    {
        int activeFingerCount = Touch.activeTouches.Count;

        // Meer vingers = langere spawn delay
        float currentSpawnDelay =
            SpawnDelay + Mathf.Max(0, activeFingerCount - 1) * DelayPerFinger;

        foreach (var touch in Touch.activeTouches)
        {
            int fingerID = touch.finger.index;

            if (touch.phase == UnityEngine.InputSystem.TouchPhase.Began ||
                touch.phase == UnityEngine.InputSystem.TouchPhase.Moved)
            {
                if (!nextSpawnTime.ContainsKey(fingerID))
                    nextSpawnTime[fingerID] = 0f;

                if (Time.time >= nextSpawnTime[fingerID])
                {
                    SpawnCube(touch.screenPosition);

                    nextSpawnTime[fingerID] =
                        Time.time + currentSpawnDelay;
                }
            }

            if (touch.phase == UnityEngine.InputSystem.TouchPhase.Ended ||
                touch.phase == UnityEngine.InputSystem.TouchPhase.Canceled)
            {
                nextSpawnTime.Remove(fingerID);
            }
        }
    }

    public void SelectSpawnableObject(int index)
    {
        if (index < 0 || index >= OrganismList.Count)
        {
            Debug.LogWarning("Invalid spawn object index!");
            return;
        }

        selectedObjectIndex = index;

        Debug.Log("Selected: " + OrganismList[index].name);
    }

    void SpawnCube(Vector2 screenPosition)
    {
        _inEcosystem.RemoveAll(obj => obj == null);

        if (MainCamera == null || OrganismList.Count == 0)
            return;

        if (selectedObjectIndex >= OrganismList.Count ||
            OrganismList[selectedObjectIndex] == null)
            return;

        if (_inEcosystem.Count >= EcoSystemCap)
            return;

        Ray ray = MainCamera.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (IsSpawnedObject(hit.collider.transform))
                return;

            Vector3 spawnPosition = new Vector3(
                hit.point.x,
                transform.position.y + SpawnHeight,
                hit.point.z
            );

            foreach (GameObject organism in _inEcosystem)
            {
                Vector2 existingPosition = new Vector2(
                    organism.transform.position.x,
                    organism.transform.position.z
                );

                Vector2 newPosition = new Vector2(
                    spawnPosition.x,
                    spawnPosition.z
                );

                if (Vector2.Distance(existingPosition, newPosition) < SpawnDistance)
                    return;
            }

            // Originele X en Z behouden, Y randomiseren
            Vector3 rotation =
                OrganismList[selectedObjectIndex].transform.eulerAngles;

            rotation.y += Random.Range(0f, RandomRotation);

            GameObject newObject = Instantiate(
                OrganismList[selectedObjectIndex],
                spawnPosition,
                Quaternion.Euler(rotation)
            );

            _inEcosystem.Add(newObject);

            soundManager?.Placesfx(selectedObjectIndex);
        }
    }

    bool IsSpawnedObject(Transform hitTransform)
    {
        foreach (GameObject organism in _inEcosystem)
        {
            if (organism == null)
                continue;

            if (hitTransform == organism.transform ||
                hitTransform.IsChildOf(organism.transform))
                return true;
        }

        return false;
    }

    void OnGUI()
    {
        GUI.Label(
            new Rect(10, 10, 300, 30),
            "Active Fingers: " + Touch.activeTouches.Count
        );

        GUI.Label(
            new Rect(10, 40, 300, 30),
            "Organisme: " + _inEcosystem.Count + " / " + EcoSystemCap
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
