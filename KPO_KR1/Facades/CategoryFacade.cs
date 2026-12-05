using KPO_KR1.Domain;
using KPO_KR1.Factories;
using KPO_KR1.Repositories;

namespace KPO_KR1.Facades;

public class CategoryFacade
{
    private readonly CategoryRepository _repository;
        
    public CategoryFacade(CategoryRepository repo)
    {
        _repository = repo;
    }
        
    public Category CreateCategory(string type, string name)
    {
        var category = DomainFactory.CreateCategory(type, name);
        _repository.Add(category);
        return category;
    }

    public List<Category> ListCategories()
    {
        return _repository.ListAll();
    }
        
    public Category GetCategory(string categoryId)
    {
        return _repository.Get(categoryId);
    }
        
    public Category GetCategoryByNameAndType(string name, string type)
    {
        return _repository.FindByNameAndType(name, type);
    }
}