using System;
using EntityInterfaces;
using UnityEngine;

public abstract class Plant : Entity, Interfaces.ISunRayable
{

    public void ReceiveSunRay(float energy)
    {
        ReceiveEnergy(energy);
    }

}
