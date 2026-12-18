using DesignPatterns.Facade.Subsystems;

namespace DesignPatterns.Facade;

/// <summary>
/// Facade coordinating Account, Bank, and ATM subsystems behind a single method.
/// </summary>
public class ATMFacade
{
    private readonly Account _account = new();
    private readonly Bank _bank = new();
    private readonly ATM _atm = new();

    public void WithdrawMoney()
    {
        _account.VerifyAccount();
        _bank.CheckBalance();
        _atm.DispenseCash();
    }
}
