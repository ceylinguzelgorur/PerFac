using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms;

/// <summary>Personelin yeni izin talebi penceresi.</summary>
public class LeaveRequestForm : EditForm
{
    private readonly ILeaveService _leaveService;
    private readonly User _caller;
    private readonly ImageComboBoxEdit _kind = new();
    private readonly DateEdit _startDate = new();
    private readonly DateEdit _endDate = new();
    private readonly MemoEdit _reason = new();
    private readonly ButtonEdit _report = DocumentFiles.CreatePicker();
    private readonly LayoutControlItem _reportField;
    private readonly LabelControl _summary;

    public LeaveRequestForm(ILeaveService leaveService, User caller)
        : base("Yeni izin talebi", new Size(480, 400))
    {
        _leaveService = leaveService;
        _caller = caller;

        foreach (LeaveKind kind in Enum.GetValues<LeaveKind>())
            _kind.Properties.Items.Add(new ImageComboBoxItem(Ui.GetLeaveKindName(kind), kind));
        _kind.EditValue = LeaveKind.Annual;
        _startDate.EditValue = DateTime.Today;
        _endDate.EditValue = DateTime.Today;
        _reason.Properties.MaxLength = LeaveRequest.MaxReasonLength;

        AddField("İzin türü", _kind, isRequired: true);
        AddField("Başlangıç tarihi", _startDate, isRequired: true);
        AddField("Bitiş tarihi", _endDate, isRequired: true);
        AddField("Açıklama", _reason);
        _reportField = AddField("Rapor dosyası", _report, isRequired: true);
        _summary = AddInfo(" ");
        AddButtons("Gönder", AppIcons.Send);

        Rules.Must(_startDate, () => _startDate.EditValue is DateTime, "Başlangıç tarihini seçin.");
        Rules.Must(_endDate, () => _endDate.EditValue is DateTime, "Bitiş tarihini seçin.");
        Rules.Must(_report, () => !IsReportNeeded || _report.Text.Length > 0,
            "Hastalık izni için rapor dosyası seçin.");

        _kind.EditValueChanged += (_, _) => UpdateReportField();
        _startDate.EditValueChanged += (_, _) => UpdateSummary();
        _endDate.EditValueChanged += (_, _) => UpdateSummary();
    }

    /// <summary>Yalnızca alanı göstermek içindir; kuralı serviste izin türünün kendisi koyar (İZ7).</summary>
    private bool IsReportNeeded => _kind.EditValue is LeaveKind.Sick;

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        UpdateReportField();
        UpdateSummary();
    }

    protected override void SaveRecord() =>
        _leaveService.Create(_caller, (LeaveKind)_kind.EditValue, _startDate.DateTime, _endDate.DateTime,
            _reason.Text, IsReportNeeded ? _report.Text : null);

    private void UpdateReportField()
    {
        _reportField.Visibility = IsReportNeeded ? LayoutVisibility.Always : LayoutVisibility.Never;
        Rules.Recheck(); // Yıllık izne dönülürse gizlenen rapor alanının uyarısı kalmasın.
    }

    /// <summary>Yalnızca bilgi verir; kuralların asıl kontrolü serviste yapılır.</summary>
    private void UpdateSummary()
    {
        if (_startDate.EditValue is not DateTime start || _endDate.EditValue is not DateTime end)
        {
            _summary.Text = " ";
            return;
        }

        Ui.TryRun(this, () =>
        {
            LeaveBalance balance = _leaveService.GetOwnBalance(_caller, start.Year);
            _summary.Text = $"Gün sayısı (pazar hariç): {LeaveRequest.CountDays(start, end)}\n"
                            + $"{balance.Year} kalan yıllık izin: {balance.RemainingDays} gün";
        });
    }
}
