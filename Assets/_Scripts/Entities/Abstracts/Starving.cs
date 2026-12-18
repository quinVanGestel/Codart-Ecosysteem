using UnityEngine;

public class Starving : MonoBehaviour
{
    public float hungerLevel; // Hunger level of the entity
    public float hungerDecreaseRate = 1f; // Rate at which hunger decreases over time
    public string AnimalType = ""; // Hunger status of the entity

    void Start()
    {
        if (AnimalType == "Chicken" || AnimalType == "Bunny")
        {
            hungerLevel = Random.Range(30f, 50f);
            hungerDecreaseRate = 1f;
        }
        if (AnimalType == "Cow")
        {
            hungerLevel = 60f;
            hungerDecreaseRate = 1f;
        }
        else if (AnimalType == "Carnivore")
        {
            hungerLevel = Random.Range(50f, 60f);
            hungerDecreaseRate = 2f;
        }
        else if (AnimalType == "Plants")
        {
            hungerLevel = 80f;
            hungerDecreaseRate = 2f;
        }
        else  {
            Debug.LogWarning("the string is not added to this object");
        }
    }
  
    void Update()
    {
        hungerLevel -= hungerDecreaseRate * Time.deltaTime;
        hungerLevel = Mathf.Clamp(hungerLevel, 0f, 100f);

        if (hungerLevel <= 0f)
        {
            Destroy(gameObject);
        }
    }

    public void IncreaseHunger(float amount)
    {
        hungerLevel += amount;
        hungerLevel = Mathf.Clamp(hungerLevel, 0f, 100f);
    }
}
