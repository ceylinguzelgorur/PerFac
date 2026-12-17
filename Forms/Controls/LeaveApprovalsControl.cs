using DevExpress.XtraEditors;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms.Controls;

/// <summary>Admin'in onay ekranı. Yalnızca bekleyen talepler görünür; karar verilen talep listeden çıkar.</summary>
public class LeaveApprovalsControl : LeaveListControl
{
    private readonly ILeaveService _leaveService;
    private readonly IDocumentService _documentService;
    private readonly User _caller;
    private readonly SimpleButton _approveButton;
    private readonly SimpleButton _rejectButton;
    private readonly SimpleButton _openReportButton;

    public LeaveApprovalsControl(ILeaveService leaveService, IDocumentService documentService, User caller)
    {
        _leaveService = leaveService;
        _documentService = documentService;
        _caller = caller;

        AddColumn($"{nameof(LeaveRequest.Employee)}.{nameof(Employee.FullName)}", "Personel");
        AddLeaveColumns();
        AddColumn($"{nameof(LeaveRequest.Document)}.{nameof(Document.FileName)}", "Rapor");

        _approveButton = AddButton("Onayla", AppIcons.Activate, ApproveSelected);
        _rejectButton = AddButton("Reddet", AppIcons.Deactivate, RejectSelected);
        _openReportButton = AddButton("Raporu aç", AppIcons.Open, OpenSelectedReport, width: 115);
    }

    protected override List<LeaveRequest> LoadRecords() => _leaveService.GetPending(_caller);

    protected override void UpdateButtons()
    {
        _approveButton.Enabled = SelectedRecord != null;
        _rejectButton.Enabled = SelectedRecord != null;
        _openReportButton.Enabled = SelectedRecord?.Document != null;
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
}
