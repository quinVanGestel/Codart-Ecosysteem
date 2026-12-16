using UnityEngine;

public class GameState : MonoBehaviour
{
    private static Singleton<GameState> _singletonBackingField;
    public static GameState Singleton
    {
        get { return _singletonBackingField.Instance; }
    }
}
