
using UnityEngine;

public class HerbivoreTest : MonoBehaviour
{
    private OrganismSpawner organismSpawner;

    [Header("Movement")]
    public float MoveSpeed = 3f;
    public float RotationSpeed = 5f;

    private GameObject _plant;

    void Start()
    {
        organismSpawner = GetComponent<OrganismSpawner>();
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
        {
            Debug.Log("No plants found!");
        }
    }

    void Update()
    {
        // Zoek opnieuw als de huidige plant niet meer bestaat
        if (_plant == null)
        {
            GetPlantWithTag();
            return;
        }

        RightRotation();
    }

    void RightRotation()
    {
        if (_plant == null)
            return;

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

        transform.position = Vector3.MoveTowards(
            transform.position,
            _plant.transform.position,
            MoveSpeed * Time.deltaTime
        );
    }

    void OnCollisionEnter(Collision collision)
    {
        if (CompareTag("Plants"))
        {
            Invoke(nameof(EatHealthy), 3f);
            EatHealthy(collision);
            // Zoek direct een nieuwe dichtstbijzijnde plant
            _plant = null;
            GetPlantWithTag();
        }
    }

    void EatHealthy(Collision collision)
    {
        Destroy(collision.gameObject);
    }
}
