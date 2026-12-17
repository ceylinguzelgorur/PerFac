using PerFac.Models;

namespace PerFac.Services;

/// <summary>
/// Personelin izin işlemleri sözleşmesi. Her metot çağıranı (caller) alır ve yalnızca onun kendi
/// taleplerinde çalışır (İZ10); çağıran personel değilse BusinessRuleException fırlatır.
/// </summary>
public interface ILeaveService
{
    List<LeaveRequest> GetOwnRequests(User caller);

    /// <summary>Verilen yılın toplam, kullanılan ve kalan yıllık izin günleri (İZ6).</summary>
    LeaveBalance GetOwnBalance(User caller, int year);

    /// <summary>Bekleyen yeni bir talep açar; İZ1-İZ7 kurallarından biri bozulursa kayıt yapılmaz.</summary>
    void Create(User caller, LeaveKind kind, DateTime startDate, DateTime endDate, string? reason);

    /// <summary>Bekleyen talebi iptal eder (İZ8).</summary>
    void Cancel(User caller, int requestId);
}
