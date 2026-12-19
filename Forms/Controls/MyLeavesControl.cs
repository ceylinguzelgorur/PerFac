using DevExpress.XtraEditors;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms.Controls;

/// <summary>Personelin kendi izin talepleri ve kalan izin hakkı.</summary>
public class MyLeavesControl : LeaveListControl
{
    private readonly ILeaveService _leaveService;
    private readonly User _caller;
    private readonly SimpleButton _cancelButton;
    private readonly LabelControl _balance = new() { Padding = new Padding(8, 7, 8, 7) };

    public MyLeavesControl(ILeaveService leaveService, User caller)
    {
        _leaveService = leaveService;
        _caller = caller;

        AddLeaveColumns();
        AddColumn(nameof(LeaveRequest.AdminComment), "Red gerekçesi", 150);

        AddButton("Yeni talep", AppIcons.Add, () => ShowEditForm(() => new LeaveRequestForm(_leaveService, _caller)),
            isPrimary: true);
        _cancelButton = AddButton("İptal et", AppIcons.Cancel, CancelSelected);
        AddToToolbar(_balance);
    }

    protected override List<LeaveRequest> LoadRecords()
    {
        // Yıl sonunda gelecek yılın izni de istenebildiği için iki yıl birlikte gösterilir.
        int year = DateTime.Today.Year;
        _balance.Text = $"Kalan yıllık izin:   {DescribeBalance(year)}   |   {DescribeBalance(year + 1)}";
        return _leaveService.GetOwnRequests(_caller);
    }

    protected override void UpdateButtons() =>
        _cancelButton.Enabled = SelectedRecord is { Status: LeaveStatus.Pending };

    private string DescribeBalance(int year)
    {
        LeaveBalance balance = _leaveService.GetOwnBalance(_caller, year);
        return $"{year}: {balance.RemainingDays} / {balance.TotalDays} gün";
    }

    private void CancelSelected()
    {
        if (SelectedRecord is { } request)
        {
            ConfirmAndRun(
                $"{Ui.DescribeDates(request)} tarihli talebiniz iptal edilsin mi?",
                () => _leaveService.Cancel(_caller, request.Id));
        }
    }
}
