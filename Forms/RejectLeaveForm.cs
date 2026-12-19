using DevExpress.XtraEditors;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms;

/// <summary>Admin'in izin reddetme penceresi; gerekçe zorunludur (İZ9).</summary>
public class RejectLeaveForm : EditForm
{
    private readonly ILeaveService _leaveService;
    private readonly User _caller;
    private readonly LeaveRequest _request;
    private readonly MemoEdit _comment = new();

    public RejectLeaveForm(ILeaveService leaveService, User caller, LeaveRequest request)
        : base("İzin talebini reddet", new Size(480, 300))
    {
        _leaveService = leaveService;
        _caller = caller;
        _request = request;
        _comment.Properties.MaxLength = LeaveRequest.MaxCommentLength;

        AddInfo($"{request.Employee?.FullName}, {Ui.GetLeaveKindName(request.LeaveKind)}, {Ui.DescribeDates(request)}");
        AddField("Red gerekçesi", _comment, isRequired: true);
        AddButtons("Reddet", AppIcons.Deactivate);

        Rules.Require(_comment, "Red gerekçesini yazın.");
    }

    protected override void SaveRecord() => _leaveService.Reject(_caller, _request.Id, _comment.Text);
}
