namespace DesignPatterns.Facade.Subsystems;

/// <summary>
/// Subsystem 3: ATM cash dispenser component.
/// </summary>
public class ATM
{
    public void DispenseCash()
    {
        Console.WriteLine("Cash dispensed.");
    }
}
