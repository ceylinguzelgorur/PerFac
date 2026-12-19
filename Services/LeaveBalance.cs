using PerFac.Models;

namespace PerFac.Services;

/// <summary>Bir yılın yıllık izin özeti. Veritabanında tutulmaz, her seferinde hesaplanır (İZ6).</summary>
/// <param name="TotalDays">O yılın toplam hakkı.</param>
/// <param name="UsedDays">Onaylı ve bekleyen yıllık izin günleri.</param>
public record LeaveBalance(int Year, int TotalDays, int UsedDays)
{
    public int RemainingDays => TotalDays - UsedDays;

    /// <summary>Hak eksi o yılın bekleyen ve onaylı talepleri; haktan düşüp düşmediğine türün kendisi karar verir.</summary>
    public static LeaveBalance Calculate(Employee employee, List<LeaveRequest> requests, int year)
    {
        int usedDays = requests
            .Where(l => l.IsOpen && l.DeductsFromQuota && l.StartDate.Year == year)
            .Sum(l => l.DayCount);
        return new LeaveBalance(year, employee.AnnualLeaveDays, usedDays);
    }
}

/// <summary>Bir personel ve o yılki izin özeti; Admin panosundaki grafik için.</summary>
public record EmployeeBalance(Employee Employee, LeaveBalance Balance);
