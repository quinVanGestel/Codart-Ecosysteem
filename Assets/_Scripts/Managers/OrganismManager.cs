
using UnityEngine;

public class OrganismManager : MonoBehaviour
{
    public TouchCheck touchCheck;

    public void Carrot()
    {
        touchCheck.SelectSpawnableObject(0);
    }

    public void Wolf()
    {
        touchCheck.SelectSpawnableObject(1);
    }
}
