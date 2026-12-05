using KPO_KR1.Facades;
using KPO_KR1.Repositories;

namespace KPO_KR1.DI;

public class DIContainer
{
    private BankAccountRepository BankAccountRepo { get; }
    private CategoryRepository CategoryRepo { get; }
    private OperationRepository OperationRepo { get; }
        
    public BankAccountFacade BankAccountFacade { get; private set; }
    public CategoryFacade CategoryFacade { get; }
    public OperationFacade OperationFacade { get; private set; }
    public AnalyticsFacade AnalyticsFacade { get; private set; }
        
    public DIContainer()
    {
        BankAccountRepo = new BankAccountRepository();
        CategoryRepo = new CategoryRepository();
        OperationRepo = new OperationRepository();
            
        BankAccountFacade = new BankAccountFacade(BankAccountRepo);
        CategoryFacade = new CategoryFacade(CategoryRepo);
        OperationFacade = new OperationFacade(OperationRepo, BankAccountRepo, CategoryFacade);
        AnalyticsFacade = new AnalyticsFacade(OperationRepo, CategoryFacade);
    }
}