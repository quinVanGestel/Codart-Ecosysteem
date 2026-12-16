using System.Collections;
using UnityEngine;

[RequireComponent(typeof(EntityEnergy))]
[RequireComponent(typeof(Reproduction))]
public abstract class Entity : MonoBehaviour
{
    [RangeAttribute(0, 1)]
    [SerializeField] private float _efficiency;
    [Tooltip("Readonly")]
    [SerializeField] private float _energy;
    public float Energy => _energy;

    private float _ageSeconds;
    public float AgeSeconds => _ageSeconds;

    [SerializeField] private float _maxAgeSeconds;

    public void Initialise()
    {
        _ageSeconds = 0f;
        Debug.Log(gameObject.name + " has just been born at " + transform.position.ToString());
    }


    private void Update()
    {
        AgingEntryPoint();
    }

    #region status update (vibecoded :3)
    private Coroutine statusRoutine;

    private void OnEnable()
    {
        statusRoutine = StartCoroutine(LogStatusPeriodically());
    }

    private void OnDisable()
    {
        if (statusRoutine != null)
        {
            StopCoroutine(statusRoutine);
            statusRoutine = null;
        }
    }

    private IEnumerator LogStatusPeriodically()
    {
        while (true)
        {
            yield return new WaitForSeconds(5f);
            Debug.Log(
                "age: " + _ageSeconds + "\n" +
                "energy: " + _energy
                , this);
        }
    }
    #endregion

    private void AgingEntryPoint()
    {
        _ageSeconds += Time.deltaTime;
        if (_ageSeconds > _maxAgeSeconds)
        {
            Die();
        }
    }

    public void Die()
    {
        Destroy(gameObject);
    }

    public void GiveEnergyTo(Entity receiver, float amount)
    {
        _energy -= amount;
        receiver.ReceiveEnergy(amount);
    }

    protected void ReceiveEnergy(float energy)
    {
        Debug.Log("ReceiveEnergy called, amount: " + energy);
        float energyToAdd = energy * _efficiency;
        _energy += energyToAdd;
        Debug.Log("added " + energyToAdd + ", energy is now " + _energy);
    }

}
