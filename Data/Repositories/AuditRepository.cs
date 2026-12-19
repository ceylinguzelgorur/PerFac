using Microsoft.EntityFrameworkCore;
using PerFac.Models;

namespace PerFac.Data.Repositories;

/// <summary>Ekleme işini üst sınıftan alır; dışarıya yalnızca IAuditRepository'deki iki metot açılır.</summary>
public class AuditRepository : Repository<AuditLog>, IAuditRepository
{
    public AuditRepository(PerFacDbContext context) : base(context)
    {
    }

    public List<AuditLog> Search(DateTime fromDate, DateTime toDate, int? userId, AuditAction? action) =>
        DatabaseErrors.Run(() =>
        {
            DateTime start = fromDate.Date;
            DateTime end = toDate.Date.AddDays(1); // Son günün bütün saatleri de dahil olsun.
            IQueryable<AuditLog> logs = Context.AuditLogs.AsNoTracking()
                .Include(l => l.User)
                .Where(l => l.OccurredAt >= start && l.OccurredAt < end);

            // Sorgu parça parça kurulur; veritabanına tek seferde, ToList çağrılınca gider.
            if (userId != null)
                logs = logs.Where(l => l.UserId == userId);
            if (action != null)
                logs = logs.Where(l => l.Action == action);

            return logs.OrderByDescending(l => l.OccurredAt).ThenByDescending(l => l.Id).ToList();
        });
}
