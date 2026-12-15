namespace EntityInterfaces
{
    /// <summary>
    /// AI: Marker contract implemented by all animal entities in the ecosystem.
    /// </summary>
    public interface IAmAnimal
    {
    }

    /// <summary>
    /// AI: Capability interface for animals that can hunt and consume other animals.
    /// </summary>
    public interface ICanEatMeat : IAmAnimal
    {
    }

    /// <summary>
    /// AI: Capability interface for animals that can graze on and consume plants.
    /// </summary>
    public interface ICanEatPlants : IAmAnimal
    {
    }

    /// <summary>
    /// AI: Contract for entities whose energy can be absorbed by a consuming entity.
    /// </summary>
    public interface IConsumeable
    {
        /// <summary>
        /// AI: Transfers energy to the consumer and applies any post-consumption state changes.
        /// </summary>
        void OnConsumedBy(Entity consumer);
    }
}


