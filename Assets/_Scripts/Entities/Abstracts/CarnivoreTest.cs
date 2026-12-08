
using UnityEngine;
using System.Collections;

public class CarnivoreTest : MonoBehaviour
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

    private GameObject _animal;
    private bool isEating;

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
        if (isEating)
            return;

        if (_animal == null)
        {
            SearchForAnimal();
            return;
        }

        if (!_animal)
        {
            _animal = null;
            return;
        }

        MoveToAnimal();

        if (Vector3.Distance(transform.position, _animal.transform.position) <= EatDistance)
        {
            StartCoroutine(EatAnimal(_animal));
        }
    }


    void SearchForAnimal()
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

            if (!target.CompareTag("Animals"))
                return;

            if (target.GetComponent<CarnivoreTest>() == null &&
                target.GetComponent<HerbivoreTest>() == null)
                return;

            _animal = target;

            if (_patrol != null)
                _patrol.enabled = false;
        }
    }


    void MoveToAnimal()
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

    IEnumerator EatAnimal(GameObject animal)
    {
        isEating = true;

        float eatingTime = Random.Range(MinEatingTime, MaxEatingTime);
        yield return new WaitForSeconds(eatingTime);

        if (animal != null)
        {
            Destroy(animal);
            EatingUp();
        }

        _animal = null;
        isEating = false;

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
        Gizmos.color = Color.red;

        Vector3 origin = transform.position + Vector3.up * 0.5f;

        Gizmos.DrawRay(origin, transform.forward * DetectionRange);
    }
}
