using System;
using EntityInterfaces;
using UnityEngine;

public abstract class Plant : Entity, Interfaces.ISunRayable
{
    [RangeAttribute(0, 1)]
    [SerializeField] private float _efficiency;
    private float _energy;
    private float _ageSeconds;


    private void Update()
    {
        _ageSeconds += Time.deltaTime * TimeManager.Instance.TimeSpeed;
    }

    public void ReceiveEnergy(float energy)
    {
        Debug.Log("ReceiveEnergy called, amount: " + energy);
        float energyToAdd = energy * _efficiency;
        _energy += energyToAdd;
        Debug.Log("added " + energyToAdd + ", energy is now " + _energy);
    }

}
