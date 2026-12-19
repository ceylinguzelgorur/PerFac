using DevExpress.Utils;
using PerFac.Models;

namespace PerFac.Forms.Controls;

/// <summary>İzin listelerinin ortak üst sınıfı: ortak sütunlar, Türkçe adlar ve renkli durum yazısı.</summary>
public abstract class LeaveListControl : RecordListControl<LeaveRequest>
{
    protected void AddLeaveColumns()
    {
        AddColumn(nameof(LeaveRequest.LeaveKind), "İzin türü");
        AddColumn(nameof(LeaveRequest.StartDate), "Başlangıç");
        AddColumn(nameof(LeaveRequest.EndDate), "Bitiş");
        AddColumn(nameof(LeaveRequest.DayCount), "Gün sayısı");
        AddColumn(nameof(LeaveRequest.Status), "Durum");
        AddColumn(nameof(LeaveRequest.Reason), "Açıklama");
    }

    protected override int GetId(LeaveRequest record) => record.Id;

    protected override string? GetDisplayText(object? value) => value switch
    {
        LeaveKind kind => Ui.GetLeaveKindName(kind),
        LeaveStatus status => Ui.GetLeaveStatusName(status),
        DateTime date => date.ToString("dd.MM.yyyy"),
        _ => null
    };

    protected override void StyleCell(LeaveRequest record, object? value, AppearanceObject appearance)
    {
        if (value is LeaveStatus status)
            AppTheme.StyleBadge(appearance, AppTheme.GetStatusColor(status));
    }
}
