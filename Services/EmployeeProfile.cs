using PerFac.Models;

namespace PerFac.Services;

/// <summary>Kişi kartında gösterilen bilgiler.</summary>
/// <param name="RecentRequests">Son izin talepleri, en yeni açılan üstte.</param>
public record EmployeeProfile(Employee Employee, string DepartmentName, LeaveBalance Balance,
    List<LeaveRequest> RecentRequests);
