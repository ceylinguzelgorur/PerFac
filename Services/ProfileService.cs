using PerFac.Data.Repositories;
using PerFac.Models;

namespace PerFac.Services;

public class ProfileService : IProfileService
{
    private const int RecentRequestCount = 5;

    private readonly IUserRepository _users;
    private readonly IDepartmentRepository _departments;
    private readonly ILeaveRepository _leaveRequests;

    public ProfileService(IUserRepository users, IDepartmentRepository departments, ILeaveRepository leaveRequests)
    {
        _users = users;
        _departments = departments;
        _leaveRequests = leaveRequests;
    }

    public EmployeeProfile GetOwn(User caller)
    {
        Employee employee = EmployeeGuard.FindEmployee(_users, caller);
        List<LeaveRequest> requests = _leaveRequests.GetByEmployee(employee.Id);

        return new EmployeeProfile(
            employee,
            _departments.GetById(employee.DepartmentId)?.Name ?? string.Empty,
            LeaveBalance.Calculate(employee, requests, DateTime.Today.Year),
            requests.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id)
                .Take(RecentRequestCount).ToList());
    }
}
