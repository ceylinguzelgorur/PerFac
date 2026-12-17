using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using PerFac.Exceptions;

namespace PerFac.Data.Repositories;

/// <summary>Generic depo: aynı kod User, Department, LeaveRequest ve Document için çalışır.</summary>
public class Repository<T> : IRepository<T> where T : class
{
    private readonly PerFacDbContext _context;

    public Repository(PerFacDbContext context)
    {
        _context = context;
    }

    public void Add(T entity) => Save(() => _context.Set<T>().Add(entity));

    public T? GetById(int id) => Execute(() => _context.Set<T>().Find(id));

    public List<T> GetAll() => Execute(() => _context.Set<T>().ToList());

    public void Update(T entity) => Save(() => _context.Set<T>().Update(entity));

    private void Save(Action change)
    {
        try
        {
            Execute(() =>
            {
                change();
                return _context.SaveChanges();
            });
        }
        catch
        {
            // Kaydedilemeyen değişiklik bellekte kalıp sonraki kayıtla birlikte gitmesin.
            _context.ChangeTracker.Clear();
            throw;
        }
    }

    /// <summary>Veritabanı hatalarını üst katmanların tanıdığı DatabaseException'a çevirir (H2).</summary>
    private static TResult Execute<TResult>(Func<TResult> operation)
    {
        try
        {
            return operation();
        }
        // EF Core bağlantı hatasını bazen InvalidOperationException içine sarar.
        catch (Exception ex) when (ex is DbException or DbUpdateException
                                   || ex is InvalidOperationException && ex.InnerException is DbException)
        {
            throw DatabaseErrors.Translate(ex);
        }
    }
}
