using Microsoft.EntityFrameworkCore;
using PerFac.Models;

namespace PerFac.Data.Repositories;

public class LeaveRepository : Repository<LeaveRequest>, ILeaveRepository
{
    public LeaveRepository(PerFacDbContext context) : base(context)
    {
    }

    // EF Core, LeaveKind sütununa bakıp her satırı AnnualLeave ya da SickLeave nesnesi olarak yaratır.
    public List<LeaveRequest> GetByEmployee(int employeeId) => DatabaseErrors.Run(() =>
        Context.LeaveRequests.AsNoTracking()
            .Where(l => l.EmployeeId == employeeId)
            .OrderByDescending(l => l.StartDate).ThenByDescending(l => l.Id)
            .ToList());

    public List<LeaveRequest> GetByYear(int year) => DatabaseErrors.Run(() =>
        Context.LeaveRequests.AsNoTracking()
            .Where(l => l.StartDate.Year == year)
            .ToList());

    public List<LeaveRequest> GetPending() => DatabaseErrors.Run(() =>
        Context.LeaveRequests.AsNoTracking()
            .Include(l => l.Employee)
            .Include(l => l.Document)
            .Where(l => l.Status == LeaveStatus.Pending)
            .OrderBy(l => l.CreatedAt).ThenBy(l => l.Id)
            .ToList());

    public LeaveRequest? GetByIdWithDocument(int id) => DatabaseErrors.Run(() =>
    {
        // Bellekteki eski kopyalar unutulur; talep başka bilgisayarda değişmiş olabilir.
        Context.ChangeTracker.Clear();
        return Context.LeaveRequests.Include(l => l.Document).FirstOrDefault(l => l.Id == id);
    });

    public int CountPending() => DatabaseErrors.Run(() =>
        Context.LeaveRequests.Count(l => l.Status == LeaveStatus.Pending));

    // Toplamayı MySQL yapar: LeaveRequests, Users ile birleşir (JOIN); aya ve türe göre gruplanır (GROUP BY).
    public List<MonthlyLeaveTotal> GetMonthlyTotals(int year) => DatabaseErrors.Run(() =>
        Context.LeaveRequests
            .Where(l => l.StartDate.Year == year && l.Employee!.IsActive
                        && (l.Status == LeaveStatus.Pending || l.Status == LeaveStatus.Approved))
            .GroupBy(l => new { l.StartDate.Month, l.LeaveKind })
            .Select(g => new MonthlyLeaveTotal(g.Key.Month, g.Key.LeaveKind, g.Sum(l => l.DayCount)))
            .ToList());

    // Bir kişinin iki ayrı izni olabilir; Distinct ile kişiler sayılır, talepler değil.
    public int CountColleaguesOnLeave(Employee employee, DateTime startDate, DateTime endDate) =>
        DatabaseErrors.Run(() => Context.LeaveRequests
            .Where(l => l.Status == LeaveStatus.Approved
                        && l.StartDate <= endDate && l.EndDate >= startDate
                        && l.EmployeeId != employee.Id
                        && l.Employee!.IsActive && l.Employee.DepartmentId == employee.DepartmentId)
            .Select(l => l.EmployeeId)
            .Distinct()
            .Count());
}
