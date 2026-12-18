using UnityEngine;

[RequireComponent(typeof(Entity))]
public class Reproduction : MonoBehaviour
{
    [SerializeField] private float _fertileAgeSeconds;
    [SerializeField] private float _reproductionRadius;
    [SerializeField] private float _minimumEnergyForReproduction;
    [SerializeField] private float _amountOfEnergyGiveToChild;
    private Entity _entityReference;

    private void Awake()
    {
        FetchDependencies();
    }

    private void FetchDependencies()
    {
        _entityReference = GetComponent<Entity>();
    }

    private void Update()
    {
        ReproductionEntryPoint();
    }

    private void ReproductionEntryPoint()
    {
        if (_entityReference.AgeSeconds < _fertileAgeSeconds)
        {
            return;
        }
        if (_entityReference.Energy < _minimumEnergyForReproduction)
        {
            return;
        }

        float energyForOffspring = _amountOfEnergyGiveToChild;
        if (_entityReference.Energy - energyForOffspring < 0)
        {
            energyForOffspring = _entityReference.Energy;
        }

        if (energyForOffspring == 0)
        {
            return;
        }

        Reproduce(energyForOffspring);

    }

    private Entity Reproduce(float energyDedicatedToChild)
    {
        Debug.Log(gameObject.name + ", located at " + transform.position.ToString() + ", is about to give birth");
        Entity offspring = Instantiate(gameObject, findSpawnPosition(transform.position, _reproductionRadius), Quaternion.identity).GetComponent<Entity>();
        offspring.Initialise();

        _entityReference.GiveEnergyTo(offspring, energyDedicatedToChild);

        return offspring;
    }

    private Vector3 findSpawnPosition(Vector3 startingPoint, float radius)
    {
        // Vector3 radiusSphere = new(radius, 0f, radius);
        Vector3 spawnPosition = Random.insideUnitSphere * radius;
        float fixedYPosition = transform.position.y;
        Vector3 spawnPositionFixedY = new(spawnPosition.x, fixedYPosition, spawnPosition.y);
        // float personalSpace;
        // Physics.CheckSphere(spawnPositionFixedY,personalSpace,;

        return spawnPositionFixedY;
    }
}
