
using UnityEngine;
using System.Collections.Generic;

public class PlacementChecker : MonoBehaviour
{
    [Header("References")]
    private Camera _mainCamera;

    [Header("Placement Settings")]
    public float SpawnDistance = 1f;

    [Header("Forbidden Tag")]
    public string UnPlaceableTag = "UnPlaceable";


    private void Start()
    {
        _mainCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
    }
    public bool TryGetPlacement(
        Vector2 screenPosition,
        List<GameObject> existingOrganisms,
        out Vector3 spawnPosition)
    {
        spawnPosition = Vector3.zero;

        if (_mainCamera == null)
            return false;

        Ray ray = _mainCamera.ScreenPointToRay(screenPosition);

        if (!Physics.Raycast(ray, out RaycastHit hit))
            return false;

        // Check if the hit object or one of its parents
        // has the UnPlaceable tag
        if (HasUnPlaceableTag(hit.collider.transform))
            return false;

        // Prevent placing on existing organisms
        if (IsExistingOrganism(hit.collider.transform, existingOrganisms))
            return false;

        spawnPosition = hit.point;

        // Check minimum distance from existing organisms
        foreach (GameObject organism in existingOrganisms)
        {
            if (organism == null)
                continue;

            Vector2 existingPosition = new Vector2(
                organism.transform.position.x,
                organism.transform.position.z
            );

            Vector2 newPosition = new Vector2(
                spawnPosition.x,
                spawnPosition.z
            );

            if (Vector2.Distance(existingPosition, newPosition) < SpawnDistance)
                return false;
        }

        return true;
    }

    private bool HasUnPlaceableTag(Transform hitTransform)
    {
        Transform current = hitTransform;

        while (current != null)
        {
            if (current.CompareTag(UnPlaceableTag))
                return true;

            current = current.parent;
        }

        return false;
    }

    private bool IsExistingOrganism(
        Transform hitTransform,
        List<GameObject> existingOrganisms)
    {
        foreach (GameObject organism in existingOrganisms)
        {
            if (organism == null)
                continue;

            if (hitTransform == organism.transform ||
                hitTransform.IsChildOf(organism.transform))
            {
                return true;
            }
        }

        return false;
    }
}
