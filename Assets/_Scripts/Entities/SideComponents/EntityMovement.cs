using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Animal))]
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(EntityPerception))]
public class EntityMovement : MonoBehaviour
{
    private Vector3 _targetPosition;

    private NavMeshAgent _navMeshReferenceBackingField;
    private NavMeshAgent NavMeshReference
    {
        get { return _navMeshReferenceBackingField ??= GetComponent<NavMeshAgent>(); }
    }

    public void EntitySpotted(Entity entity)
    {
        Vector3 entityPosition = entity.gameObject.transform.position;
        NavMeshReference.destination = entityPosition;
    }

}
