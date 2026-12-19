using DevExpress.XtraEditors;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms;

/// <summary>Departman ekleme ve düzenleme penceresi.</summary>
public class DepartmentForm : EditForm
{
    private readonly IDepartmentService _departmentService;
    private readonly User _caller;
    private readonly Department? _department;
    private readonly TextEdit _name = new();

    /// <param name="department">Düzenlenecek departman; yeni kayıt için null.</param>
    public DepartmentForm(IDepartmentService departmentService, User caller, Department? department)
        : base(department == null ? "Departman ekle" : "Departmanı düzenle", new Size(420, 160))
    {
        _departmentService = departmentService;
        _caller = caller;
        _department = department;

        _name.Properties.MaxLength = Department.MaxNameLength;
        _name.Text = department?.Name ?? string.Empty;

        AddField("Departman adı", _name, isRequired: true);
        AddButtons();

        Rules.Require(_name, "Departman adını girin.");
    }

    protected override void SaveRecord()
    {
        if (_department == null)
            _departmentService.Create(_caller, _name.Text);
        else
            _departmentService.Update(_caller, _department.Id, _name.Text);
    }
}
