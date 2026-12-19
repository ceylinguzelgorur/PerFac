using PerFac.Models;

namespace PerFac.Services;

/// <summary>Kişi kartında gösterilen bilgiler.</summary>
/// <param name="RecentRequests">İzin talepleri, en yeni üstte. GetOwn son 5 talebi, GetForAdmin hepsini verir.</param>
public record EmployeeProfile(Employee Employee, string DepartmentName, LeaveBalance Balance,
    List<LeaveRequest> RecentRequests);
