using System;
using UnityEngine;

[RequireComponent(typeof(Entity))]
[RequireComponent(typeof(EntityMovement))]
public class EntityPerception : MonoBehaviour
{
    public float ViewRange;

    [Range(0f, 360f)]
    public float FieldOfViewDegrees;
    private Transform Origin => transform;
    public LayerMask LayerMask;

    private EntityMovement _entityMovementReferenceBackingField;
    private EntityMovement EntityMovementReference
    {
        get { return _entityMovementReferenceBackingField ??= GetComponent<EntityMovement>(); }
    }

    private void Update()
    {
        SendRay();
    }

    private void SendRay()
    {
        Ray ray = new(transform.position, QTools.getRandomNormalisedHorizontalDirectionWithinFOV(Origin, FieldOfViewDegrees));
        bool somethingWasHit = Physics.Raycast(ray, out RaycastHit hitInfo, ViewRange, LayerMask);
        if (somethingWasHit)
        {
            ProcessHit(hitInfo.collider.gameObject);
        }
    }

    private void ProcessHit(GameObject hitGameObject)
    {
        Entity entityReference = hitGameObject.GetComponent<Entity>();
        if (entityReference == null)
        {
            entityReference = hitGameObject.GetComponentInParent<Entity>();
        }

        if (entityReference == null)
        {
            return;
        }

        EntityMovementReference.EntitySpotted(entityReference);
    }


}
