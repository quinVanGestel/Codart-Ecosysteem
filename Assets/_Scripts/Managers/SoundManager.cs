using UnityEngine;
using UnityEngine.Playables;
public class SoundManager : MonoBehaviour
{
    [Header("Plant Sounds")]
    public AudioSource Plantsound;

    [Header("Carnivore Sounds")]
    public AudioSource CarnivoreSound;

    public void Placesfx(int organismIndex)
    {
        // Carrot (0) en Paprika (1)
        if (organismIndex == 0 || organismIndex == 1)
        {
            if (Plantsound != null && Plantsound.clip != null)
            {
                Plantsound.PlayOneShot(Plantsound.clip);
            }
            else
            {
                Debug.LogWarning("Plantsound is missing!");
            }
        }

        // Wolf (2)
        else if (organismIndex == 2)
        {
            if (CarnivoreSound != null && CarnivoreSound.clip != null)
            {
                CarnivoreSound.PlayOneShot(CarnivoreSound.clip);
            }
            else
            {
                Debug.LogWarning("CarnivoreSound is missing!");
            }
        }
    }
}