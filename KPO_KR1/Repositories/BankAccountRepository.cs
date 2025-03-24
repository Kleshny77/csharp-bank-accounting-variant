using KPO_KR1.Domain;

namespace KPO_KR1.Repositories;

public class BankAccountRepository : IRepository<BankAccount>
{
    private readonly Dictionary<string, BankAccount> _data = new();
        
    public void Add(BankAccount item)
    {
        _data[item.Id] = item;
    }
        
    public void Update(BankAccount item)
    {
        if (_data.ContainsKey(item.Id))
            _data[item.Id] = item;
    }
        
    public void Delete(string id)
    {
        if (_data.ContainsKey(id))
            _data.Remove(id);
    }
        
    public BankAccount Get(string id)
    {
        _data.TryGetValue(id, out var item);
        return item;
    }
        
    public List<BankAccount> ListAll()
    {
        return _data.Values.ToList();
    }
        
    public BankAccount FindByName(string ownerName)
    {
        return _data.Values.FirstOrDefault(acc => acc.Name.Equals(ownerName, StringComparison.OrdinalIgnoreCase));
    }
}