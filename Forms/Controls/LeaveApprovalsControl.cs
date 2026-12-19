using DevExpress.XtraEditors;
using PerFac.Models;
using PerFac.Services;
using PerFac.Services.Ai;

namespace PerFac.Forms.Controls;

/// <summary>Admin'in onay ekranı. Yalnızca bekleyen talepler görünür; karar verilen talep listeden çıkar.</summary>
public class LeaveApprovalsControl : LeaveListControl
{
    private readonly ILeaveService _leaveService;
    private readonly IDocumentService _documentService;
    private readonly ILeaveSummaryService _summaryService;
    private readonly User _caller;
    private readonly SimpleButton _approveButton;
    private readonly SimpleButton _rejectButton;
    private readonly SimpleButton _openReportButton;
    private readonly SimpleButton _summaryButton;
    private readonly AiSummaryPanel _summaryPanel = new();

    // Öneri istenen talep ve o isteği durduracak nesne; istek yoksa null.
    private int? _summarizedId;
    private CancellationTokenSource? _summaryRequest;

    public LeaveApprovalsControl(ILeaveService leaveService, IDocumentService documentService,
        ILeaveSummaryService summaryService, User caller)
    {
        _leaveService = leaveService;
        _documentService = documentService;
        _summaryService = summaryService;
        _caller = caller;

        AddAvatarColumn(r => r.Employee);
        AddWrappingColumn($"{nameof(LeaveRequest.Employee)}.{nameof(Employee.FullName)}", "Personel", 175);
        AddLeaveColumns();
        AddColumn($"{nameof(LeaveRequest.Document)}.{nameof(Document.FileName)}", "Rapor", 100);

        _approveButton = AddButton("Onayla", AppIcons.Activate, ApproveSelected, isPrimary: true);
        _rejectButton = AddButton("Reddet", AppIcons.Deactivate, RejectSelected);
        _openReportButton = AddButton("Raporu aç", AppIcons.Open, OpenSelectedReport, width: 120);
        _summaryButton = AddButton("AI özeti", AppIcons.Ai, SummarizeSelected);
        Controls.Add(_summaryPanel);
    }

    protected override List<LeaveRequest> LoadRecords() => _leaveService.GetPending(_caller);

    protected override void UpdateButtons()
    {
        _approveButton.Enabled = SelectedRecord != null;
        _rejectButton.Enabled = SelectedRecord != null;
        _openReportButton.Enabled = SelectedRecord?.Document != null;

        // Başka bir talebe geçilince eski öneri yanlış talebin altında kalmasın.
        if (SelectedRecord?.Id != _summarizedId)
            ResetSummary();
        _summaryButton.Enabled = SelectedRecord != null && _summaryRequest == null;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _summaryRequest?.Cancel();
            _summaryRequest = null;
        }
        base.Dispose(disposing);
    }

    private void ApproveSelected()
    {
        if (SelectedRecord is { } request)
        {
            ConfirmAndRun(
                $"{request.Employee?.FullName} için {Ui.DescribeDates(request)} tarihli izin onaylansın mı?",
                () => _leaveService.Approve(_caller, request.Id));
        }
    }

    private void RejectSelected()
    {
        if (SelectedRecord is { } request)
            ShowEditForm(() => new RejectLeaveForm(_leaveService, _caller, request));
    }

    private void OpenSelectedReport()
    {
        if (SelectedRecord?.Document is { } report)
            DocumentFiles.Open(this, _documentService, _caller, report.Id);
    }

    private void ResetSummary()
    {
        _summaryRequest?.Cancel();
        _summaryRequest = null;
        _summarizedId = null;
        _summaryPanel.Clear();
    }

    // Olay metodu olduğu için async void. Cevap beklenirken ekran kullanılmaya devam eder.
    private async void SummarizeSelected()
    {
        if (SelectedRecord is not { } request)
            return;

        using var cancellation = new CancellationTokenSource();
        _summaryRequest = cancellation;
        _summarizedId = request.Id;
        _summaryPanel.ShowWaiting();
        UpdateButtons();

        AiSummary? summary = null;
        try
        {
            await Ui.TryRunAsync(this, async () =>
                summary = await _summaryService.SummarizeAsync(_caller, request.Id, cancellation.Token));
        }
        catch (OperationCanceledException)
        {
            // Başka talebe geçildi ya da ekran kapandı; aşağıdaki kontrol cevabı göstermez.
        }

        if (_summaryRequest != cancellation || IsDisposed)
            return;

        _summaryRequest = null;
        if (summary != null)
            _summaryPanel.ShowSummary(summary);
        else
            _summaryPanel.Clear();
        UpdateButtons();
    }
}
