using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace PerFac.Data.Repositories;

/// <summary>Generic depo: aynı kod User, Department, LeaveRequest ve Document için çalışır.</summary>
public class Repository<T> : IRepository<T> where T : class
{
    public Repository(PerFacDbContext context)
    {
        Context = context;
    }

    /// <summary>Özel sorgu yazan alt sınıflar da kullanabilsin diye protected.</summary>
    protected PerFacDbContext Context { get; }

    public void Add(T entity) => Save(() => Context.Set<T>().Add(entity));

    public T? GetById(int id) => DatabaseErrors.Run(() =>
    {
        T? entity = Context.Set<T>().Find(id);
        // Find bellekteki eski kopyayı verebilir; kayıt başka bir bilgisayarda değişmiş olabilir.
        if (entity != null)
            Context.Entry(entity).Reload();
        return entity;
    });

    public List<T> GetAll() => DatabaseErrors.Run(() => Context.Set<T>().ToList());

    public void Update(T entity) => Save(() =>
    {
        // Takip edilen kayıtta EF Core yalnızca değişen sütunları yazar; diğerlerinin üzerine yazılmaz.
        EntityEntry<T> entry = Context.Entry(entity);
        if (entry.State == EntityState.Detached)
            entry.State = EntityState.Modified;
    });

    /// <summary>Değişikliği uygular ve kaydeder; hata olursa yarım kalan değişikliği unutur.</summary>
    protected void Save(Action change)
    {
        try
        {
            DatabaseErrors.Run(() =>
            {
                change();
                Context.SaveChanges();
            });
        }
        catch
        {
            // Kaydedilemeyen değişiklik bellekte kalıp sonraki kayıtla birlikte gitmesin.
            Context.ChangeTracker.Clear();
            throw;
        }
    }
}
