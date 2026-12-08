
using UnityEngine;
using System.Collections;

public class HerbivoreTest : MonoBehaviour
{
    [Header("Movement")]
    public float MoveSpeed = 3f;
    public float RotationSpeed = 5f;

    [Header("Detection")]
    public float DetectionRange = 10f;
    public float DetectionRadius = 1f;
    public float EatDistance = 1f;
    public LayerMask DetectionLayers = ~0;

    [Header("Eating")]
    public float MinEatingTime = 1f;
    public float MaxEatingTime = 5f;

    private GameObject _plant;
    public bool IsEating;

    private SoundManager _soundManager;
    private Patrol _patrol;

    void Start()
    {
        _soundManager = GameObject.FindWithTag("SoundManager")
            ?.GetComponent<SoundManager>();

        _patrol = GetComponent<Patrol>();
    }

    void Update()
    {
        if (IsEating)
            return;

        if (_plant == null)
        {
            SearchForPlant();
            return;
        }

        if (!_plant)
        {
            _plant = null;
            return;
        }

        MoveToPlant();

        if (Vector3.Distance(transform.position, _plant.transform.position) <= EatDistance)
        {
            StartCoroutine(EatPlant(_plant));
        }
    }


    void SearchForPlant()
    {
        Vector3 origin = transform.position + Vector3.up * 0.5f;

        if (Physics.SphereCast(
            origin,
            DetectionRadius,
            transform.forward,
            out RaycastHit hit,
            DetectionRange,
            DetectionLayers,
            QueryTriggerInteraction.Collide))
        {
            GameObject target = hit.collider.transform.root.gameObject;

            if (target == gameObject)
                return;

            if (!target.CompareTag("Plants"))
                return;

            _plant = target;

            if (_patrol != null)
                _patrol.enabled = false;
        }
    }


    void MoveToPlant()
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

    IEnumerator EatPlant(GameObject plant)
    {
        IsEating = true;

        float eatingTime = Random.Range(MinEatingTime, MaxEatingTime);
        yield return new WaitForSeconds(eatingTime);

        if (plant != null)
        {
            PaprikaGrowing paprika = plant.GetComponent<PaprikaGrowing>();

            if (paprika != null)
            {
                if (paprika.GrowthStage > 0)
                    paprika.GrowthStage--;
                else
                    Destroy(plant);
            }
            else
            {
                Destroy(plant);
            }

            EatingUp();
        }

        _plant = null;
        IsEating = false;

        if (_patrol != null)
            _patrol.enabled = true;
    }

    private void EatingUp()
    {
        if (_soundManager != null)
            _soundManager.EatAnimals();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        Vector3 origin = transform.position + Vector3.up * 0.5f;

        Gizmos.DrawRay(origin, transform.forward * DetectionRange);
    }
}
