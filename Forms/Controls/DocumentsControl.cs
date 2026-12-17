using DevExpress.XtraEditors;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms.Controls;

/// <summary>Admin'in evrak listesi. Bir personel seçilince yalnızca onun evrakları ve eksikleri görünür.</summary>
public class DocumentsControl : DocumentListControl
{
    private readonly IUserService _userService;
    private readonly LookUpEdit _employeeFilter = new() { Width = 180 };

    public DocumentsControl(IDocumentService documentService, IUserService userService, User caller)
        : base(documentService, caller)
    {
        _userService = userService;

        AddColumn($"{nameof(Document.Employee)}.{nameof(Employee.FullName)}", "Personel");
        AddDocumentColumns();
        AddToToolbar(_employeeFilter);
        AddMissingLabel();
    }

    protected override void OnLoad(EventArgs e)
    {
        Ui.TryRun(this, FillEmployeeFilter);
        base.OnLoad(e);
        _employeeFilter.EditValueChanged += (_, _) => ReloadRecords();
    }

    protected override List<Document> LoadRecords()
    {
        int? employeeId = _employeeFilter.EditValue is int id && id != FilterOption.All ? id : null;
        ShowMissingTypes(employeeId);

        List<Document> documents = DocumentService.GetAll(Caller);
        return employeeId == null ? documents : documents.Where(d => d.EmployeeId == employeeId).ToList();
    }

    private void FillEmployeeFilter()
    {
        var options = new List<FilterOption> { new(FilterOption.All, "Tüm personel") };
        options.AddRange(_userService.GetAll(Caller)
            .Where(u => u.Role == UserRole.Employee)
            .Select(u => new FilterOption(u.Id, u.FullName)));

        Ui.SetUpLookUp(_employeeFilter, string.Empty, options,
            nameof(FilterOption.Id), nameof(FilterOption.Name));
        _employeeFilter.EditValue = FilterOption.All;
    }
}
