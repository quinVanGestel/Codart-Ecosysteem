using EntityInterfaces;

/// <summary>
/// AI: Plant-eating animal that searches for and grazes on plant entities.
/// </summary>
public abstract class Herbivore : Animal, ICanEatPlants
{
    #region Diet Rules
    /// <summary>
    /// AI: Restricts diet strictly to Plant entities.
    /// </summary>
    protected override bool canEat(Entity candidate)
    {
        bool isPlant = candidate is Plant;
        return isPlant;
    }
    #endregion
}


