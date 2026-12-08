
using UnityEngine;
using System.Collections;

public class HerbivoreTest : MonoBehaviour
{
    [Header("Movement")]
    public float MoveSpeed = 3f;
    public float RotationSpeed = 5f;

    [Header("Eating")]
    public float MinEatingTime = 1f;
    public float MaxEatingTime = 5f;

    private GameObject _plant;
    public bool IsEating;
    private SoundManager _soundManager;

    void Start()
    {
        GameObject soundObject = GameObject.FindWithTag("SoundManager");

        if (soundObject != null)
            _soundManager = soundObject.GetComponent<SoundManager>();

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
    }

    void Update()
    {
        if (IsEating)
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

    void OnTriggerEnter(Collider other)
    {
        if (IsEating)
            return;

        GameObject target = other.transform.root.gameObject;

        if (target == gameObject)
            return;

        if (!target.CompareTag("Plants"))
            return;

        StartCoroutine(EatPlant(target));
    }

    IEnumerator EatPlant(GameObject plant)
    {
        IsEating = true;
        _plant = null;

        float eatingTime = Random.Range(MinEatingTime, MaxEatingTime);

        yield return new WaitForSeconds(eatingTime);

        if (plant != null)
        {
            PaprikaGrowing paprika = plant.GetComponent<PaprikaGrowing>();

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

            EatingUp();
        }

        IsEating = false;

        GetPlantWithTag();
    }

    private void EatingUp()
    {
        if (_soundManager != null)
            _soundManager.EatAnimals();
    }
}
