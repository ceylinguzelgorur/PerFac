using PerFac.Models;

namespace PerFac.Data.Repositories;

/// <summary>
/// Denetim kayıtlarının deposu. IRepository'den türemez; böylece Update gibi kaydı değiştiren bir metodu olmaz.
/// </summary>
public interface IAuditRepository
{
    void Add(AuditLog log);

    /// <summary>İki gün dahil bu aralıktaki kayıtlar, yapan kullanıcıyla birlikte; en yeni üstte.</summary>
    /// <param name="userId">Yalnızca bu kullanıcının işlemleri; null ise hepsi.</param>
    /// <param name="action">Yalnızca bu tür işlemler; null ise hepsi.</param>
    List<AuditLog> Search(DateTime fromDate, DateTime toDate, int? userId, AuditAction? action);
}
