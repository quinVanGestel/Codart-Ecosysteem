using EntityInterfaces;
using UnityEngine;

/// <summary>
/// AI: Base class for mobile organisms that patrol, locate food matching their diet, chase it, and consume it.
/// </summary>
[RequireComponent(typeof(EntityMovement))]
[RequireComponent(typeof(EntityTargetSelector))]
[RequireComponent(typeof(EntityFeeder))]
public abstract class Animal : Entity, IAmAnimal
{
    #region Dependencies
    // AI: Backing fields for guaranteed sibling components; always access through the lookup properties below.
    private EntityMovement _movement;
    private EntityTargetSelector _targetSelector;
    private EntityFeeder _feeder;

    private EntityMovement Movement
    {
        get
        {
            _movement ??= GetComponent<EntityMovement>();
            return _movement;
        }
    }

    private EntityTargetSelector TargetSelector
    {
        get
        {
            _targetSelector ??= GetComponent<EntityTargetSelector>();
            return _targetSelector;
        }
    }

    private EntityFeeder Feeder
    {
        get
        {
            _feeder ??= GetComponent<EntityFeeder>();
            return _feeder;
        }
    }
    #endregion

    #region Properties
    /// <summary>
    /// AI: The food entity this animal is currently pursuing or eating, if any.
    /// </summary>
    public Entity CurrentTarget { get => TargetSelector.CurrentTarget; }
    #endregion

    #region Unity Lifecycle
    protected override void Update()
    {
        base.Update();
        UpdateForagingEntryPoint();
    }
    #endregion

    #region Diet Contract
    /// <summary>
    /// AI: Returns true when the candidate entity belongs to this animal's diet.
    /// </summary>
    protected abstract bool canEat(Entity candidate);
    #endregion

    #region Foraging Behavior
    private void UpdateForagingEntryPoint()
    {
        bool cannotAct = IsDead || Feeder.IsEating;
        if (cannotAct)
        {
            return;
        }

        bool hasTarget = TargetSelector.hasValidTarget();
        if (!hasTarget)
        {
            PatrolAndSearch();
            return;
        }

        PursueOrEatTarget();
    }

    private void PatrolAndSearch()
    {
        TargetSelector.ReleaseCurrentTarget();
        Movement.ResumePatrol();
        TargetSelector.TickSearch(this, canEat);
    }

    private void PursueOrEatTarget()
    {
        float distance = TargetSelector.getDistanceToCurrentTarget(out Vector3 closestPoint);
        bool withinEatDistance = distance <= Feeder.EatDistance;
        if (withinEatDistance)
        {
            StartEatingCurrentTarget();
            return;
        }

        // AI: Debug.Log($"{gameObject.name} chasing {TargetSelector.CurrentTarget.name} at distance {distance:F2}.");
        Movement.SetDestination(closestPoint);
    }

    private void StartEatingCurrentTarget()
    {
        // AI: Debug.Log($"{gameObject.name} reached {TargetSelector.CurrentTarget.name} and started eating.");
        Movement.Stop();
        Feeder.BeginEating(this, TargetSelector.CurrentTarget, OnEatingFinished);
    }

    private void OnEatingFinished()
    {
        TargetSelector.ReleaseCurrentTarget();
        TargetSelector.ResetSearchTimer();
        Movement.ResumePatrol();
    }
    #endregion
}


