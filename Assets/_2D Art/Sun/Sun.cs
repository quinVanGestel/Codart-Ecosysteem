using UnityEngine;

[RequireComponent(typeof(SunRayCalculations))]
public class Sun : MonoBehaviour
{
    [Tooltip("The amount of rays the sun sends every second. Does not increase the total amount of energy the sun gives out. Only the way it is spread.")]
    [SerializeField] private float _raysPerSecond;
    [Tooltip("The amount of energy the sun sends to the land every second. Will never be any more or any less than this number. If the land were completely covered in plants, this number is the amount of energy that would enter the system.")]
    [SerializeField] private float _energyPerSecond;

    private float _energyPerRay
    {
        get
        {
            if (_raysPerSecond == 0)
            {
                return _energyPerSecond * Efficiency;   // Q: Odd and unintuitive but I gotta put something here ¯\_(ツ)_/¯
            }

            return (_energyPerSecond / _raysPerSecond) * Efficiency;
        }
    }

    [Range(0f, 1f)]
    public float Efficiency;

    [SerializeField] private LayerMask _layerMask;
    private float _timeSinceLastRay;

    [SerializeField] private float _maxDistance;

    private SunRayCalculations _sunRayCalculations; // Backing field, don't use this.
    private SunRayCalculations SunRayCalculations
    {
        get
        {
            _sunRayCalculations ??= GetComponent<SunRayCalculations>();
            return _sunRayCalculations;
        }
    }

    public bool DebugMode;

    private void Update()
    {
        RayRoutineEntry();
    }

    private void RayRoutineEntry()
    {
        if (_timeSinceLastRay <= 1f / _raysPerSecond)
        {
            _timeSinceLastRay += Time.deltaTime;
            return;
        }

        _timeSinceLastRay = RayRoutineRecursive(_timeSinceLastRay);
    }

    private float RayRoutineRecursive(float timeSinceLastRay)
    {
        if (timeSinceLastRay <= 1f / _raysPerSecond)
        {
            return timeSinceLastRay;
        }

        SendRay();
        timeSinceLastRay -= 1f / _raysPerSecond;
        return RayRoutineRecursive(timeSinceLastRay);
    }

    private void SendRay()
    {
        Ray ray = SunRayCalculations.GetRay(DebugMode);
        QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.Ignore;
        RaycastHit hitInfo;
        bool raycastSuccess = Physics.Raycast(ray, out hitInfo, _maxDistance, _layerMask, queryTriggerInteraction);
        if (raycastSuccess)
        {
            ProcessRaycastHit(hitInfo);
        }

        // Debug.Log("Ray sent");
        // Debug.Log("Ray has been sent from " + origin + " to direction " + direction);
    }

    private void ProcessRaycastHit(RaycastHit hitInfo)
    {
        // Debug.Log("Sun has hit something");
        Collider hitCollider = hitInfo.collider;
        if (hitCollider == null)
        {
            // Debug.Log("It does not have a collider. Ignoring.");
            return;
        }

        GameObject hitGameObject = hitCollider.gameObject;
        if (hitGameObject == null)
        {
            // Debug.Log("It does not have a gameObject. Ignoring.");
            return;
        }

        Interfaces.ISunRayable sunRayableObject = hitGameObject.GetComponent<Interfaces.ISunRayable>();
        if (sunRayableObject == null)
        {
            // Debug.Log("It does not have a sunRayableObject. Ignoring.");
            return;
        }

        // Debug.Log("Giving " + hitGameObject.name + _energyPerRay.ToString() + " energy.");
        sunRayableObject.ReceiveSunRay(_energyPerRay);
    }


}
