using PerFac.Data.Repositories;
using PerFac.Exceptions;
using PerFac.Models;

namespace PerFac.Services;

public class LeaveService : ILeaveService
{
    private readonly ILeaveRepository _leaveRequests;
    private readonly IUserRepository _users;
    private readonly IDocumentStorage _storage;
    private readonly IAuditService _audit;

    public LeaveService(ILeaveRepository leaveRequests, IUserRepository users, IDocumentStorage storage,
        IAuditService audit)
    {
        _leaveRequests = leaveRequests;
        _users = users;
        _storage = storage;
        _audit = audit;
    }

    public List<LeaveRequest> GetOwnRequests(User caller) =>
        _leaveRequests.GetByEmployee(EmployeeGuard.FindEmployee(_users, caller).Id);

    public LeaveBalance GetOwnBalance(User caller, int year)
    {
        Employee employee = EmployeeGuard.FindEmployee(_users, caller);
        return LeaveBalance.Calculate(employee, _leaveRequests.GetByEmployee(employee.Id), year);
    }

    public void Create(User caller, LeaveKind kind, DateTime startDate, DateTime endDate, string? reason,
        string? reportPath)
    {
        Employee employee = EmployeeGuard.FindEmployee(_users, caller);
        LeaveRequest request = CreateRequest(kind, employee, startDate, endDate, CleanReason(reason)); // İZ1

        EnsureValidDates(request);
        List<LeaveRequest> existing = _leaveRequests.GetByEmployee(employee.Id);
        EnsureNoOverlap(request, existing);
        EnsureEnoughQuota(request, LeaveBalance.Calculate(employee, existing, request.StartDate.Year));

        if (request.RequiresDocument)
            AddWithReport(caller, employee, request, reportPath);
        else
            _leaveRequests.Add(request);
    }

    public void Cancel(User caller, int requestId)
    {
        Employee employee = EmployeeGuard.FindEmployee(_users, caller);
        LeaveRequest? request = _leaveRequests.GetById(requestId);

        // İZ10: başkasının talebi "yok" sayılır; var olduğu bilgisi bile verilmez.
        if (request == null || request.EmployeeId != employee.Id)
            throw new BusinessRuleException("İzin talebi bulunamadı.");

        request.Cancel(); // İZ8: bekleyen değilse sınıfın kendisi hata fırlatır.
        _leaveRequests.Update(request);
    }

    public List<LeaveRequest> GetPending(User caller)
    {
        AdminGuard.EnsureAdmin(_users, caller);
        return _leaveRequests.GetPending();
    }

    public void Approve(User caller, int requestId) =>
        Decide(caller, requestId, (request, admin) => request.Approve(admin),
            AuditAction.LeaveApproved, "onaylandı");

    public void Reject(User caller, int requestId, string comment) =>
        Decide(caller, requestId, (request, admin) => request.Reject(admin, comment),
            AuditAction.LeaveRejected, "reddedildi");

    public List<EmployeeBalance> GetAllBalances(User caller, int year)
    {
        AdminGuard.EnsureAdmin(_users, caller);

        // Talepler tek sorguda okunur ve kişiye göre ayrılır; kalan günü İZ6'nın ortak hesabı bulur.
        ILookup<int, LeaveRequest> requests = _leaveRequests.GetByYear(year).ToLookup(l => l.EmployeeId);
        return _users.GetAllWithDepartment()
            .OfType<Employee>()
            .Where(e => e.IsActive)
            .Select(e => new EmployeeBalance(e, LeaveBalance.Calculate(e, requests[e.Id].ToList(), year)))
            .OrderByDescending(b => b.Balance.RemainingDays)
            .ToList();
    }

    public int CountPending(User caller)
    {
        AdminGuard.EnsureAdmin(_users, caller);
        return _leaveRequests.CountPending();
    }

    /// <summary>
    /// Onay ve reddin ortak adımları: yetki, talebi bulma, karar, kaydetme.
    /// Kotaya dokunulmaz; kalan hak taleplerin durumundan hesaplanır (İZ6).
    /// </summary>
    private void Decide(User caller, int requestId, Action<LeaveRequest, Admin> decision,
        AuditAction action, string result)
    {
        Admin admin = AdminGuard.EnsureAdmin(_users, caller);
        LeaveRequest request = _leaveRequests.GetByIdWithDocument(requestId)
                               ?? throw new BusinessRuleException("İzin talebi bulunamadı.");
        // Kişi karardan önce okunur; sonradan okunsaydı bir hata, kaydedilmiş kararı olmamış gösterirdi.
        User employee = _users.GetById(request.EmployeeId)
                        ?? throw new BusinessRuleException("Personel bulunamadı.");

        decision(request, admin); // İZ8, İZ9: kuralları LeaveRequest'in kendisi kontrol eder.
        _leaveRequests.Update(request);

        // İzin türü, personelin açıklaması ve red gerekçesi sağlık bilgisi içerebilir; kayda yazılmaz.
        _audit.Record(caller, action, employee,
            $"{request.StartDate:dd.MM.yyyy} - {request.EndDate:dd.MM.yyyy} tarihli izin talebi {result}.");
    }

    /// <summary>İZ7: önce rapor dosyası saklanır, sonra talep ve rapor kaydı birlikte yazılır.</summary>
    private void AddWithReport(User caller, Employee employee, LeaveRequest request, string? reportPath)
    {
        if (string.IsNullOrWhiteSpace(reportPath))
            throw new BusinessRuleException("Hastalık izni rapor dosyası eklenmeden gönderilemez.");

        DocumentFile report = DocumentFile.ReadFrom(reportPath); // E2
        _storage.SaveWith(report, storedName =>
        {
            request.AttachReport(report.FileName, storedName);
            _leaveRequests.Add(request);
        });
        _audit.Record(caller, AuditAction.DocumentUploaded, employee,
            $"{DocumentTypes.GetName(DocumentType.MedicalReport)} evrakı yüklendi.");
    }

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
}
