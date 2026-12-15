using System.Collections;
using EntityInterfaces;
using UnityEngine;

/// <summary>
/// AI: Base class for all living organisms in the ecosystem, managing energy, metabolism, aging, and reproduction.
/// </summary>
public abstract class Entity : MonoBehaviour, IConsumeable
{
    #region Constants
    private const float STATUS_LOG_INTERVAL_SECONDS = 5f;
    #endregion

    #region Inspector Fields
    [Header("Energy & Metabolism")]
    [Tooltip("Fraction of incoming energy retained when receiving energy from sunrays, food, or birth (0 = none, 1 = 100%).")]
    [Range(0f, 1f)]
    [SerializeField] private float _efficiency = 1f;

    [Tooltip("Current stored energy of this entity. Reaching 0 triggers starvation when Energy Loss Per Second is above 0.")]
    [SerializeField] private float _energy;

    [Tooltip("Energy consumed every second for survival. Set to 0 for entities such as plants that do not starve over time.")]
    [SerializeField] private float _energyLossPerSecond;

    [Header("Reproduction")]
    [Tooltip("Minimum stored energy required before this entity can produce offspring.")]
    [SerializeField] private float _minimumEnergyForReproduction = 150f;

    [Tooltip("Maximum amount of energy transferred from the parent to each newborn offspring.")]
    [SerializeField] private float _amountOfEnergyGiveToChild = 100f;

    [Tooltip("Maximum horizontal distance from the parent at which offspring can spawn.")]
    [SerializeField] private float _reproductionRadius = 10f;

    [Header("Lifespan")]
    [Tooltip("Age in seconds after which the entity dies of old age. Set to 0 or less to disable old-age death.")]
    [SerializeField] private float _maxAgeSeconds = 1000f;

    [Tooltip("Minimum age in seconds before this entity becomes able to reproduce.")]
    [SerializeField] private float _fertileAgeSeconds = 10f;
    #endregion

    #region Private Fields
    private float _ageSeconds;
    private Coroutine _statusRoutine;
    private bool _isDead;
    #endregion

    #region Properties
    /// <summary>
    /// AI: Current energy stored by this entity.
    /// </summary>
    public float Energy { get => _energy; }

    /// <summary>
    /// AI: True once this entity has died and is scheduled for destruction.
    /// </summary>
    public bool IsDead { get => _isDead; }
    #endregion

    #region Public Methods
    /// <summary>
    /// AI: Initializes a newborn offspring's inherited traits and resets age and energy so energy is never duplicated on Instantiate.
    /// </summary>
    public void Initialise(
        float efficiency,
        float minimumEnergyForReproduction,
        float amountOfEnergyGiveToChild,
        float reproductionRadius,
        float fertileAgeSeconds,
        float maxAgeSeconds)
    {
        _efficiency = efficiency;
        _minimumEnergyForReproduction = minimumEnergyForReproduction;
        _amountOfEnergyGiveToChild = amountOfEnergyGiveToChild;
        _reproductionRadius = reproductionRadius;
        _fertileAgeSeconds = fertileAgeSeconds;
        _maxAgeSeconds = maxAgeSeconds;

        // AI: Reset energy to 0 before GiveEnergyTo transfers the parent's contribution so energy is strictly conserved.
        _energy = 0f;
        _ageSeconds = 0f;
        _isDead = false;

        OnInitialised();
        Debug.Log($"{gameObject.name} has just been born at {transform.position}");
    }

    /// <summary>
    /// AI: Transfers all remaining energy from this entity to the consumer and kills this entity.
    /// </summary>
    public virtual void OnConsumedBy(Entity consumer)
    {
        bool cannotConsume = consumer == null || _isDead;
        if (cannotConsume)
        {
            return;
        }

        // AI: Debug.Log($"{gameObject.name} was consumed by {consumer.name}, transferring {_energy} energy.");
        GiveEnergyTo(consumer, _energy);
        Die();
    }
    #endregion

    #region Unity Lifecycle
    protected virtual void OnInitialised()
    {
    }

    protected virtual void Start()
    {
    }

    protected virtual void Update()
    {
        ConsumeEnergyOverTime();
        ReproductionEntryPoint();
        AgingEntryPoint();
    }

    protected virtual void OnEnable()
    {
        StartStatusLogging();
    }

    protected virtual void OnDisable()
    {
        StopStatusLogging();
    }

    protected virtual void OnDestroy()
    {
    }
    #endregion

    #region Energy & Survival
    /// <summary>
    /// AI: Marks the entity as dead and destroys its GameObject.
    /// </summary>
    protected virtual void Die()
    {
        if (_isDead)
        {
            return;
        }

        _isDead = true;
        // AI: Debug.Log($"{gameObject.name} died at age {_ageSeconds:F1}s with {_energy:F1} energy.");
        Destroy(gameObject);
    }

    /// <summary>
    /// AI: Moves up to the requested amount of energy from this entity to the receiver without creating energy.
    /// </summary>
    protected void GiveEnergyTo(Entity receiver, float amount)
    {
        bool invalidTransfer = receiver == null || amount <= 0f || _energy <= 0f;
        if (invalidTransfer)
        {
            return;
        }

        float clampedAmount = Mathf.Min(amount, _energy);
        _energy -= clampedAmount;
        receiver.ReceiveEnergy(clampedAmount);
        // AI: Debug.Log($"{gameObject.name} gave {clampedAmount} energy to {receiver.name}.");
    }

    /// <summary>
    /// AI: Adds incoming energy scaled by this entity's efficiency factor.
    /// </summary>
    protected void ReceiveEnergy(float energy)
    {
        bool noEnergyToAdd = energy <= 0f;
        if (noEnergyToAdd)
        {
            return;
        }

        float energyToAdd = energy * _efficiency;
        _energy += energyToAdd;
        // AI: Debug.Log($"{gameObject.name} received {energyToAdd} energy (raw: {energy}), total is now {_energy}.");
    }

    private void ConsumeEnergyOverTime()
    {
        if (_isDead)
        {
            return;
        }

        bool hasPassiveEnergyLoss = _energyLossPerSecond > 0f;
        if (!hasPassiveEnergyLoss)
        {
            return;
        }

        float energySpent = _energyLossPerSecond * Time.deltaTime;
        _energy = Mathf.Max(0f, _energy - energySpent);

        bool outOfEnergy = _energy <= 0f;
        if (outOfEnergy)
        {
            // AI: Debug.Log($"{gameObject.name} starved to death.");
            Die();
        }
    }

    private void AgingEntryPoint()
    {
        if (_isDead)
        {
            return;
        }

        _ageSeconds += Time.deltaTime;

        bool hasMaxAge = _maxAgeSeconds > 0f;
        bool exceededMaxAge = _ageSeconds > _maxAgeSeconds;
        if (hasMaxAge && exceededMaxAge)
        {
            // AI: Debug.Log($"{gameObject.name} died of old age.");
            Die();
        }
    }
    #endregion

    #region Reproduction
    private void ReproductionEntryPoint()
    {
        if (_isDead)
        {
            return;
        }

        bool isTooYoung = _ageSeconds < _fertileAgeSeconds;
        if (isTooYoung)
        {
            return;
        }

        bool lacksEnergy = _energy < _minimumEnergyForReproduction;
        if (lacksEnergy)
        {
            return;
        }

        float energyForOffspring = Mathf.Min(_amountOfEnergyGiveToChild, _energy);
        bool hasEnergyForChild = energyForOffspring > 0f;
        if (!hasEnergyForChild)
        {
            return;
        }

        Reproduce(energyForOffspring);
    }

    private Entity Reproduce(float energyDedicatedToChild)
    {
        Debug.Log($"{gameObject.name}, located at {transform.position}, is about to give birth");
        Vector3 spawnPosition = findSpawnPosition(transform.position, _reproductionRadius);
        Entity offspring = Instantiate(this, spawnPosition, Quaternion.identity);
        offspring.Initialise(
            _efficiency,
            _minimumEnergyForReproduction,
            _amountOfEnergyGiveToChild,
            _reproductionRadius,
            _fertileAgeSeconds,
            _maxAgeSeconds);
        GiveEnergyTo(offspring, energyDedicatedToChild);
        return offspring;
    }

    private Vector3 findSpawnPosition(Vector3 startingPoint, float radius)
    {
        Vector2 offset = Random.insideUnitCircle * radius;
        Vector3 spawnPosition = new Vector3(
            startingPoint.x + offset.x,
            startingPoint.y,
            startingPoint.z + offset.y);
        return spawnPosition;
    }
    #endregion

    #region Status Update (vibecoded :3)
    private void StartStatusLogging()
    {
        _statusRoutine = StartCoroutine(LogStatusPeriodically());
    }

    private void StopStatusLogging()
    {
        bool hasStatusRoutine = _statusRoutine != null;
        if (!hasStatusRoutine)
        {
            return;
        }

        StopCoroutine(_statusRoutine);
        _statusRoutine = null;
    }

    private IEnumerator LogStatusPeriodically()
    {
        while (true)
        {
            yield return new WaitForSeconds(STATUS_LOG_INTERVAL_SECONDS);
            Debug.Log($"age: {_ageSeconds}\nenergy: {_energy}", this);
        }
    }
    #endregion
}


