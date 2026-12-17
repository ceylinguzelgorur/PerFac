using PerFac.Exceptions;

namespace PerFac.Models;

/// <summary>Yüklenen evrakın kaydı. Dosyanın kendisi diskte durur, burada yalnızca yolu saklanır.</summary>
public class Document
{
    private Document()
    {
    }

    public Document(Employee employee, DocumentType documentType, string fileName,
        string storedPath, LeaveRequest? leaveRequest = null)
    {
        if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(storedPath))
            throw new BusinessRuleException("Evrakın dosya adı ve yolu boş olamaz.");

        Employee = employee;
        DocumentType = documentType;
        FileName = fileName;
        StoredPath = storedPath;
        LeaveRequest = leaveRequest;
        UploadedAt = DateTime.Now;
    }

    public int Id { get; private set; }

    public int EmployeeId { get; private set; }

    public Employee? Employee { get; private set; }

    public DocumentType DocumentType { get; private set; }

    /// <summary>Kullanıcının gördüğü özgün dosya adı.</summary>
    public string FileName { get; private set; } = string.Empty;

    /// <summary>Diskteki rastgele adlı dosyanın yolu (E4).</summary>
    public string StoredPath { get; private set; } = string.Empty;

    public DateTime UploadedAt { get; private set; }

    public int? LeaveRequestId { get; private set; }

    public LeaveRequest? LeaveRequest { get; private set; }

    /// <summary>Onaylı iznin dayanağı olan rapor silinemez (E5). LeaveRequest'in yüklenmiş olması gerekir.</summary>
    public bool IsLinkedToApprovedLeave => LeaveRequest is { Status: LeaveStatus.Approved };
}
