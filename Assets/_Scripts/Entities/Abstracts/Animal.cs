using EntityInterfaces;
using UnityEngine;

[RequireComponent(typeof(Patrol))]
public abstract class Animal : Entity, IAmAnimal
{
    
}
