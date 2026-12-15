using EntityInterfaces;

/// <summary>
/// AI: Mixed-diet animal capable of consuming both plants and herbivores.
/// </summary>
public abstract class Omnivore : Animal, ICanEatMeat, ICanEatPlants
{
    #region Diet Rules
    /// <summary>
    /// AI: Allows consuming plants and herbivores while avoiding carnivores and other omnivores.
    /// </summary>
    protected override bool canEat(Entity candidate)
    {
        bool isPlant = candidate is Plant;
        bool isHerbivore = candidate is Herbivore;
        return isPlant || isHerbivore;
    }
    #endregion
}


