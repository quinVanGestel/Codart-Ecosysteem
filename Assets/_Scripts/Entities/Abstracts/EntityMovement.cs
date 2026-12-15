using UnityEngine;

/// <summary>
/// AI: Handles autonomous horizontal patrolling and directed target chasing while preserving current Y height.
/// </summary>
public class EntityMovement : MonoBehaviour
{
    #region Constants
    private const float MINIMUM_DIRECTION_SQR_MAGNITUDE = 0.001f;
    #endregion

    #region Inspector Fields
    [Header("Patrol Area")]
    [Tooltip("Minimum world X coordinate used when picking random patrol destinations.")]
    [SerializeField] private float _xMin = -29.511f;

    [Tooltip("Minimum world Z coordinate used when picking random patrol destinations.")]
    [SerializeField] private float _zMin = -14.41f;

    [Tooltip("Maximum world X coordinate used when picking random patrol destinations.")]
    [SerializeField] private float _xMax = 28.25f;

    [Tooltip("Maximum world Z coordinate used when picking random patrol destinations.")]
    [SerializeField] private float _zMax = 13.14f;

    [Header("Movement")]
    [Tooltip("Horizontal movement speed in world units per second.")]
    [SerializeField] private float _moveSpeed = 3f;

    [Tooltip("Angular interpolation speed when turning toward the current movement direction.")]
    [SerializeField] private float _rotationSpeed = 5f;

    [Tooltip("Horizontal distance threshold at which a patrol destination counts as reached.")]
    [SerializeField] private float _stoppingDistance = 0.1f;

    [Header("Waiting")]
    [Tooltip("Minimum idle duration in seconds after reaching a patrol point or timing out.")]
    [SerializeField] private float _minWaitTime = 0.5f;

    [Tooltip("Maximum idle duration in seconds after reaching a patrol point or timing out.")]
    [SerializeField] private float _maxWaitTime = 2f;

    [Header("New Destination")]
    [Tooltip("Minimum travel duration in seconds before picking a new patrol point.")]
    [SerializeField] private float _minTravelTime = 2f;

    [Tooltip("Maximum travel duration in seconds before picking a new patrol point.")]
    [SerializeField] private float _maxTravelTime = 5f;
    #endregion

    #region Private Fields
    private Vector3 _patrolTarget;
    private Vector3 _chaseTarget;
    private float _travelTimer;
    private float _waitTimer;
    private bool _isWaiting;
    private bool _hasChaseTarget;
    private bool _isStopped;
    #endregion

    #region Unity Lifecycle
    private void OnEnable()
    {
        InitialiseMovementState();
    }

    private void Update()
    {
        MovementUpdateEntryPoint();
    }
    #endregion

    #region Public Controls
    /// <summary>
    /// AI: Switches movement into chase mode toward the given world position.
    /// </summary>
    public void SetDestination(Vector3 worldDestination)
    {
        _isStopped = false;
        _isWaiting = false;
        _hasChaseTarget = true;
        _chaseTarget = worldDestination;
    }

    /// <summary>
    /// AI: Clears any chase target and resumes autonomous patrolling.
    /// </summary>
    public void ResumePatrol()
    {
        _isStopped = false;
        if (!_hasChaseTarget)
        {
            return;
        }

        _hasChaseTarget = false;
        _isWaiting = false;
        PickNewPatrolTarget();
    }

    /// <summary>
    /// AI: Halts both patrolling and chasing (for example while eating).
    /// </summary>
    public void Stop()
    {
        _isStopped = true;
        _hasChaseTarget = false;
    }
    #endregion

    #region Movement Logic
    private void InitialiseMovementState()
    {
        _hasChaseTarget = false;
        _isStopped = false;
        _isWaiting = false;
        PickNewPatrolTarget();
    }

    private void MovementUpdateEntryPoint()
    {
        if (_isStopped)
        {
            return;
        }

        if (_hasChaseTarget)
        {
            MoveToward(_chaseTarget);
            return;
        }

        UpdatePatrol();
    }

    private void UpdatePatrol()
    {
        if (_isWaiting)
        {
            UpdateWaitingTimer();
            return;
        }

        _travelTimer -= Time.deltaTime;
        MoveToward(_patrolTarget);

        bool travelTimeExpired = _travelTimer <= 0f;
        bool arrivedAtTarget = isPatrolDestinationReached();
        if (travelTimeExpired || arrivedAtTarget)
        {
            BeginWaiting();
        }
    }

    private void UpdateWaitingTimer()
    {
        _waitTimer -= Time.deltaTime;
        bool finishedWaiting = _waitTimer <= 0f;
        if (!finishedWaiting)
        {
            return;
        }

        _isWaiting = false;
        PickNewPatrolTarget();
    }

    private bool isPatrolDestinationReached()
    {
        Vector2 currentPosition = new Vector2(transform.position.x, transform.position.z);
        Vector2 targetPosition = new Vector2(_patrolTarget.x, _patrolTarget.z);
        float remainingDistance = Vector2.Distance(currentPosition, targetPosition);
        bool reached = remainingDistance <= _stoppingDistance;
        return reached;
    }

    private void BeginWaiting()
    {
        _isWaiting = true;
        _waitTimer = Random.Range(_minWaitTime, _maxWaitTime);
        // AI: Debug.Log($"{gameObject.name} waiting for {_waitTimer:F2}s at patrol point.");
    }

    private void MoveToward(Vector3 destination)
    {
        // AI: Lock movement to the current Y position so gravity/terrain placement remains intact.
        Vector3 horizontalDestination = new Vector3(destination.x, transform.position.y, destination.z);
        Vector3 direction = horizontalDestination - transform.position;

        RotateToward(direction);
        TranslateToward(horizontalDestination);
    }

    private void RotateToward(Vector3 direction)
    {
        bool hasValidDirection = direction.sqrMagnitude > MINIMUM_DIRECTION_SQR_MAGNITUDE;
        if (!hasValidDirection)
        {
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            _rotationSpeed * Time.deltaTime);
    }

    private void TranslateToward(Vector3 destination)
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            destination,
            _moveSpeed * Time.deltaTime);
    }

    private void PickNewPatrolTarget()
    {
        _patrolTarget = new Vector3(
            Random.Range(_xMin, _xMax),
            transform.position.y,
            Random.Range(_zMin, _zMax));

        _travelTimer = Random.Range(_minTravelTime, _maxTravelTime);
        // AI: Debug.Log($"{gameObject.name} picked new patrol target {_patrolTarget}.");
    }
    #endregion
}


