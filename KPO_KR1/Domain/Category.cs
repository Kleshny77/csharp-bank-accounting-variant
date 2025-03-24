namespace KPO_KR1.Domain;

public class Category
{
    public string Id { get; }
    public string Name { get; }
    public string Type { get; }
        
    public Category(string id, string name, string type)
    {
        Id = id;
        Name = name;
        Type = type.ToLower();
    }
        
    public override string ToString()
    {
        return $"[Category] Id: {Id}, Name: {Name}, Type: {Type}";
    }
}