
using UnityEngine;

public class EntityMovement : MonoBehaviour
{
    [Header("Patrol Area")]
    public float XMin = -29.511f;
    public float ZMin = -14.41f;
    public float XMax = 28.25f;
    public float ZMax = 13.14f;
    public float YTarget = 22.6f;

    [Header("Movement")]
    public float MoveSpeed = 5f;
    public float RotationSpeed = 5f;

    [Header("Waiting")]
    public float MinWaitTime = 0.5f;
    public float MaxWaitTime = 2f;

    [Header("New Destination")]
    public float MinTravelTime = 2f;
    public float MaxTravelTime = 5f;

    private Vector3 targetPosition;
    private float travelTimer;
    private float waitTimer;
    private bool isWaiting;

    private void OnEnable()
    {
        SetNewTargetPosition();
        isWaiting = false;
    }

    private void Update()
    {
        if (isWaiting)
        {
            waitTimer -= Time.deltaTime;

            if (waitTimer <= 0f)
            {
                isWaiting = false;
                SetNewTargetPosition();
            }

            return;
        }

        travelTimer -= Time.deltaTime;

        Vector3 direction = targetPosition - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                RotationSpeed * Time.deltaTime
            );
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            MoveSpeed * Time.deltaTime
        );

        if (travelTimer <= 0f ||
            Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            isWaiting = true;
            waitTimer = Random.Range(MinWaitTime, MaxWaitTime);
        }
    }

    private void SetNewTargetPosition()
    {
        targetPosition = new Vector3(
            Random.Range(XMin, XMax),
            YTarget,
            Random.Range(ZMin, ZMax)
        );

        travelTimer = Random.Range(MinTravelTime, MaxTravelTime);
    }
}
