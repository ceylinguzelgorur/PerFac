using PerFac.Data.Repositories;
using PerFac.Models;

namespace PerFac.Services;

public class ReportService : IReportService
{
    private const int RankingSize = 5;

    private readonly ILeaveRepository _leaveRequests;
    private readonly IUserRepository _users;
    private readonly ILeaveService _leaveService;

    public ReportService(ILeaveRepository leaveRequests, IUserRepository users, ILeaveService leaveService)
    {
        _leaveRequests = leaveRequests;
        _users = users;
        _leaveService = leaveService;
    }

    // Kullanılan gün burada yeniden hesaplanmaz; panodaki ve listedeki LeaveBalance toplanır.
    public List<DepartmentUsage> GetDepartmentUsage(User caller, int year)
    {
        AdminGuard.EnsureAdmin(_users, caller);
        return _leaveService.GetAllBalances(caller, year)
            .GroupBy(b => b.Employee.Department!.Name)
            .Select(g => new DepartmentUsage(g.Key, g.Count(),
                g.Sum(b => b.Balance.TotalDays), g.Sum(b => b.Balance.UsedDays)))
            .OrderByDescending(d => d.UsedDays).ThenBy(d => d.DepartmentName)
            .ToList();
    }

    public List<MonthlyUsage> GetMonthlyUsage(User caller, int year)
    {
        AdminGuard.EnsureAdmin(_users, caller);
        List<MonthlyLeaveTotal> totals = _leaveRequests.GetMonthlyTotals(year);
        return Enumerable.Range(1, 12)
            .Select(month => new MonthlyUsage(month,
                GetDays(totals, month, LeaveKind.Annual), GetDays(totals, month, LeaveKind.Sick)))
            .ToList();
    }

    public List<EmployeeUsage> GetMostAndLeastUsage(User caller, int year)
    {
        AdminGuard.EnsureAdmin(_users, caller);
        List<EmployeeBalance> sorted = _leaveService.GetAllBalances(caller, year)
            .OrderByDescending(b => b.Balance.UsedDays).ThenBy(b => b.Employee.FullName)
            .ToList();

        // Az personelde iki grup çakışmasın diye "en çok" grubu listenin yarısını geçmez.
        List<EmployeeBalance> most = sorted.Where(b => b.Balance.UsedDays > 0)
            .Take(Math.Min(RankingSize, (sorted.Count + 1) / 2)).ToList();
        IEnumerable<EmployeeBalance> least = sorted.Skip(most.Count).TakeLast(RankingSize);

        return most.Select(b => CreateRow("En çok", b))
            .Concat(least.Select(b => CreateRow("En az", b)))
            .ToList();
    }

    public void EnsureCanExport(User caller) => AdminGuard.EnsureAdmin(_users, caller);

    private static int GetDays(List<MonthlyLeaveTotal> totals, int month, LeaveKind kind) =>
        totals.Where(t => t.Month == month && t.Kind == kind).Sum(t => t.Days);

    private static EmployeeUsage CreateRow(string ranking, EmployeeBalance item) =>
        new(ranking, item.Employee.FullName, item.Employee.Username, item.Employee.Department!.Name,
            item.Balance.UsedDays, item.Balance.RemainingDays);
}
