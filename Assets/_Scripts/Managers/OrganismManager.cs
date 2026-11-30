
using UnityEngine;

public class OrganismManager : MonoBehaviour
{
    public TouchCheck touchCheck;

    public void Carrot()
    {
        touchCheck.SelectSpawnableObject(0);
    }

    public void Paprika()
    {
        touchCheck.SelectSpawnableObject(1);
    }

    public void Wolf()
    {
        touchCheck.SelectSpawnableObject(2);
    }
}
