/// <summary>
/// AI: Base class for photosynthetic plant entities that gain energy from sunlight.
/// </summary>
public abstract class Plant : Entity, Interfaces.ISunRayable
{
    #region Sun Absorption
    /// <summary>
    /// AI: Absorbs energy delivered by a ray from the sun.
    /// </summary>
    public void ReceiveSunRay(float energy)
    {
        // AI: Debug.Log($"{gameObject.name} absorbed {energy} sunray energy.");
        ReceiveEnergy(energy);
    }
    #endregion
}

