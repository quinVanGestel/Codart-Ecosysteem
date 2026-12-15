using UnityEngine;

/// <summary>
/// AI: Computes horizontal (XZ) distances and closest surface points against a target component's colliders.
/// </summary>
public class EntityColliderCalculations : MonoBehaviour
{
    #region Distance Queries
    /// <summary>
    /// AI: Finds the closest enabled non-trigger collider surface point on the target and returns the XZ distance to it.
    /// </summary>
    public float getClosestHorizontalPoint(Component target, out Vector3 closestPoint)
    {
        bool hasNoTarget = target == null;
        if (hasNoTarget)
        {
            closestPoint = transform.position;
            return Mathf.Infinity;
        }

        Collider[] colliders = target.GetComponentsInChildren<Collider>();
        float closestDistance = Mathf.Infinity;
        closestPoint = target.transform.position;

        foreach (Collider currentCollider in colliders)
        {
            // AI: Ignore trigger colliders (such as mouth sensor triggers) so distance measures body bounds.
            bool shouldSkipCollider = currentCollider == null || !currentCollider.enabled || currentCollider.isTrigger;
            if (shouldSkipCollider)
            {
                continue;
            }

            Vector3 point = currentCollider.ClosestPoint(transform.position);
            float distance = getHorizontalDistance(transform.position, point);

            bool isCloser = distance < closestDistance;
            if (isCloser)
            {
                closestDistance = distance;
                closestPoint = point;
            }
        }

        bool foundNoValidCollider = float.IsPositiveInfinity(closestDistance);
        if (foundNoValidCollider)
        {
            closestPoint = target.transform.position;
            closestDistance = getHorizontalDistance(transform.position, closestPoint);
        }

        return closestDistance;
    }

    private float getHorizontalDistance(Vector3 origin, Vector3 destination)
    {
        Vector3 delta = destination - origin;
        delta.y = 0f;
        return delta.magnitude;
    }
    #endregion
}

