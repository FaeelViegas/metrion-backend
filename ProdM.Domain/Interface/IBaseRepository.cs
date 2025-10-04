namespace ProdM.Domain.Interface;

public interface IBaseRepository<T> where T : class
{
    public Task<List<T>> Get(int accountId);

    public Task<T> GetById(int accountId, int id);

    public Task<List<T>> GetRecords(int accountId, string fieldSearch, string text);

    public Task<T> Post(int accountId, int userId, T obj);

    public Task<T> Put(int accountId, int userId, T obj);

    public Task<int> Delete(int accountId, int id);
}