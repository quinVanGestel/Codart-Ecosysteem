using EntityInterfaces;

/// <summary>
/// AI: Meat-eating animal that hunts non-carnivore animals (herbivores and omnivores).
/// </summary>
public abstract class Carnivore : Animal, ICanEatMeat
{
    #region Diet Rules
    /// <summary>
    /// AI: Allows hunting any animal except other carnivores so predators do not cannibalize each other.
    /// </summary>
    protected override bool canEat(Entity candidate)
    {
        bool isEdiblePrey = candidate is Animal && candidate is not Carnivore;
        return isEdiblePrey;
    }
    #endregion
}


