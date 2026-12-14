
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [Header("Plant Sounds")]
    public AudioSource Plantsound;

    [Header("Eating Sounds")]
    public AudioSource EatSound;

    public void Placesfx(int organismIndex)
    {
        if (organismIndex >= 0)
        {
            if (Plantsound != null && Plantsound.clip != null)
                Plantsound.PlayOneShot(Plantsound.clip);
        }
    }

    public void EatAnimals()
    {
        if (EatSound != null && EatSound.clip != null)
        {
            EatSound.PlayOneShot(EatSound.clip);
        }
        else
        {
            Debug.LogWarning("EatSound is missing!");
        }
    }
}
