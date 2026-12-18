using PerFac.Data.Repositories;
using PerFac.Exceptions;
using PerFac.Models;
using PerFac.Services.Ai;

namespace PerFac.Services;

/// <summary>Yetkiyi kontrol eder, asistana verilecek en az bilgiyi hazırlar ve asistanı çağırır.</summary>
public class LeaveSummaryService : ILeaveSummaryService
{
    private readonly ILeaveRepository _leaveRequests;
    private readonly IUserRepository _users;
    private readonly IAiAssistant _assistant;

    public LeaveSummaryService(ILeaveRepository leaveRequests, IUserRepository users, IAiAssistant assistant)
    {
        _leaveRequests = leaveRequests;
        _users = users;
        _assistant = assistant;
    }

    // Veritabanı işi ilk await'ten önce biter; cevap beklenirken DbContext kullanılmaz.
    public async Task<AiSummary> SummarizeAsync(User caller, int requestId, CancellationToken cancellationToken)
    {
        AdminGuard.EnsureAdmin(_users, caller);
        LeaveFacts facts = CollectFacts(requestId);
        return await _assistant.SummarizeAsync(facts, cancellationToken);
    }

    private LeaveFacts CollectFacts(int requestId)
    {
        LeaveRequest? request = _leaveRequests.GetById(requestId);
        if (request == null || _users.GetById(request.EmployeeId) is not Employee employee)
            throw new BusinessRuleException("İzin talebi bulunamadı.");
        if (request.Status != LeaveStatus.Pending)
            throw new BusinessRuleException("Bu talep artık beklemiyor. Listeyi yenilemek için ekranı yeniden açın.");

        LeaveBalance balance = LeaveBalance.Calculate(
            employee, _leaveRequests.GetByEmployee(employee.Id), request.StartDate.Year);
        int colleaguesOnLeave = _leaveRequests.CountColleaguesOnLeave(employee, request.StartDate, request.EndDate);

        // Hastalık izninin açıklaması sağlık bilgisi içerebilir; asistana hiç verilmez.
        string? reason = request.LeaveKind == LeaveKind.Sick || request.Reason == null
            ? null
            : PersonalDataMask.Apply(request.Reason, employee);

        return new LeaveFacts(request.LeaveKind, request.DeductsFromQuota, request.StartDate, request.EndDate,
            request.DayCount, balance.RemainingDays, colleaguesOnLeave, reason);
    }
}
