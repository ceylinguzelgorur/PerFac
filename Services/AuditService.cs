using PerFac.Data.Repositories;
using PerFac.Exceptions;
using PerFac.Models;

namespace PerFac.Services;

public class AuditService : IAuditService
{
    private readonly IAuditRepository _logs;
    private readonly IUserRepository _users;

    public AuditService(IAuditRepository logs, IUserRepository users)
    {
        _logs = logs;
        _users = users;
    }

    public void Record(User caller, AuditAction action, User target, string description)
    {
        try
        {
            _logs.Add(new AuditLog(caller, action, $"{target.FullName} ({target.Username})", description));
        }
        catch (DatabaseException)
        {
            // Asıl işlem bu noktada kaydedilmiştir. Hata verilseydi kullanıcı işlemin olmadığını sanırdı,
            // şifre sıfırlamada da yeni geçici şifre hiç gösterilemezdi.
        }
    }

    public List<AuditLog> Search(User caller, DateTime fromDate, DateTime toDate, int? userId, AuditAction? action)
    {
        AdminGuard.EnsureAdmin(_users, caller);
        if (toDate.Date < fromDate.Date)
            throw new BusinessRuleException("Bitiş tarihi başlangıç tarihinden önce olamaz.");
        return _logs.Search(fromDate, toDate, userId, action);
    }
}
