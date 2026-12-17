namespace PerFac.Data.Repositories;

/// <summary>Veri erişim sözleşmesi. Servisler veritabanını değil yalnızca bu arayüzü tanır.</summary>
public interface IRepository<T> where T : class
{
    void Add(T entity);

    T? GetById(int id);

    List<T> GetAll();

    void Update(T entity);
}
