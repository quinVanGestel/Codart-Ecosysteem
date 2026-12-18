
using UnityEngine;
using System.Collections;

public class HerbivoreTest : MonoBehaviour
{
    [Header("Movement")]
    public float MoveSpeed = 3f;
    public float RotationSpeed = 5f;

    [Header("Detection")]
    public float DetectionRange = 10f;
    public float EatDistance = 0.5f;
    public float SearchInterval = 0.5f;

    [Header("Eating")]
    public float MinEatingTime = 1f;
    public float MaxEatingTime = 5f;

    public bool IsEating;
    private Starving _starving;

    private GameObject _plant;
    private SoundManager _soundManager;
    private float _searchTimer;
    private TimeManager _timeManager;

    void Start()
    {
        _timeManager = GameObject.FindWithTag("TimeManager")?.GetComponent<TimeManager>();

        _soundManager = GameObject.FindWithTag("SoundManager")?.GetComponent<SoundManager>();
        _starving = GetComponent<Starving>();
    }

    void Update()
    {
        if (IsEating)
            return;

        if (_plant == null)
        {
            _searchTimer -= Time.deltaTime;

            if (_searchTimer <= 0f)
            {
                SearchForPlant();
                _searchTimer = SearchInterval;
            }

            return;
        }

        if (GetPlantDistance(_plant) <= EatDistance)
        {
            StartCoroutine(EatPlant(_plant));
            return;
        }

        MoveToPlant();
    }

    void SearchForPlant()
    {
        GameObject[] plants = GameObject.FindGameObjectsWithTag("Plants");
        GameObject[] paprika = GameObject.FindGameObjectsWithTag("paprika");

        float closestDistance = DetectionRange;
        GameObject closestPlant = null;

        SearchObjects(plants, ref closestDistance, ref closestPlant);
        SearchObjects(paprika, ref closestDistance, ref closestPlant);

        _plant = closestPlant;
    }

    void SearchObjects(
        GameObject[] objects,
        ref float closestDistance,
        ref GameObject closestPlant)
    {
        foreach (GameObject obj in objects)
        {
            if (obj == null)
                continue;

            float distance = GetPlantDistance(obj);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestPlant = obj;
            }
        }
    }

    float GetPlantDistance(GameObject plant)
    {
        Collider[] colliders = plant.GetComponentsInChildren<Collider>();

        float closestDistance = Mathf.Infinity;

        foreach (Collider col in colliders)
        {
            if (col == null || !col.enabled)
                continue;

            Vector3 point = col.ClosestPoint(transform.position);

            Vector3 difference = point - transform.position;
            difference.y = 0f;

            float distance = difference.magnitude;

            if (distance < closestDistance)
                closestDistance = distance;
        }

        if (closestDistance == Mathf.Infinity)
        {
            Vector3 difference = plant.transform.position - transform.position;
            difference.y = 0f;

            closestDistance = difference.magnitude;
        }

        return closestDistance;
    }

    void MoveToPlant()
    {
        if (_plant == null)
            return;

        Collider[] colliders = _plant.GetComponentsInChildren<Collider>();

        Vector3 targetPosition = _plant.transform.position;
        float closestDistance = Mathf.Infinity;

        foreach (Collider col in colliders)
        {
            if (col == null || !col.enabled)
                continue;

            Vector3 point = col.ClosestPoint(transform.position);

            Vector3 difference = point - transform.position;
            difference.y = 0f;

            if (difference.magnitude < closestDistance)
            {
                closestDistance = difference.magnitude;
                targetPosition = point;
            }
        }

        targetPosition.y = transform.position.y;

        Vector3 direction = targetPosition - transform.position;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                RotationSpeed * (_timeManager != null ? _timeManager.TimeSpeed : 1f) * Time.deltaTime
            );
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            MoveSpeed * (_timeManager != null ? _timeManager.TimeSpeed : 1f) * Time.deltaTime
        );
    }

    IEnumerator EatPlant(GameObject plant)
    {
        IsEating = true;

        float eatingTime = Random.Range(
            MinEatingTime,
            MaxEatingTime
        );

        yield return new WaitForSeconds(eatingTime);

        if (plant != null)
        {
            PaprikaGrowing paprika = plant.GetComponent<PaprikaGrowing>();

            if (paprika == null)
                paprika = plant.GetComponentInChildren<PaprikaGrowing>();

            if (paprika != null)
            {
                if (paprika.GrowthStage > 0)
                {
                    paprika.GrowthStage--;
                }
                else
                {
                    Destroy(plant);
                }
            }
            else
            {
                Destroy(plant);
            }

            if (_soundManager != null)
                _soundManager.EatAnimals();
        }
        _starving.IncreaseHunger(10f); 

        _plant = null;
        IsEating = false;
        _searchTimer = 0f;
    }
}
