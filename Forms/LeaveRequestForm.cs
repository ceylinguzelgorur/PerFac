using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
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
    private readonly LabelControl _summary;

    public LeaveRequestForm(ILeaveService leaveService, User caller)
        : base("Yeni izin talebi", new Size(480, 360))
    {
        _leaveService = leaveService;
        _caller = caller;

        foreach (LeaveKind kind in Enum.GetValues<LeaveKind>())
            _kind.Properties.Items.Add(new ImageComboBoxItem(Ui.GetLeaveKindName(kind), kind));
        _kind.EditValue = LeaveKind.Annual;
        _startDate.EditValue = DateTime.Today;
        _endDate.EditValue = DateTime.Today;
        _reason.Properties.MaxLength = LeaveRequest.MaxReasonLength;

        AddField("İzin türü", _kind);
        AddField("Başlangıç tarihi", _startDate);
        AddField("Bitiş tarihi", _endDate);
        AddField("Açıklama (isteğe bağlı)", _reason);
        _summary = AddInfo(" ");
        AddButtons("Gönder", AppIcons.Send);

        FormRules.Must(Validator, _startDate, () => _startDate.EditValue is DateTime, "Başlangıç tarihini seçin.");
        FormRules.Must(Validator, _endDate, () => _endDate.EditValue is DateTime, "Bitiş tarihini seçin.");

        _startDate.EditValueChanged += (_, _) => UpdateSummary();
        _endDate.EditValueChanged += (_, _) => UpdateSummary();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        UpdateSummary();
    }

    protected override void SaveRecord() =>
        _leaveService.Create(_caller, (LeaveKind)_kind.EditValue, _startDate.DateTime, _endDate.DateTime,
            _reason.Text);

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
