using PerFac.Models;

namespace PerFac.Services;

/// <summary>Denetim kaydı sözleşmesi.</summary>
public interface IAuditService
{
    /// <summary>
    /// Tamamlanmış bir işlemi kaydeder; diğer servisler çağırır. Parola, geçici şifre, API anahtarı,
    /// izin açıklaması ve evrakın dosya adı buraya verilmez.
    /// </summary>
    void Record(User caller, AuditAction action, User target, string description);

    /// <summary>Admin: verilen tarihlerdeki kayıtlar, en yeni üstte. İki tarih de dahildir.</summary>
    List<AuditLog> Search(User caller, DateTime fromDate, DateTime toDate, int? userId, AuditAction? action);
}
