namespace DesignPatterns.Singleton;

/// <summary>
/// Singleton managing a single shared database connection instance.
/// </summary>
public sealed class DatabaseConnection
{
    private static DatabaseConnection? _instance;
    private static readonly object _syncLock = new();

    private DatabaseConnection()
    {
        Console.WriteLine("Database Connected!");
    }

    public static DatabaseConnection GetInstance()
    {
        if (_instance == null)
        {
            lock (_syncLock)
            {
                _instance ??= new DatabaseConnection();
            }
        }

        return _instance;
    }

    public void ShowMessage()
    {
        Console.WriteLine("Using Database Connection");
    }
}
