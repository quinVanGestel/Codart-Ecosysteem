using System;
using UnityEngine;

[RequireComponent(typeof(Entity))]
public class EntityEnergy : MonoBehaviour
{
    private Entity entityReference;
    private Entity _entityReferenceBackingField;
    private Entity EntityReference
    {
        get { return _entityReferenceBackingField ??= GetComponent<Entity>(); }
    }

    private float _energyBackingFieldDontTouch;
    public float Energy
    {
        get { return _energyBackingFieldDontTouch; }
        private set { _energyBackingFieldDontTouch = value; }
    }

    [SerializeField] private float _energyLossPerSecond;

    private void Update()
    {
        LoseEnergy();
    }

    private void LoseEnergy()
    {
        float energyToLoseThisFrame = _energyLossPerSecond * Time.deltaTime;
        Energy -= energyToLoseThisFrame;
        StarveCheck();
    }

    private void StarveCheck()
    {
        if (Energy < 0f)
        {
            EntityReference.Die();
        }
    }

}
