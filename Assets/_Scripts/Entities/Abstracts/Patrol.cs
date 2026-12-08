using TMPro;
using UnityEngine;

public class Patrol : MonoBehaviour
{
    public float XMin = -29.511f;
    public float ZMin = -14.41f;

    public float XMax = 28.25f;
    public float ZMax = 13.14f;

    public float YTarget = 22.6f;

    private Vector3 targetPosition;

    private void Start()
    {
        SetNewTargetPosition();
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            5 * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            SetNewTargetPosition();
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
