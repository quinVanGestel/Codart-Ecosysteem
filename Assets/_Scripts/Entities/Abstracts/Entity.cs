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
    [SerializeField] private float _fertileAgeSeconds;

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

        float energyForOffspring;
        if (_energy - _amountOfEnergyGiveToChild < 0)
        {

        }

        Reproduce(_amountOfEnergyGiveToChild);
        _energy -= _amountOfEnergyGiveToChild;

    }

    private Entity Reproduce(float energy)
    {
        Entity offspring = Instantiate(this, findSpawnPosition(transform.position, _reproductionRadius), Quaternion.identity);
        return offspring;
    }

    private Vector3 findSpawnPosition(Vector3 startingPoint, float radius)
    {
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
