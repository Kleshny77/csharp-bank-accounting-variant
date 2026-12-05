using KPO_KR1.Domain;
using KPO_KR1.Factories;
using KPO_KR1.Repositories;

namespace KPO_KR1.Facades;

public class BankAccountFacade
{
    private readonly IRepository<BankAccount> _repository;
        
    public BankAccountFacade(IRepository<BankAccount> repo)
    {
        _repository = repo;
    }
        
    public BankAccount CreateAccount(string ownerName, double initialBalance = 0.0)
    {
        var account = DomainFactory.CreateBankAccount(ownerName, initialBalance);
        _repository.Add(account);
        return account;
    }

    public List<BankAccount> ListAccounts()
    {
        return _repository.ListAll();
    }
}