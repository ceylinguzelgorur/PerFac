using PerFac.Data.Repositories;
using PerFac.Exceptions;
using PerFac.Models;

namespace PerFac.Services;

public class LeaveService : ILeaveService
{
    private readonly ILeaveRepository _leaveRequests;
    private readonly IUserRepository _users;

    public LeaveService(ILeaveRepository leaveRequests, IUserRepository users)
    {
        _leaveRequests = leaveRequests;
        _users = users;
    }

    public List<LeaveRequest> GetOwnRequests(User caller) =>
        _leaveRequests.GetByEmployee(FindEmployee(caller).Id);

    public LeaveBalance GetOwnBalance(User caller, int year)
    {
        Employee employee = FindEmployee(caller);
        return CalculateBalance(employee, _leaveRequests.GetByEmployee(employee.Id), year);
    }

    public void Create(User caller, LeaveKind kind, DateTime startDate, DateTime endDate, string? reason)
    {
        Employee employee = FindEmployee(caller);
        LeaveRequest request = CreateRequest(kind, employee, startDate, endDate, CleanReason(reason)); // İZ1

        EnsureValidDates(request);
        List<LeaveRequest> existing = _leaveRequests.GetByEmployee(employee.Id);
        EnsureNoOverlap(request, existing);
        EnsureEnoughQuota(request, CalculateBalance(employee, existing, request.StartDate.Year));
        EnsureDocument(request);

        _leaveRequests.Add(request);
    }

    public void Cancel(User caller, int requestId)
    {
        Employee employee = FindEmployee(caller);
        LeaveRequest? request = _leaveRequests.GetById(requestId);

        // İZ10: başkasının talebi "yok" sayılır; var olduğu bilgisi bile verilmez.
        if (request == null || request.EmployeeId != employee.Id)
            throw new BusinessRuleException("İzin talebi bulunamadı.");

        request.Cancel(); // İZ8: bekleyen değilse sınıfın kendisi hata fırlatır.
        _leaveRequests.Update(request);
    }

    public int CountPending(User caller)
    {
        AdminGuard.EnsureAdmin(_users, caller);
        return _leaveRequests.CountPending();
    }

    /// <summary>Çağıranı yeniden okur; aktif bir personel değilse (Admin dahil) işlemi durdurur.</summary>
    private Employee FindEmployee(User caller) =>
        _users.GetById(caller.Id) is Employee { IsActive: true, MustChangePassword: false } employee
            ? employee
            : throw new BusinessRuleException("Bu işlemi yalnızca personel kendi hesabıyla yapabilir.");

    // Türün seçildiği tek yer burasıdır; sonraki kurallar yalnızca LeaveRequest'i tanır.
    private static LeaveRequest CreateRequest(LeaveKind kind, Employee employee, DateTime startDate,
        DateTime endDate, string? reason) => kind switch
    {
        LeaveKind.Annual => new AnnualLeave(employee, startDate, endDate, reason),
        LeaveKind.Sick => new SickLeave(employee, startDate, endDate, reason),
        _ => throw new BusinessRuleException("Geçerli bir izin türü seçin.")
    };

    private static string? CleanReason(string? reason)
    {
        reason = reason?.Trim();
        if (reason?.Length > LeaveRequest.MaxReasonLength)
            throw new BusinessRuleException($"Açıklama en fazla {LeaveRequest.MaxReasonLength} karakter olabilir.");
        return string.IsNullOrEmpty(reason) ? null : reason;
    }

    private static void EnsureValidDates(LeaveRequest request)
    {
        if (!request.AllowsPastDates && request.StartDate < DateTime.Today) // İZ2
            throw new BusinessRuleException("Yıllık izin geçmiş bir tarih için istenemez.");

        if (request.StartDate.Year != request.EndDate.Year) // İZ3
            throw new BusinessRuleException(
                "İzin tek bir yıl içinde kalmalıdır. Yıl sonunu aşan izni iki ayrı talep olarak girin.");

        if (request.DayCount == 0) // İZ4
            throw new BusinessRuleException("Pazar günleri izinden sayılmaz; en az bir iş günü seçin.");
    }

    private static void EnsureNoOverlap(LeaveRequest request, List<LeaveRequest> existing)
    {
        LeaveRequest? other = existing.FirstOrDefault(l => l.IsOpen && l.OverlapsWith(request));
        if (other != null) // İZ5
            throw new BusinessRuleException(
                $"Bu tarihler başka bir talebinizle çakışıyor ({other.StartDate:dd.MM.yyyy} - {other.EndDate:dd.MM.yyyy}).");
    }

    private static void EnsureEnoughQuota(LeaveRequest request, LeaveBalance balance)
    {
        if (request.DeductsFromQuota && request.DayCount > balance.RemainingDays) // İZ6
            throw new BusinessRuleException(
                $"Yıllık izin hakkınız yetmiyor. {balance.Year} için kalan: {balance.RemainingDays} gün, "
                + $"istenen: {request.DayCount} gün.");
    }

    private static void EnsureDocument(LeaveRequest request)
    {
        // Evrak yükleme Adım 5'te eklenecek; o zamana kadar rapor isteyen türler kaydedilemez.
        if (request.RequiresDocument && request.Document == null) // İZ7
            throw new BusinessRuleException(
                "Hastalık izni, rapor evrakı yüklenmeden gönderilemez. Rapor yükleme henüz kullanıma açılmadı.");
    }

    /// <summary>Hak eksi o yılın bekleyen ve onaylı talepleri; haktan düşüp düşmediğine türün kendisi karar verir.</summary>
    private static LeaveBalance CalculateBalance(Employee employee, List<LeaveRequest> requests, int year)
    {
        int usedDays = requests
            .Where(l => l.IsOpen && l.DeductsFromQuota && l.StartDate.Year == year)
            .Sum(l => l.DayCount);
        return new LeaveBalance(year, employee.AnnualLeaveDays, usedDays);
    }
}
