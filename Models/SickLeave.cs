namespace PerFac.Models;

/// <summary>Hastalık izni: rapor ister, yıllık haktan düşmez (İZ7).</summary>
public class SickLeave : LeaveRequest
{
    private SickLeave() : base(LeaveKind.Sick)
    {
    }

    public SickLeave(Employee employee, DateTime startDate, DateTime endDate, string? reason = null)
        : base(LeaveKind.Sick, employee, startDate, endDate, reason)
    {
    }

    public override bool RequiresDocument => true;

    public override bool DeductsFromQuota => false;

    public override bool AllowsPastDates => true;
}
