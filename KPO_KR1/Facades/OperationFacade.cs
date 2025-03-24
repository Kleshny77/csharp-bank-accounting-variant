using KPO_KR1.Domain;
using KPO_KR1.Factories;
using KPO_KR1.Repositories;

namespace KPO_KR1.Facades;

public class OperationFacade
{
    private readonly IRepository<Operation> _opRepository;
    private readonly IRepository<BankAccount> _accountRepository;
    private readonly CategoryFacade _categoryFacade;
        
    public OperationFacade(IRepository<Operation> opRepo, IRepository<BankAccount> accountRepo, CategoryFacade catFacade)
    {
        _opRepository = opRepo;
        _accountRepository = accountRepo;
        _categoryFacade = catFacade;
    }
        
    public void CreateTransfer(string senderName, string receiverName, double amount)
    {
        var bankAccountRepo = _accountRepository as BankAccountRepository;
        if (bankAccountRepo == null)
            throw new Exception("Невозможно привести репозиторий к BankAccountRepository.");
            
        var sender = bankAccountRepo.FindByName(senderName);
        var receiver = bankAccountRepo.FindByName(receiverName);
            
        if (sender == null)
            throw new Exception("Счет отправителя не найден.");
        if (receiver == null)
            throw new Exception("Счет получателя не найден.");
        if (sender.Id == receiver.Id)
            throw new Exception("Отправитель и получатель должны быть разными.");
        if (sender.Balance < amount)
            throw new Exception("Недостаточно средств для перевода.");
            
        var expenseCategory = _categoryFacade.GetCategoryByNameAndType("Перевод", "expense");
        var incomeCategory = _categoryFacade.GetCategoryByNameAndType("Перевод", "income");
        if(expenseCategory == null || incomeCategory == null)
            throw new Exception("Для перевода должны быть созданы системные категории 'Перевод' с типами 'expense' и 'income'.");
            
        var expense = DomainFactory.CreateOperation("expense", sender.Id, amount, DateTime.Now, expenseCategory.Id, "Перевод средств");
        _opRepository.Add(expense);
        sender.Balance -= amount;
        _accountRepository.Update(sender);
            
        var income = DomainFactory.CreateOperation("income", receiver.Id, amount, DateTime.Now, incomeCategory.Id, "Получение перевода");
        _opRepository.Add(income);
        receiver.Balance += amount;
        _accountRepository.Update(receiver);
            
        Console.WriteLine("Перевод успешно выполнен.");
    }
        
    public List<Operation> ListOperations()
    {
        return _opRepository.ListAll();
    }
}