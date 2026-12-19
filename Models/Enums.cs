namespace PerFac.Models;

public enum UserRole
{
    Admin,
    Employee
}

public enum LeaveKind
{
    Annual,
    Sick
}

public enum LeaveStatus
{
    Pending,
    Approved,
    Rejected,
    Cancelled
}

/// <summary>Evrak türleri (kural E1): Kimlik, İkametgah, Diploma, Rapor.</summary>
public enum DocumentType
{
    Identity,
    Residence,
    Diploma,
    MedicalReport
}

/// <summary>Denetim kaydına yazılan işlem türleri.</summary>
public enum AuditAction
{
    LeaveApproved,
    LeaveRejected,
    DocumentUploaded,
    DocumentDeleted,
    UserCreated,
    UserDeactivated,
    PasswordReset
}
