using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms.Controls;

/// <summary>Admin'in departman listesi. Ortak davranış ManagedListControl'den gelir.</summary>
public class DepartmentsControl : ManagedListControl<Department>
{
    private readonly IDepartmentService _departmentService;
    private readonly User _caller;

    public DepartmentsControl(IDepartmentService departmentService, User caller)
    {
        _departmentService = departmentService;
        _caller = caller;

        AddWrappingColumn(nameof(Department.Name), "Departman adı", 400);
        AddActiveColumn(nameof(Department.IsActive));
    }

    protected override List<Department> LoadRecords() => _departmentService.GetAll(_caller);

    protected override EditForm CreateEditForm(Department? record) =>
        new DepartmentForm(_departmentService, _caller, record);

    protected override int GetId(Department record) => record.Id;

    protected override string GetName(Department record) => record.Name;

    protected override bool IsActive(Department record) => record.IsActive;

    protected override void Activate(Department record) => _departmentService.Activate(_caller, record.Id);

    protected override void Deactivate(Department record) => _departmentService.Deactivate(_caller, record.Id);
}
