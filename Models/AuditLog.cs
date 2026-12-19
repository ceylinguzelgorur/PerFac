namespace PerFac.Models;

/// <summary>
/// Denetim kaydı: kim, ne zaman, hangi işlemi, kime yaptı. Bir kez yazılır; değiştiren bir metodu yoktur.
/// </summary>
public class AuditLog
{
    public const int MaxTargetLength = 200;
    public const int MaxDescriptionLength = 300;

    // EF Core nesneyi veritabanından okurken bu kurucuyu kullanır.
    private AuditLog()
    {
    }

    public AuditLog(User user, AuditAction action, string target, string description)
    {
        UserId = user.Id;
        Action = action;
        Target = target;
        Description = description;
        OccurredAt = DateTime.Now;
    }

    public int Id { get; private set; }

    public DateTime OccurredAt { get; private set; }

    /// <summary>İşlemi yapan kullanıcı.</summary>
    public int UserId { get; private set; }

    public User? User { get; private set; }

    public AuditAction Action { get; private set; }

    /// <summary>İşlemin yapıldığı kişi.</summary>
    public string Target { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;
}
