using System;
using System.Collections;
using EntityInterfaces;
using UnityEngine;

/// <summary>
/// AI: Executes timed feeding routines, delegates energy consumption to IConsumeable targets, and plays eating audio.
/// </summary>
public class EntityFeeder : MonoBehaviour
{
    #region Inspector Fields
    [Header("Eating")]
    [Tooltip("Maximum horizontal distance at which this entity can start eating its target.")]
    [SerializeField] private float _eatDistance = 1f;

    [Tooltip("Minimum time in seconds required to finish eating a target.")]
    [SerializeField] private float _minEatingTime = 1f;

    [Tooltip("Maximum time in seconds required to finish eating a target.")]
    [SerializeField] private float _maxEatingTime = 5f;
    #endregion

    #region Private Fields
    private SoundManager _soundManager;
    private bool _isEating;
    #endregion

    #region Properties
    /// <summary>
    /// AI: Maximum horizontal distance from which eating can begin.
    /// </summary>
    public float EatDistance { get => _eatDistance; }

    /// <summary>
    /// AI: True while an eating coroutine is actively running.
    /// </summary>
    public bool IsEating { get => _isEating; }
    #endregion

    #region Unity Lifecycle
    private void Start()
    {
        CacheSoundManager();
    }

    private void OnDisable()
    {
        ResetEatingState();
    }
    #endregion

    #region Public Methods
    /// <summary>
    /// AI: Starts the timed eating coroutine if not already eating and both consumer and target are valid.
    /// </summary>
    public void BeginEating(Entity consumer, IConsumeable target, Action onCompleted)
    {
        bool cannotStartEating = _isEating || consumer == null || target == null;
        if (cannotStartEating)
        {
            return;
        }

        StartCoroutine(EatTargetRoutine(consumer, target, onCompleted));
    }
    #endregion

    #region Eating Routine
    private void CacheSoundManager()
    {
        _soundManager = FindAnyObjectByType<SoundManager>();
    }

    private void ResetEatingState()
    {
        _isEating = false;
    }

    private IEnumerator EatTargetRoutine(Entity consumer, IConsumeable target, Action onCompleted)
    {
        _isEating = true;

        float eatingDuration = UnityEngine.Random.Range(_minEatingTime, _maxEatingTime);
        // AI: Debug.Log($"{consumer.name} eating for {eatingDuration:F2}s.");
        yield return new WaitForSeconds(eatingDuration);

        ConsumeTargetIfValid(consumer, target);

        _isEating = false;
        onCompleted?.Invoke();
    }

    private void ConsumeTargetIfValid(Entity consumer, IConsumeable target)
    {
        bool consumerIsDead = consumer == null || consumer.IsDead;
        if (consumerIsDead)
        {
            return;
        }

        Entity targetEntity = target as Entity;
        bool targetIsInvalid = targetEntity == null || targetEntity.IsDead;
        if (targetIsInvalid)
        {
            return;
        }

        target.OnConsumedBy(consumer);
        PlayEatSound();
    }

    private void PlayEatSound()
    {
        bool hasSoundManager = _soundManager != null;
        if (!hasSoundManager)
        {
            return;
        }

        _soundManager.EatAnimals();
    }
    #endregion
}

