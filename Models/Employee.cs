namespace PerFac.Models;

public class Employee : User
{
    public const int DefaultAnnualLeaveDays = 14;

    private Employee() : base(UserRole.Employee)
    {
    }

    public Employee(string username, string passwordHash, string firstName, string lastName,
        string email, Department department, DateTime hireDate)
        : base(UserRole.Employee, username, passwordHash, firstName, lastName, email, department, hireDate)
    {
    }

    /// <summary>Yıllık izin hakkı. Kalan hak burada tutulmaz, her seferinde hesaplanır (İZ6).</summary>
    public int AnnualLeaveDays { get; private set; } = DefaultAnnualLeaveDays;

    public List<LeaveRequest> LeaveRequests { get; private set; } = new();

    public List<Document> Documents { get; private set; } = new();
}
