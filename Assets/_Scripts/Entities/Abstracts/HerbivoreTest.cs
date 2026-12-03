
using UnityEngine;
using System.Collections;

public class HerbivoreTest : MonoBehaviour
{
    [Header("Movement")]
    public float MoveSpeed = 3f;
    public float RotationSpeed = 5f;

    private GameObject _plant;
    private bool isEating;

    void Start()
    {
        GetPlantWithTag();
    }

    public void GetPlantWithTag()
    {
        GameObject[] plants = GameObject.FindGameObjectsWithTag("Plants");

        _plant = null;
        float closestDistance = Mathf.Infinity;

        foreach (GameObject plant in plants)
        {
            float distance = Vector3.Distance(
                transform.position,
                plant.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                _plant = plant;
            }
        }

        if (_plant == null)
            Debug.Log("No plants found!");
    }

    void Update()
    {
        if (isEating)
            return;

        if (_plant == null)
        {
            GetPlantWithTag();
            return;
        }

        RightRotation();
    }

    void RightRotation()
    {
        Vector3 direction = _plant.transform.position - transform.position;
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

        Vector3 targetPosition = _plant.transform.position;
        targetPosition.y = transform.position.y;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            MoveSpeed * Time.deltaTime
        );
    }

    void OnCollisionEnter(Collision collision)
    {
        if (isEating || !collision.gameObject.CompareTag("Plants"))
            return;

        StartCoroutine(EatPlant(collision.gameObject));
    }

    IEnumerator EatPlant(GameObject plant)
    {
        isEating = true;
        _plant = null;

        yield return new WaitForSeconds(3f);

        if (plant != null)
            Destroy(plant);

        isEating = false;

        GetPlantWithTag();
    }
}
