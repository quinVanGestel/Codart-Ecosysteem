using System;
using UnityEngine;

/// <summary>
/// AI: Scans for nearby valid food entities, tracks the active target, and manages predator prey claims.
/// </summary>
[RequireComponent(typeof(EntityColliderCalculations))]
public class EntityTargetSelector : MonoBehaviour
{
    #region Inspector Fields
    [Header("Detection")]
    [Tooltip("Maximum horizontal distance within which food targets can be detected.")]
    [SerializeField] private float _detectionRange = 10f;

    [Tooltip("Time in seconds between target scan sweeps while patrolling.")]
    [SerializeField] private float _searchInterval = 0.5f;
    #endregion

    #region Private Fields
    private Entity _currentTarget;
    private float _searchTimer;
    #endregion

    #region Dependencies
    // AI: Backing field for guaranteed collider calculation helper; access via ColliderCalculations property.
    private EntityColliderCalculations _colliderCalculations;

    private EntityColliderCalculations ColliderCalculations
    {
        get
        {
            _colliderCalculations ??= GetComponent<EntityColliderCalculations>();
            return _colliderCalculations;
        }
    }
    #endregion

    #region Properties
    /// <summary>
    /// AI: Currently selected target entity, or null if no target is active.
    /// </summary>
    public Entity CurrentTarget { get => _currentTarget; }
    #endregion

    #region Unity Lifecycle
    private void OnDisable()
    {
        ReleaseCurrentTarget();
    }

    private void OnDestroy()
    {
        ReleaseCurrentTarget();
    }
    #endregion

    #region Public API
    /// <summary>
    /// AI: Returns true if a non-null, living target is currently selected.
    /// </summary>
    public bool hasValidTarget()
    {
        bool hasTarget = _currentTarget != null;
        if (!hasTarget)
        {
            return false;
        }

        bool targetIsAlive = !_currentTarget.IsDead;
        return targetIsAlive;
    }

    /// <summary>
    /// AI: Calculates the horizontal distance and closest surface point to the current target.
    /// </summary>
    public float getDistanceToCurrentTarget(out Vector3 closestPoint)
    {
        bool noValidTarget = !hasValidTarget();
        if (noValidTarget)
        {
            closestPoint = transform.position;
            return Mathf.Infinity;
        }

        float distance = ColliderCalculations.getClosestHorizontalPoint(_currentTarget, out closestPoint);
        return distance;
    }

    /// <summary>
    /// AI: Counts down the scan cooldown and performs a target search when ready.
    /// </summary>
    public void TickSearch(Entity owner, Func<Entity, bool> canEatPredicate)
    {
        _searchTimer -= Time.deltaTime;
        bool searchTimerExpired = _searchTimer <= 0f;
        if (!searchTimerExpired)
        {
            return;
        }

        SearchForTarget(owner, canEatPredicate);
        _searchTimer = _searchInterval;
    }

    /// <summary>
    /// AI: Resets the scan cooldown so the entity searches immediately on the next idle frame.
    /// </summary>
    public void ResetSearchTimer()
    {
        _searchTimer = 0f;
    }

    /// <summary>
    /// AI: Clears the active target and removes any predator claim held on it.
    /// </summary>
    public void ReleaseCurrentTarget()
    {
        bool hasTarget = _currentTarget != null;
        if (!hasTarget)
        {
            return;
        }

        // AI: Debug.Log($"{gameObject.name} released target {_currentTarget.name}.");
        TargetClaimRegistry.Release(_currentTarget);
        _currentTarget = null;
    }
    #endregion

    #region Target Search & Validation
    private void SearchForTarget(Entity owner, Func<Entity, bool> canEatPredicate)
    {
        TargetClaimRegistry.PruneInvalidClaims();

        Entity[] candidates = FindObjectsByType<Entity>();
        float closestDistance = _detectionRange;
        Entity closestTarget = null;

        foreach (Entity candidate in candidates)
        {
            bool candidateIsValid = isValidTarget(candidate, owner, canEatPredicate);
            if (!candidateIsValid)
            {
                continue;
            }

            float distance = ColliderCalculations.getClosestHorizontalPoint(candidate, out _);
            bool isCloser = distance < closestDistance;
            if (isCloser)
            {
                closestDistance = distance;
                closestTarget = candidate;
            }
        }

        bool foundTarget = closestTarget != null;
        if (foundTarget)
        {
            SetCurrentTarget(closestTarget);
        }
    }

    private bool isValidTarget(Entity candidate, Entity owner, Func<Entity, bool> canEatPredicate)
    {
        bool candidateIsMissing = candidate == null || candidate == owner || candidate.IsDead;
        if (candidateIsMissing)
        {
            return false;
        }

        bool cannotEatCandidate = canEatPredicate == null || !canEatPredicate(candidate);
        if (cannotEatCandidate)
        {
            return false;
        }

        // AI: Prevent multiple predators from claiming and chasing the exact same animal.
        bool alreadyClaimed = shouldClaimTarget(candidate) && TargetClaimRegistry.isClaimed(candidate);
        if (alreadyClaimed)
        {
            return false;
        }

        // AI: Prevent two animals from simultaneously locking onto each other.
        bool mutualTargeting = isTargetingOwner(candidate, owner);
        if (mutualTargeting)
        {
            return false;
        }

        return true;
    }

    private bool isTargetingOwner(Entity candidate, Entity owner)
    {
        Animal otherAnimal = candidate as Animal;
        bool isAnimal = otherAnimal != null;
        if (!isAnimal)
        {
            return false;
        }

        bool targetsOwner = otherAnimal.CurrentTarget == owner;
        return targetsOwner;
    }

    private bool shouldClaimTarget(Entity target)
    {
        // AI: Only animal prey are claimed exclusively; plants can be grazed by multiple herbivores.
        bool targetIsAnimal = target is Animal;
        return targetIsAnimal;
    }

    private void SetCurrentTarget(Entity target)
    {
        ReleaseCurrentTarget();
        _currentTarget = target;

        bool shouldClaim = _currentTarget != null && shouldClaimTarget(_currentTarget);
        if (shouldClaim)
        {
            TargetClaimRegistry.Claim(_currentTarget);
        }

        // AI: Debug.Log($"{gameObject.name} selected target {_currentTarget.name}.");
    }
    #endregion
}

