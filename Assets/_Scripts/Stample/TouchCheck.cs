
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;

using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class TouchCheck : MonoBehaviour
{
    [Header("Touch")]
    public bool MouseAsTouch = true;

    [Header("References")]
    private OrganismSpawner _organismSpawner;

    [Header("Spawn Delay")]
    public float SpawnDelay = 0.25f;
    public float DelayPerFinger = 0.25f;

    private System.Collections.Generic.Dictionary<int, float> nextSpawnTime =
        new System.Collections.Generic.Dictionary<int, float>();

    void Awake()
    {
        _organismSpawner = GetComponent<OrganismSpawner>();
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
        nextSpawnTime.Clear();
    }

    void Update()
    {
        int activeFingerCount = Touch.activeTouches.Count;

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
                    if (_organismSpawner != null)
                        _organismSpawner.SpawnAt(touch.screenPosition);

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

    void OnGUI()
    {
        GUI.Label(
            new Rect(10, 10, 300, 30),
            "Active Fingers: " + Touch.activeTouches.Count
        );
    }
}
