namespace PerFac.Models;

/// <summary>Yıllık izin: rapor istemez, 14 günlük haktan düşer.</summary>
public class AnnualLeave : LeaveRequest
{
    private AnnualLeave() : base(LeaveKind.Annual)
    {
    }

    public AnnualLeave(Employee employee, DateTime startDate, DateTime endDate, string? reason = null)
        : base(LeaveKind.Annual, employee, startDate, endDate, reason)
    {
    }

    public override bool RequiresDocument => false;

    public override bool DeductsFromQuota => true;

    public override bool AllowsPastDates => false;
}
