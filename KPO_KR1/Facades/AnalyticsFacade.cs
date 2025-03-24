using KPO_KR1.Domain;
using KPO_KR1.Repositories;

namespace KPO_KR1.Facades;

public class AnalyticsFacade
{
    private readonly IRepository<Operation> _opRepository;
    private readonly CategoryFacade _categoryFacade;
        
    public AnalyticsFacade(IRepository<Operation> opRepo, CategoryFacade catFacade)
    {
        _opRepository = opRepo;
        _categoryFacade = catFacade;
    }
        
    public double CalculateIncomeExpenseDifference(DateTime startDate, DateTime endDate)
    {
        var difference = 0.0;
        foreach (var op in _opRepository.ListAll())
        {
            if (op.Date >= startDate && op.Date <= endDate)
            {
                switch (op.Type)
                {
                    case "income":
                        difference += op.Amount;
                        break;
                    case "expense":
                        difference -= op.Amount;
                        break;
                }
            }
        }
        return difference;
    }
        
    public Dictionary<string, List<Operation>> GroupOperationsByCategory()
    {
        var groups = new Dictionary<string, List<Operation>>();
        foreach (var op in _opRepository.ListAll())
        {
            var cat = _categoryFacade.GetCategory(op.CategoryId);
            var catName = cat.Name;
            if (!groups.ContainsKey(catName))
                groups[catName] = new List<Operation>();
            groups[catName].Add(op);
        }
        return groups;
    }
}