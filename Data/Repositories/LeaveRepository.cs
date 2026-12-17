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

    public int CountPending() => DatabaseErrors.Run(() =>
        Context.LeaveRequests.Count(l => l.Status == LeaveStatus.Pending));
}
