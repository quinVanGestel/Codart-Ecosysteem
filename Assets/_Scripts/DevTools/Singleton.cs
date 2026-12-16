public class Singleton<T> where T : class, new()
{
    private T instance = null;
    private readonly object padlock = new();

    public T Instance
    {
        get
        {
            lock (padlock)
            {
                instance ??= new();
                return instance;
            }
        }
    }
}
