using PerFac.Models;

namespace PerFac.Services;

/// <summary>
/// Salt okunur izin raporları. Hepsi yalnızca Admin'e açıktır; aktif personelin onaylı ve bekleyen izinlerini sayar.
/// </summary>
public interface IReportService
{
    /// <summary>Departmanların yıllık izin kullanımı; en çok kullanan üstte.</summary>
    List<DepartmentUsage> GetDepartmentUsage(User caller, int year);

    /// <summary>Yılın on iki ayı; izin olmayan ay sıfırla gelir.</summary>
    List<MonthlyUsage> GetMonthlyUsage(User caller, int year);

    /// <summary>Yıllık iznini en çok ve en az kullanan personel. Aynı kişi iki grupta birden yer almaz.</summary>
    List<EmployeeUsage> GetMostAndLeastUsage(User caller, int year);

    /// <summary>Raporu dışa aktaramayacak kullanıcıda BusinessRuleException fırlatır.</summary>
    void EnsureCanExport(User caller);
}
