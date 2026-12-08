
using UnityEngine;
using System.Collections;

public class CarnivoreTest : MonoBehaviour
{
    [Header("Movement")]
    public float MoveSpeed = 3f;
    public float RotationSpeed = 5f;

    [Header("Eating")]
    public float MinEatingTime = 1f;
    public float MaxEatingTime = 5f;

    private GameObject _animal;
    private bool isEating;
    private SoundManager _soundManager;
    private Patrol patrol;

    void Start()
    {
        _soundManager = GameObject.FindWithTag("SoundManager")
            ?.GetComponent<SoundManager>();

        patrol = GetComponent<Patrol>();

        GetAnimalWithTag();
    }

    public void GetAnimalWithTag()
    {
        GameObject[] animals = GameObject.FindGameObjectsWithTag("Animals");

        _animal = null;
        float closestDistance = Mathf.Infinity;

        foreach (GameObject animal in animals)
        {
            if (animal == gameObject)
                continue;

            if (animal.GetComponent<CarnivoreTest>() == null && animal.GetComponent<HerbivoreTest>() == null) { 
                continue;
        }

            float distance = Vector3.Distance(
                transform.position,
                animal.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                _animal = animal;
            }
        }

        // Patrouilleren als er geen dier gevonden is
        if (patrol != null)
        {
            patrol.enabled = _animal == null;
        }
    }

    void Update()
    {
        if (isEating)
            return;

        if (_animal == null)
        {
            GetAnimalWithTag();
            return;
        }

        if (!_animal)
        {
            GetAnimalWithTag();
            return;
        }

        RightRotation();
    }

    void RightRotation()
    {
        Vector3 direction = _animal.transform.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                RotationSpeed * Time.deltaTime
            );
        }

        Vector3 targetPosition = _animal.transform.position;
        targetPosition.y = transform.position.y;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            MoveSpeed * Time.deltaTime
        );
    }

    void OnTriggerEnter(Collider other)
    {
        if (isEating)
            return;

        GameObject target = other.transform.root.gameObject;

        if (target == gameObject)
        {
            return;
        }
        if (!target.CompareTag("Animals"))
        {
            return;
        }

        if (target.GetComponent<CarnivoreTest>() == null && target.GetComponent<HerbivoreTest>() == null)
        {
            return;
        }

        StartCoroutine(EatAnimal(target));
    }

    IEnumerator EatAnimal(GameObject animal)
    {
        isEating = true;
        _animal = null;

        if (patrol != null)
        {
            patrol.enabled = false;
        }

        float eatingTime = Random.Range(MinEatingTime, MaxEatingTime);

        yield return new WaitForSeconds(eatingTime);

        if (animal != null)
        {
            Destroy(animal);
            EatingUp();
        }

        isEating = false;

        GetAnimalWithTag();
    }

    private void EatingUp()
    {
        if (_soundManager != null)
            _soundManager.EatAnimals();
    }
}
