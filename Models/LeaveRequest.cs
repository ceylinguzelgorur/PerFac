using PerFac.Exceptions;

namespace PerFac.Models;

/// <summary>
/// Bütün izin türlerinin ortak üst sınıfı. Durumu yalnızca Approve, Reject ve Cancel değiştirir.
/// </summary>
public abstract class LeaveRequest
{
    public const int MaxReasonLength = 500;
    public const int MaxCommentLength = 500;

    private DateTime _startDate;
    private DateTime _endDate;

    protected LeaveRequest(LeaveKind leaveKind)
    {
        LeaveKind = leaveKind;
    }

    protected LeaveRequest(LeaveKind leaveKind, Employee employee, DateTime startDate,
        DateTime endDate, string? reason) : this(leaveKind)
    {
        Employee = employee;
        StartDate = startDate;
        EndDate = endDate;
        DayCount = CountDays(StartDate, EndDate);
        Reason = reason;
        CreatedAt = DateTime.Now;
    }

    public int Id { get; private set; }

    public int EmployeeId { get; private set; }

    public Employee? Employee { get; private set; }

    /// <summary>Tek tablo kalıtımında ayrıştırıcı sütun.</summary>
    public LeaveKind LeaveKind { get; private set; }

    public DateTime StartDate
    {
        get => _startDate;
        private set => _startDate = value.Date;
    }

    public DateTime EndDate
    {
        get => _endDate;
        private set
        {
            if (value.Date < StartDate)
                throw new BusinessRuleException("Bitiş tarihi başlangıç tarihinden önce olamaz."); // İZ1
            _endDate = value.Date;
        }
    }

    public int DayCount { get; private set; }

    public LeaveStatus Status { get; private set; } = LeaveStatus.Pending;

    public string? Reason { get; private set; }

    public string? AdminComment { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime? DecidedAt { get; private set; }

    public int? DecidedByAdminId { get; private set; }

    public Admin? DecidedByAdmin { get; private set; }

    /// <summary>Bu talebe bağlı rapor evrakı (en fazla bir tane).</summary>
    public Document? Document { get; private set; }

    // Çok biçimlilik: her izin türü bu sorulara kendi cevabını verir.
    public abstract bool RequiresDocument { get; }

    public abstract bool DeductsFromQuota { get; }

    /// <summary>Geçmiş bir tarih için istenebilir mi? (İZ2)</summary>
    public abstract bool AllowsPastDates { get; }

    /// <summary>Bekleyen veya onaylı talep: günleri doludur (İZ5) ve haktan sayılır (İZ6).</summary>
    public bool IsOpen => Status is LeaveStatus.Pending or LeaveStatus.Approved;

    /// <summary>İki talebin en az bir ortak günü var mı?</summary>
    public bool OverlapsWith(LeaveRequest other) =>
        StartDate <= other.EndDate && other.StartDate <= EndDate;

    /// <summary>Rapor isteyen türe raporunu bağlar (İZ7). Bir talebin en fazla bir raporu olur.</summary>
    public void AttachReport(string fileName, string storedPath)
    {
        EnsurePending();
        if (!RequiresDocument || Document != null)
            throw new BusinessRuleException("Bu izin talebine rapor eklenemez.");
        Document = new Document(Employee!, DocumentType.MedicalReport, fileName, storedPath, this);
    }

    public void Approve(Admin admin)
    {
        EnsurePending();
        // Personel, talep beklerken raporunu silebilir (E5); raporsuz kalan talep onaylanamaz.
        if (RequiresDocument && Document == null) // İZ7
            throw new BusinessRuleException("Rapor evrakı olmayan hastalık izni onaylanamaz.");
        Decide(LeaveStatus.Approved, admin, null);
    }

    public void Reject(Admin admin, string comment)
    {
        EnsurePending();
        if (string.IsNullOrWhiteSpace(comment))
            throw new BusinessRuleException("Red için gerekçe yazmak zorunludur."); // İZ9
        comment = comment.Trim();
        if (comment.Length > MaxCommentLength)
            throw new BusinessRuleException($"Red gerekçesi en fazla {MaxCommentLength} karakter olabilir.");
        Decide(LeaveStatus.Rejected, admin, comment);
    }

    public void Cancel()
    {
        EnsurePending();
        Status = LeaveStatus.Cancelled;
    }

    /// <summary>Pazar günleri hariç takvim günlerini sayar; iki uç da dahildir (İZ4).</summary>
    public static int CountDays(DateTime startDate, DateTime endDate)
    {
        int count = 0;
        int lastOffset = (endDate.Date - startDate.Date).Days;
        // Bitişten sonraki güne hiç geçilmez; 31.12.9999'un ertesi günü olmadığı için hata verirdi.
        for (int offset = 0; offset <= lastOffset; offset++)
        {
            if (startDate.AddDays(offset).DayOfWeek != DayOfWeek.Sunday)
                count++;
        }
        return count;
    }

    private void EnsurePending()
    {
        if (Status != LeaveStatus.Pending)
            throw new BusinessRuleException("Yalnızca bekleyen talep üzerinde işlem yapılabilir."); // İZ8
    }

    private void Decide(LeaveStatus status, Admin admin, string? comment)
    {
        Status = status;
        DecidedByAdminId = admin.Id;
        AdminComment = comment;
        DecidedAt = DateTime.Now;
    }
}
