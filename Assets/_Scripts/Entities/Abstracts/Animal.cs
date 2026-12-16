using EntityInterfaces;
using UnityEngine;

[RequireComponent(typeof(EntityMovement))]
public abstract class Animal : Entity, IAmAnimal
{


}
