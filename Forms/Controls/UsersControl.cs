using DevExpress.XtraEditors;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms.Controls;

/// <summary>Admin'in personel listesi. Ortak listeye departman filtresi ve geçici şifre ekler.</summary>
public class UsersControl : ManagedListControl<User>
{
    private readonly IUserService _userService;
    private readonly IDepartmentService _departmentService;
    private readonly User _caller;
    private readonly LookUpEdit _departmentFilter = new() { Width = 160 };

    public UsersControl(IUserService userService, IDepartmentService departmentService, User caller)
    {
        _userService = userService;
        _departmentService = departmentService;
        _caller = caller;

        AddAvatarColumn(u => u);
        AddWrappingColumn(nameof(User.FullName), "Ad soyad", 190);
        AddColumn(nameof(User.Username), "Kullanıcı adı", 120);
        AddWrappingColumn($"{nameof(User.Department)}.{nameof(Department.Name)}", "Departman", 150);
        AddColumn(nameof(User.Role), "Rol", 80);
        AddActiveColumn(nameof(User.IsActive));

        AddButton("Geçici şifre ver", AppIcons.Key, ResetSelectedPassword, width: 150);
        AddToToolbar(_departmentFilter);
    }

    protected override List<User> LoadRecords()
    {
        List<User> users = _userService.GetAll(_caller);
        return _departmentFilter.EditValue is int id && id != FilterOption.All
            ? users.Where(u => u.DepartmentId == id).ToList()
            : users;
    }

    protected override EditForm CreateEditForm(User? record) =>
        new UserForm(_userService, _caller, record, _departmentService.GetAll(_caller));

    protected override int GetId(User record) => record.Id;

    protected override string GetName(User record) => record.FullName;

    protected override bool IsActive(User record) => record.IsActive;

    protected override void Activate(User record) => _userService.Activate(_caller, record.Id);

    protected override void Deactivate(User record) => _userService.Deactivate(_caller, record.Id);

    protected override string? GetDisplayText(object? value) =>
        value is UserRole role ? Ui.GetRoleName(role) : base.GetDisplayText(value);

    protected override void FillFilters()
    {
        var options = new List<FilterOption> { new(FilterOption.All, "Tüm departmanlar") };
        options.AddRange(_departmentService.GetAll(_caller).Select(d => new FilterOption(d.Id, d.Name)));

        Ui.SetUpLookUp(_departmentFilter, string.Empty, options,
            nameof(FilterOption.Id), nameof(FilterOption.Name));
        _departmentFilter.EditValue = FilterOption.All;
        _departmentFilter.EditValueChanged += (_, _) => ReloadRecords();
    }

    private void ResetSelectedPassword()
    {
        if (SelectedRecord is { } user)
        {
            ConfirmAndRun(
                $"\"{user.FullName}\" için geçici şifre verilsin mi? İlk girişte yeni şifre belirlemesi istenecek.",
                () => _userService.ResetPassword(_caller, user.Id));
        }
    }
}
