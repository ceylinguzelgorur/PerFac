using PerFac.Models;

namespace PerFac.Data.Repositories;

/// <summary>Genel depo işlemlerine izin taleplerine özel sorguları ekler.</summary>
public interface ILeaveRepository : IRepository<LeaveRequest>
{
    /// <summary>Bir personelin bütün talepleri, en yeni tarih üstte. Yalnızca okumak içindir.</summary>
    List<LeaveRequest> GetByEmployee(int employeeId);

    /// <summary>Bütün personelin o yıl başlayan talepleri. Yalnızca okumak içindir.</summary>
    List<LeaveRequest> GetByYear(int year);

    /// <summary>Bekleyen bütün talepler, personeli ve raporuyla birlikte; en eski talep üstte. Yalnızca okumak içindir.</summary>
    List<LeaveRequest> GetPending();

    /// <summary>Talebi raporuyla birlikte, veritabanındaki güncel haliyle okur.</summary>
    LeaveRequest? GetByIdWithDocument(int id);

    int CountPending();

    /// <summary>Aynı departmanda, verilen tarihlerde onaylı izni olan diğer aktif personelin sayısı.</summary>
    int CountColleaguesOnLeave(Employee employee, DateTime startDate, DateTime endDate);
}
