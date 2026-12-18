
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CarnivoreTest : MonoBehaviour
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

    private GameObject _animal;
    private bool isEating;
    private Starving _starving;

    private SoundManager _soundManager;
    private TimeManager _timeManager;
    private float _searchTimer;

    private static HashSet<GameObject> claimedAnimals =
        new HashSet<GameObject>();

    void Start()
    {
        _soundManager = GameObject.FindWithTag("SoundManager")?.GetComponent<SoundManager>();
        _timeManager = GameObject.FindWithTag("TimeManager")?.GetComponent<TimeManager>();
        _starving = GetComponent<Starving>();
    }

    void Update()
    {
        if (isEating)
            return;

        if (_animal == null)
        {
            ReleaseAnimal();

            _searchTimer -= Time.deltaTime;

            if (_searchTimer <= 0f)
            {
                SearchForAnimal();
                _searchTimer = SearchInterval;
            }

            return;
        }

        if (GetAnimalDistance(_animal) <= EatDistance)
        {
            StartCoroutine(EatAnimal(_animal));
            return;
        }

        MoveToAnimal();
    }

    void SearchForAnimal()
    {
        GameObject[] animals =
            GameObject.FindGameObjectsWithTag("Animals");

        claimedAnimals.RemoveWhere(animal => animal == null);

        float closestDistance = DetectionRange;
        GameObject closestAnimal = null;

        foreach (GameObject animal in animals)
        {
            if (animal == null)
                continue;

            CarnivoreTest carnivore =
                animal.GetComponentInChildren<CarnivoreTest>();

            HerbivoreTest herbivore =
                animal.GetComponentInChildren<HerbivoreTest>();

            // Geen andere dieren zonder eet-script.
            if (carnivore == null && herbivore == null)
                continue;

            // Nooit jezelf eten.
            if (carnivore == this)
                continue;

            if (herbivore != null &&
                herbivore.gameObject == gameObject)
                continue;

            // Niet hetzelfde dier door meerdere wolven laten kiezen.
            if (claimedAnimals.Contains(animal))
                continue;

            // Voorkom dat twee wolven elkaar tegelijkertijd opeten.
            if (carnivore != null &&
                carnivore._animal == transform.root.gameObject)
                continue;

            float distance = GetAnimalDistance(animal);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestAnimal = animal;
            }
        }

        if (closestAnimal != null)
        {
            _animal = closestAnimal;
            claimedAnimals.Add(_animal);
        }
    }

    float GetAnimalDistance(GameObject animal)
    {
        if (animal == null)
            return Mathf.Infinity;

        Collider[] colliders =
            animal.GetComponentsInChildren<Collider>();

        float closestDistance = Mathf.Infinity;

        foreach (Collider col in colliders)
        {
            if (col == null || !col.enabled)
                continue;

            Vector3 point =
                col.ClosestPoint(transform.position);

            float distance =
                Vector3.Distance(transform.position, point);

            if (distance < closestDistance)
                closestDistance = distance;
        }

        if (closestDistance == Mathf.Infinity)
        {
            closestDistance = Vector3.Distance(
                transform.position,
                animal.transform.position
            );
        }

        return closestDistance;
    }

    void MoveToAnimal()
    {
        if (_animal == null)
            return;

        Collider[] colliders =
            _animal.GetComponentsInChildren<Collider>();

        Vector3 targetPosition = _animal.transform.position;
        float closestDistance = Mathf.Infinity;

        foreach (Collider col in colliders)
        {
            if (col == null || !col.enabled)
                continue;

            Vector3 point =
                col.ClosestPoint(transform.position);

            float distance =
                Vector3.Distance(transform.position, point);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                targetPosition = point;
            }
        }

        targetPosition.y = transform.position.y;

        Vector3 direction = targetPosition - transform.position;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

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

    IEnumerator EatAnimal(GameObject animal)
    {
        if (isEating)
            yield break;

        isEating = true;

        float eatingTime = Random.Range(
            MinEatingTime,
            MaxEatingTime
        );

        yield return new WaitForSeconds(eatingTime);

        if (animal != null)
        {
            Destroy(animal);

            if (_soundManager != null)
                _soundManager.EatAnimals();
        }

        ReleaseAnimal();

        _starving.IncreaseHunger(10f);
        isEating = false;
        _searchTimer = 0f;
    }

    void ReleaseAnimal()
    {
        if (_animal != null)
            claimedAnimals.Remove(_animal);

        _animal = null;
    }

    void OnDisable()
    {
        ReleaseAnimal();
    }

    void OnDestroy()
    {
        ReleaseAnimal();
    }
}
