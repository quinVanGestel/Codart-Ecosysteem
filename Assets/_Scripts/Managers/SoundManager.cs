using UnityEngine;

public interface IPlayShortSound
{
    void PlayPop();
}

public class SoundManager : MonoBehaviour, IPlayShortSound
{
    public AudioSource Placesound;

    public void PlayPop()
    {
        if (Placesound == null || Placesound.clip == null)
        {
            Debug.LogWarning("Pop AudioSource or clip is missing!");
            return;
        }

        Placesound.PlayOneShot(Placesound.clip);
    }
}