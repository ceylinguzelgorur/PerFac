using System.Globalization;

namespace PerFac.Services;

/// <summary>Departman raporunun bir satırı.</summary>
/// <param name="TotalDays">Departmandaki personelin toplam yıllık izin hakkı.</param>
/// <param name="UsedDays">Onaylı ve bekleyen yıllık izin günleri.</param>
public record DepartmentUsage(string DepartmentName, int EmployeeCount, int TotalDays, int UsedDays)
{
    public int RemainingDays => TotalDays - UsedDays;

    public double AverageUsedDays => Math.Round((double)UsedDays / EmployeeCount, 1);
}

/// <summary>Aylık raporun bir satırı. İzin, başladığı aya yazılır.</summary>
public record MonthlyUsage(int Month, int AnnualDays, int SickDays)
{
    public string MonthName => CultureInfo.GetCultureInfo("tr-TR").DateTimeFormat.GetMonthName(Month);

    public int TotalDays => AnnualDays + SickDays;
}

/// <summary>En çok / en az izin kullananlar raporunun bir satırı.</summary>
public record EmployeeUsage(string Ranking, string FullName, string Username, string DepartmentName,
    int UsedDays, int RemainingDays);
