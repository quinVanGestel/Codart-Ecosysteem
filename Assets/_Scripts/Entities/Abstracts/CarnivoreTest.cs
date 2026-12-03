
using UnityEngine;
using System.Collections;

public class CarnivoreTest : MonoBehaviour
{
    [Header("Movement")]
    public float MoveSpeed = 3f;
    public float RotationSpeed = 5f;

    private GameObject _animal;
    private bool isEating;

    void Start()
    {
        GetAnimalWithTag();
    }

    public void GetAnimalWithTag()
    {
        GameObject[] animals = GameObject.FindGameObjectsWithTag("Animals");

        _animal = null;
        float closestDistance = Mathf.Infinity;

        foreach (GameObject animal in animals)
        {
            // Niet zichzelf selecteren
            if (animal == gameObject)
                continue;

            // Alleen organismen met een HerbivoreTest of CarnivoreTest
            bool isOrganism =
                animal.GetComponent<HerbivoreTest>() != null ||
                animal.GetComponent<CarnivoreTest>() != null;

            if (!isOrganism)
                continue;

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

        if (_animal == null)
            Debug.Log("No valid organism found!");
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

    void OnCollisionEnter(Collision collision)
    {
        if (isEating)
            return;

        GameObject animal = collision.gameObject;

        if (!animal.CompareTag("Animals"))
            return;

        if (animal == gameObject)
            return;

        bool isOrganism =
            animal.GetComponent<HerbivoreTest>() != null ||
            animal.GetComponent<CarnivoreTest>() != null;

        if (!isOrganism)
            return;

        StartCoroutine(EatAnimal(animal));
    }

    IEnumerator EatAnimal(GameObject animal)
    {
        isEating = true;
        _animal = null;

        float delay = 3f + Random.Range(1f, 5f);

        yield return new WaitForSeconds(delay);

        if (animal != null)
            Destroy(animal);

        isEating = false;

        GetAnimalWithTag();
    }
}
