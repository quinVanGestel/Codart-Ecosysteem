using System.Threading.Tasks;
using Unity.VisualScripting;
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
                return 0f;
            }

            return _energyPerSecond / _raysPerSecond;
        }
    }

    private float _timeSinceLastRay;

    public float MaxDistance;
    public bool DebugMode;

    private SunRayCalculations _sunRayCalculations; // Backing field, don't use this.
    private SunRayCalculations SunRayCalculations
    {
        get
        {
            _sunRayCalculations ??= GetComponent<SunRayCalculations>();
            return _sunRayCalculations;
        }
    }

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
        Vector3 direction = SunRayCalculations.getNormalisedDirection();
        Vector3 origin = SunRayCalculations._origin;
        Ray ray = new(origin, direction);
        Debug.DrawRay(origin, direction);
        Physics.Raycast(ray, out RaycastHit hitInfo, MaxDistance);

        ProcessRaycastHit(hitInfo);

        // Debug.Log("Ray sent");
        // Debug.Log("Ray has been sent from " + origin + " to direction " + direction);
    }

    private void ProcessRaycastHit(RaycastHit hitInfo)
    {
        Interfaces.ISunRayable sunRayableObject = hitInfo.collider.gameObject.GetComponent<Interfaces.ISunRayable>();
        if (sunRayableObject == null)
        {
            return;
        }

        sunRayableObject.ReceiveEnergy(_energyPerRay);
    }


}
