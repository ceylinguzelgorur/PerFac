using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms.Controls;

/// <summary>
/// Admin'in personel listesi. Departmana göre gruplanır; satırda kalan izin rozeti ve "Kartı Gör" düğmesi vardır.
/// </summary>
public class UsersControl : ManagedListControl<User>
{
    private readonly IUserService _userService;
    private readonly IDepartmentService _departmentService;
    private readonly ILeaveService _leaveService;
    private readonly IProfileService _profileService;
    private readonly User _caller;
    private readonly Badge _summary;
    private readonly SimpleButton _passwordButton;
    private readonly GridColumn _passwordRequest;
    private readonly LookUpEdit _departmentFilter = new() { Width = 160 };

    // Kişinin Id'si ve bu yıl kalan yıllık izni. Admin hesapları ve pasif personel burada yoktur.
    private Dictionary<int, int> _remainingDays = [];

    public UsersControl(IUserService userService, IDepartmentService departmentService, ILeaveService leaveService,
        IProfileService profileService, User caller)
    {
        _userService = userService;
        _departmentService = departmentService;
        _leaveService = leaveService;
        _profileService = profileService;
        _caller = caller;

        AddAvatarColumn(u => u);
        AddWrappingColumn(nameof(User.FullName), "Ad soyad", 190);
        AddColumn(nameof(User.Username), "Kullanıcı adı", 110);
        GridColumn role = AddColumn(nameof(User.Role), "Rol", 80);
        role.ColumnEdit = new RepositoryItemTextEdit();
        role.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Near; // Enum sayı sayılıp sağa yaslanmasın.
        GridColumn remaining = AddCalculatedColumn("RemainingDays", $"{DateTime.Today.Year} kalan izin", 135, typeof(int),
            u => _remainingDays.TryGetValue(u.Id, out int days) ? days : null);
        AddBadge(remaining, value => value is int days ? GetBalanceColor(days) : null);
        AddActiveColumn(nameof(User.IsActive));
        _passwordRequest = AddCalculatedColumn("PasswordRequest", "Şifre talebi", 120, typeof(string),
            u => u.HasPasswordRequest ? "Şifre istiyor" : null);
        _passwordRequest.OptionsColumn.Printable = DefaultBoolean.False; // Listenin kendisiyle ilgili değil.
        _passwordRequest.MinWidth = 100; // Dar pencerede rozetin yazısı kesilmesin.
        AddBadge(_passwordRequest, value => value is string ? AppTheme.Danger : null);
        AddButtonColumn("Kartı Gör", 110, u => u.Role == UserRole.Employee, ShowCard);

        GridColumn department = AddColumn($"{nameof(User.Department)}.{nameof(Department.Name)}", "Departman");
        GroupBy(department, "{0} kişi");
        SearchIn(nameof(User.FullName), nameof(User.Username), department.FieldName);

        _passwordButton = AddButton("Geçici şifre ver", AppIcons.Key, ResetSelectedPassword, width: 150);
        AddPdfButton("Personel listesi", "personel-listesi", () => _summary!.Text);
        AddToToolbar(_departmentFilter);
        _summary = AddTitle("Personeller");
    }

    protected override List<User> LoadRecords()
    {
        List<User> users = _userService.GetAll(_caller);
        if (_departmentFilter.EditValue is int id && id != FilterOption.All)
            users = users.Where(u => u.DepartmentId == id).ToList();
        _remainingDays = _leaveService.GetAllBalances(_caller, DateTime.Today.Year)
            .ToDictionary(b => b.Employee.Id, b => b.Balance.RemainingDays);

        // Bekleyen talep yokken boş sütun yer kaplamasın.
        _passwordRequest.Visible = users.Any(u => u.HasPasswordRequest);

        // Listede görünen gruplar ve kişiler sayılır; filtre değişince rozet de değişir.
        _summary.Text = $"{users.Select(u => u.DepartmentId).Distinct().Count()} Departman • {users.Count} Personel";
        return users;
    }

    protected override EditForm CreateEditForm(User? record) =>
        new UserForm(_userService, _caller, record, _departmentService.GetAll(_caller));

    protected override int GetId(User record) => record.Id;

    protected override string GetName(User record) => record.FullName;

    protected override bool IsActive(User record) => record.IsActive;

    protected override void Activate(User record) => _userService.Activate(_caller, record.Id);

    protected override void Deactivate(User record) => _userService.Deactivate(_caller, record.Id);

    protected override string? GetDisplayText(object? value) => value switch
    {
        UserRole role => Ui.GetRoleName(role),
        int days => $"{days} gün",
        _ => base.GetDisplayText(value)
    };

    protected override void FillFilters()
    {
        var options = new List<FilterOption> { new(FilterOption.All, "Tüm departmanlar") };
        options.AddRange(_departmentService.GetAll(_caller).Select(d => new FilterOption(d.Id, d.Name)));

        Ui.SetUpLookUp(_departmentFilter, string.Empty, options,
            nameof(FilterOption.Id), nameof(FilterOption.Name));
        _departmentFilter.EditValue = FilterOption.All;
        _departmentFilter.EditValueChanged += (_, _) => ReloadRecords();
    }

    protected override void UpdateButtons()
    {
        base.UpdateButtons();
        _passwordButton.Enabled = SelectedRecord != null;
    }

    private static Color GetBalanceColor(int remainingDays) => remainingDays switch
    {
        <= 0 => AppTheme.Danger,
        <= 3 => AppTheme.Warning,
        _ => AppTheme.Success
    };

    /// <summary>Kartın verisini servis verir; yetkiyi de o denetler.</summary>
    private void ShowCard(User user) => Ui.TryRun(this, () =>
    {
        using var form = new PersonCardForm(_profileService.GetForAdmin(_caller, user.Id));
        form.ShowDialog(this);
    });

    private void ResetSelectedPassword()
    {
        if (SelectedRecord is not { } user)
            return;

        string? password = null;
        ConfirmAndRun(
            $"\"{user.FullName}\" için geçici şifre verilsin mi? İlk girişte yeni şifre belirlemesi istenecek."
            + (user.HasPasswordRequest
                ? $"\n\nTalep {user.PasswordRequestedAt:dd.MM.yyyy HH:mm} tarihinde giriş ekranından açıldı. "
                  + "Talebi herkes açabilir; şifreyi vermeden önce isteyenin bu kişi olduğunu doğrulayın."
                : string.Empty),
            () => password = _userService.ResetPassword(_caller, user.Id));
        if (password == null)
            return; // Vazgeçildi ya da işlem başarısız oldu.

        using var form = new TemporaryPasswordForm(user.FullName, password);
        form.ShowDialog(this);
    }
}
