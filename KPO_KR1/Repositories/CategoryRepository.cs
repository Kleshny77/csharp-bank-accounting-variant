using KPO_KR1.Domain;

namespace KPO_KR1.Repositories
{
    public class CategoryRepository : IRepository<Category>
    {
        private readonly Dictionary<string, Category> _data = new Dictionary<string, Category>();
        
        public void Add(Category item)
        {
            _data[item.Id] = item;
        }
        
        public void Update(Category item)
        {
            if (_data.ContainsKey(item.Id))
                _data[item.Id] = item;
        }
        
        public void Delete(string id)
        {
            if (_data.ContainsKey(id))
                _data.Remove(id);
        }
        
        public Category Get(string id)
        {
            _data.TryGetValue(id, out var item);
            return item;
        }
        
        public List<Category> ListAll()
        {
            return _data.Values.ToList();
        }
        
        public Category FindByNameAndType(string name, string type)
        {
            return _data.Values.FirstOrDefault(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)
                                                    && c.Type.Equals(type, StringComparison.OrdinalIgnoreCase));
        }
    }
}