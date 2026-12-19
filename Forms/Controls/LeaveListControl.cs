using DevExpress.Utils;
using PerFac.Models;

namespace PerFac.Forms.Controls;

/// <summary>İzin listelerinin ortak üst sınıfı: ortak sütunlar, Türkçe adlar ve renkli durum hücresi.</summary>
public abstract class LeaveListControl : RecordListControl<LeaveRequest>
{
    protected void AddLeaveColumns()
    {
        AddColumn(nameof(LeaveRequest.LeaveKind), "İzin türü", 95);
        AddColumn(nameof(LeaveRequest.StartDate), "Başlangıç", 90);
        AddColumn(nameof(LeaveRequest.EndDate), "Bitiş", 90);
        AddColumn(nameof(LeaveRequest.DayCount), "Gün", 50).AppearanceCell.TextOptions.HAlignment =
            HorzAlignment.Center;
        AddLeaveStatusRules(AddColumn(nameof(LeaveRequest.Status), "Durum", 100));
        AddColumn(nameof(LeaveRequest.Reason), "Açıklama", 170);
    }

    protected override int GetId(LeaveRequest record) => record.Id;

    protected override string? GetDisplayText(object? value) => value switch
    {
        LeaveKind kind => Ui.GetLeaveKindName(kind),
        LeaveStatus status => Ui.GetLeaveStatusName(status),
        DateTime date => date.ToString("dd.MM.yyyy"),
        _ => null
    };
}
