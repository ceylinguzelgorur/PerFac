using PerFac.Models;

namespace PerFac.Services;

/// <summary>
/// İzin işlemleri sözleşmesi. Personel metotları yalnızca çağıranın (caller) kendi taleplerinde çalışır (İZ10),
/// Admin metotları yalnızca Admin'e açıktır; yetkisi olmayan çağrıda BusinessRuleException fırlatılır.
/// </summary>
public interface ILeaveService
{
    List<LeaveRequest> GetOwnRequests(User caller);

    /// <summary>Verilen yılın toplam, kullanılan ve kalan yıllık izin günleri (İZ6).</summary>
    LeaveBalance GetOwnBalance(User caller, int year);

    /// <summary>Bekleyen yeni bir talep açar; İZ1-İZ7 kurallarından biri bozulursa kayıt yapılmaz.</summary>
    /// <param name="reportPath">Rapor dosyasının yolu; yalnızca rapor isteyen türlerde kullanılır (İZ7).</param>
    void Create(User caller, LeaveKind kind, DateTime startDate, DateTime endDate, string? reason,
        string? reportPath);

    /// <summary>Bekleyen talebi iptal eder (İZ8).</summary>
    void Cancel(User caller, int requestId);

    /// <summary>Admin: bekleyen bütün talepler, personeli ve raporuyla birlikte.</summary>
    List<LeaveRequest> GetPending(User caller);

    /// <summary>Admin: bekleyen talebi onaylar (İZ8).</summary>
    void Approve(User caller, int requestId);

    /// <summary>Admin: bekleyen talebi reddeder; gerekçe zorunludur (İZ8, İZ9).</summary>
    void Reject(User caller, int requestId, string comment);

    /// <summary>Admin: aktif personelin o yılki izin özetleri; kalan günü çok olan üstte.</summary>
    List<EmployeeBalance> GetAllBalances(User caller, int year);

    /// <summary>Admin: bekleyen bütün taleplerin sayısı.</summary>
    int CountPending(User caller);
}
