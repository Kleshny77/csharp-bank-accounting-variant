using KPO_KR1.Facades;

namespace KPO_KR1.Commands;

public class CreateAccountCommand : ICommand
{
    private readonly BankAccountFacade _facade;
    private readonly string _ownerName;
    private readonly double _initialBalance;
        
    public CreateAccountCommand(BankAccountFacade facade, string ownerName, double initialBalance)
    {
        _facade = facade;
        _ownerName = ownerName;
        _initialBalance = initialBalance;
    }
        
    public object Execute()
    {
        var account = _facade.CreateAccount(_ownerName, _initialBalance);
        Console.WriteLine("Счет создан: " + account);
        return account;
    }
}