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

    public T? GetById(int id) => DatabaseErrors.Run(() => _context.Set<T>().Find(id));

    public List<T> GetAll() => DatabaseErrors.Run(() => _context.Set<T>().ToList());

    public void Update(T entity) => Save(() => _context.Set<T>().Update(entity));

    private void Save(Action change)
    {
        try
        {
            DatabaseErrors.Run(() =>
            {
                change();
                _context.SaveChanges();
            });
        }
        catch
        {
            // Kaydedilemeyen değişiklik bellekte kalıp sonraki kayıtla birlikte gitmesin.
            _context.ChangeTracker.Clear();
            throw;
        }
    }
}
