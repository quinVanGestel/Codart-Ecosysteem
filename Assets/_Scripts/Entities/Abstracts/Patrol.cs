
using UnityEngine;

public class Patrol : MonoBehaviour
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
    public float MinWaitTime = 1f;
    public float MaxWaitTime = 3f;

    private Vector3 targetPosition;
    private bool isWaiting;
    private float waitTimer;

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

        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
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
    }
}
