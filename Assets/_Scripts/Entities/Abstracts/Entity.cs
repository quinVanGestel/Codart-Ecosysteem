using EntityInterfaces;
using UnityEngine;

public abstract class Entity : MonoBehaviour
{


    [RangeAttribute(0, 1)]
    [SerializeField] private float _efficiency;
    private float _energy;
    [SerializeField] private float _minimumEnergyForReproduction;
    [SerializeField] private float _amountOfEnergyGiveToChild;
    [SerializeField] private float _reproductionRadius;
    private float _ageSeconds;
    [SerializeField] private float _maxAgeSeconds;

    [SerializeField] private float _fertileAgeSeconds;


    public void Initialise(float efficiency, float minimumEnergyForReproduction, float amountOfEnergyGiveToChild, float reproductionRadius, float fertileAgeSeconds, float maxAgeSeconds)
    {
        _efficiency = efficiency;
        _minimumEnergyForReproduction = minimumEnergyForReproduction;
        _amountOfEnergyGiveToChild = amountOfEnergyGiveToChild;
        _reproductionRadius = reproductionRadius;
        _fertileAgeSeconds = fertileAgeSeconds;
        _maxAgeSeconds = maxAgeSeconds;
        _ageSeconds = 0f;
    }


    private void Update()
    {
        _ageSeconds += Time.deltaTime * TimeManager.Instance.TimeSpeed;
        ReproductionEntryPoint();
    }

    private void ReproductionEntryPoint()
    {
        if (_ageSeconds < _fertileAgeSeconds)
        {
            return;
        }
        if (_energy < _minimumEnergyForReproduction)
        {
            return;
        }

        float energyForOffspring = _amountOfEnergyGiveToChild;
        if (_energy - energyForOffspring < 0)
        {
            energyForOffspring = _energy;
        }

        Reproduce(energyForOffspring);

    }

    private Entity Reproduce(float energyDedicatedToChild)
    {

        Entity offspring = Instantiate(this, findSpawnPosition(transform.position, _reproductionRadius), Quaternion.identity);
        offspring.Initialise(_efficiency, _minimumEnergyForReproduction, _amountOfEnergyGiveToChild, _reproductionRadius, _fertileAgeSeconds, _maxAgeSeconds);
        GiveEnergyTo(offspring, energyDedicatedToChild);
        return offspring;
    }

    private void GiveEnergyTo(Entity receiver, float amount)
    {
        _energy -= amount;
        receiver.ReceiveEnergy(amount);
    }

    private Vector3 findSpawnPosition(Vector3 startingPoint, float radius)
    {
        // Vector3 radiusSphere = new(radius, 0f, radius);
        Vector3 spawnPosition = Random.insideUnitSphere * radius;
        float fixedYPosition = transform.position.y;
        Vector3 spawnPositionFixedY = new(spawnPosition.x, fixedYPosition, spawnPosition.y);
float personalSpace;
// Physics.CheckSphere(spawnPositionFixedY,personalSpace,;

        return new(startingPoint.x + radius, startingPoint.y + radius, startingPoint.z + radius);
    }

    protected void ReceiveEnergy(float energy)
    {
        Debug.Log("ReceiveEnergy called, amount: " + energy);
        float energyToAdd = energy * _efficiency;
        _energy += energyToAdd;
        Debug.Log("added " + energyToAdd + ", energy is now " + _energy);
    }

}
