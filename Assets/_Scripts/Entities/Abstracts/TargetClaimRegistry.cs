using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// AI: Tracks which prey entities are currently claimed by predators so multiple hunters do not chase the same target.
/// </summary>
public static class TargetClaimRegistry
{
    #region Static Fields
    private static readonly HashSet<Entity> _claimedTargets = new HashSet<Entity>();
    #endregion

    #region Initialization
    // AI: Clears static claim state when entering Play Mode with Domain Reload disabled.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetClaims()
    {
        _claimedTargets.Clear();
    }
    #endregion

    #region Public Methods
    /// <summary>
    /// AI: Removes any destroyed or dead entities from the active claim registry.
    /// </summary>
    public static void PruneInvalidClaims()
    {
        _claimedTargets.RemoveWhere(target => target == null || target.IsDead);
    }

    /// <summary>
    /// AI: Returns true if another predator has already claimed the given target.
    /// </summary>
    public static bool isClaimed(Entity target)
    {
        bool hasNoTarget = target == null;
        if (hasNoTarget)
        {
            return false;
        }

        return _claimedTargets.Contains(target);
    }

    /// <summary>
    /// AI: Marks the target as claimed by a predator.
    /// </summary>
    public static void Claim(Entity target)
    {
        bool hasNoTarget = target == null;
        if (hasNoTarget)
        {
            return;
        }

        _claimedTargets.Add(target);
    }

    /// <summary>
    /// AI: Releases a claim when a predator finishes eating, switches targets, or dies.
    /// </summary>
    public static void Release(Entity target)
    {
        bool hasNoTarget = target == null;
        if (hasNoTarget)
        {
            return;
        }

        _claimedTargets.Remove(target);
    }
    #endregion
}

