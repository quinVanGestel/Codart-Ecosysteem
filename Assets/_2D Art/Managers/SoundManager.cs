
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [Header("Plant Sounds")]
    public AudioSource Plantsound;

    [Header("Eating Sounds")]
    public AudioSource EatSound;


    [Header("Quiz Sounds")]
    public AudioSource CorrectSound;
    public AudioSource IncorrectSound;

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

    public void PlayCorrectSound()
    {
        if (CorrectSound != null && CorrectSound.clip != null)
        {
            CorrectSound.PlayOneShot(CorrectSound.clip);
        }
        else
        {
            Debug.LogWarning("CorrectSound is missing!");
        }
    }

    public void PlayIncorrectSound()
    {
        if (IncorrectSound != null && IncorrectSound.clip != null)
        {
            IncorrectSound.PlayOneShot(IncorrectSound.clip);
        }
        else
        {
            Debug.LogWarning("IncorrectSound is missing!");
        }
    }
}