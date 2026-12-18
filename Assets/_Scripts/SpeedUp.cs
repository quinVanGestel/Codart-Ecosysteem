using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SpeedUp : MonoBehaviour
{
    public TimeManager _timeManager;
    public float boostedSpeed = 10f;
    public float NormalSpeed = 1f;
    public bool IsPressed;

    public void Start()
    {

        if (_timeManager == null)
        {
            Debug.Log("null");
        }
    }

    public void Holding()
    {   //speeds up the time to 10 when its held
        IsPressed = true;
        _timeManager.TimeSpeed = boostedSpeed;
        Debug.Log(_timeManager.TimeSpeed);

    }

    public void Released()
    {   //puts the time back to nromal after its been released
        IsPressed = false;
        _timeManager.TimeSpeed = NormalSpeed;
        Debug.Log(_timeManager.TimeSpeed);
    }

    public void Update()
    {
        if (IsPressed)
        {
            Debug.Log(_timeManager.StartProgressTime);

        }
    }
}