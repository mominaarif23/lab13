using DesignPatterns.Facade;
using DesignPatterns.Singleton;

namespace DesignPatterns;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Design Patterns!");

        // 1. Singleton Design Pattern
        Console.WriteLine("Example of Singleton Design Pattern!");
        DatabaseConnection db1 = DatabaseConnection.GetInstance();
        DatabaseConnection db2 = DatabaseConnection.GetInstance();

        db1.ShowMessage();
        Console.WriteLine($"Same instance: {object.ReferenceEquals(db1, db2)}");

        Console.WriteLine();

        // 2. Facade Design Pattern
        Console.WriteLine("Example of Facade Design Pattern!");
        ATMFacade atm = new();
        atm.WithdrawMoney();
    }
}
