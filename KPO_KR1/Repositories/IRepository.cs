namespace KPO_KR1.Repositories;

public interface IRepository<T>
{
    void Add(T item);
    void Update(T item);
    void Delete(string id);
    T Get(string id);
    List<T> ListAll();
}