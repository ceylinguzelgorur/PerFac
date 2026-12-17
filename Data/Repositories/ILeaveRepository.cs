using PerFac.Models;

namespace PerFac.Data.Repositories;

/// <summary>Genel depo işlemlerine izin taleplerine özel sorguları ekler.</summary>
public interface ILeaveRepository : IRepository<LeaveRequest>
{
    /// <summary>Bir personelin bütün talepleri, en yeni tarih üstte. Yalnızca okumak içindir.</summary>
    List<LeaveRequest> GetByEmployee(int employeeId);

    int CountPending();
}
