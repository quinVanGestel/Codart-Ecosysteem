using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SpeedUp : MonoBehaviour
{
    [SerializeField] private TimeManager TimeManager;
    public float boostedSpeed = 10f;
    public bool isPressed;
    private float normalSpeed = 1f;

    public void Start()
    {
        if (TimeManager == null )
        {
            Debug.Log("null");
        }
    }

    public void Holding()
    {   //speeds up the time to 10 when its held
        isPressed = true;
        TimeManager.TimeSpeed = boostedSpeed;
        Debug.Log(TimeManager.TimeSpeed);
        
    }
    
    public void Released()
    {   //puts the time back to nromal after its been released
        isPressed = false; 
        TimeManager.TimeSpeed = normalSpeed;
        Debug.Log(TimeManager.TimeSpeed);
    }

    public void Update()
    {
        if (isPressed)
        {
            Debug.Log(TimeManager.currentTimer);

        }
    }
}
