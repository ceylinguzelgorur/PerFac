using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms;

/// <summary>Personel ekleme ve düzenleme penceresi.</summary>
public class UserForm : EditForm
{
    private readonly IUserService _userService;
    private readonly User _caller;
    private readonly User? _user;
    private readonly TextEdit _firstName = new();
    private readonly TextEdit _lastName = new();
    private readonly TextEdit _username = new();
    private readonly TextEdit _email = new();
    private readonly TextEdit _phone = new();
    private readonly LookUpEdit _department = new();
    private readonly ImageComboBoxEdit _role = new();
    private readonly DateEdit _hireDate = new();

    /// <param name="user">Düzenlenecek kullanıcı; yeni kayıt için null.</param>
    public UserForm(IUserService userService, User caller, User? user, List<Department> departments)
        : base(user == null ? "Personel ekle" : "Personeli düzenle", new Size(480, 400))
    {
        _userService = userService;
        _caller = caller;
        _user = user;

        PrepareEditors(departments);
        FillFields();

        AddField("Ad", _firstName);
        AddField("Soyad", _lastName);
        AddField("Kullanıcı adı", _username);
        AddField("E-posta", _email);
        AddField("Telefon (isteğe bağlı)", _phone);
        AddField("Departman", _department);
        AddField("Rol", _role);
        AddField("İşe giriş tarihi", _hireDate);
        if (user == null)
            AddInfo("Yeni personele geçici şifre verilir; ilk girişte değiştirmesi zorunludur.");
        AddButtons();

        AddRules();
    }

    protected override void SaveRecord()
    {
        var data = new UserData(_username.Text, _firstName.Text, _lastName.Text, _email.Text, _phone.Text,
            (int)_department.EditValue, _hireDate.DateTime);

        if (_user == null)
            _userService.Create(_caller, (UserRole)_role.EditValue, data);
        else
            _userService.Update(_caller, _user.Id, data);
    }

    private void PrepareEditors(List<Department> departments)
    {
        _firstName.Properties.MaxLength = User.MaxNameLength;
        _lastName.Properties.MaxLength = User.MaxNameLength;
        _username.Properties.MaxLength = User.MaxUsernameLength;
        _email.Properties.MaxLength = User.MaxEmailLength;
        _phone.Properties.MaxLength = User.MaxPhoneLength;

        // Pasif departman seçilemez; kişinin kendi departmanı pasifse yine de görünür.
        Ui.SetUpLookUp(_department, "Departman seçin",
            departments.Where(d => d.IsActive || d.Id == _user?.DepartmentId).ToList(),
            nameof(Department.Id), nameof(Department.Name));

        foreach (UserRole role in Enum.GetValues<UserRole>())
            _role.Properties.Items.Add(new ImageComboBoxItem(Ui.GetRoleName(role), role));
        _role.ReadOnly = _user != null; // Rol kaydın türüdür (Admin/Employee), sonradan değişmez.
    }

    private void FillFields()
    {
        _firstName.Text = _user?.FirstName ?? string.Empty;
        _lastName.Text = _user?.LastName ?? string.Empty;
        _username.Text = _user?.Username ?? string.Empty;
        _email.Text = _user?.Email ?? string.Empty;
        _phone.Text = _user?.Phone ?? string.Empty;
        _department.EditValue = _user?.DepartmentId;
        _role.EditValue = _user?.Role ?? UserRole.Employee;
        _hireDate.EditValue = _user?.HireDate ?? DateTime.Today;
    }

    private void AddRules()
    {
        FormRules.Require(Validator, _firstName, "Adı girin.");
        FormRules.Require(Validator, _lastName, "Soyadı girin.");
        FormRules.Must(Validator, _username, () => User.IsValidUsername(_username.Text.Trim()),
            "Kullanıcı adını girin. Yalnızca İngilizce harfler, rakam, nokta, tire ve alt çizgi kullanılabilir.");
        FormRules.Must(Validator, _email, () => User.IsValidEmail(_email.Text.Trim()),
            "Geçerli bir e-posta adresi girin.");
        FormRules.Must(Validator, _phone,
            () => string.IsNullOrWhiteSpace(_phone.Text) || User.IsValidPhone(_phone.Text.Trim()),
            "Geçerli bir telefon numarası girin (örnek: 0532 123 45 67).");
        FormRules.Must(Validator, _department, () => _department.EditValue is int, "Departman seçin.");
        FormRules.Must(Validator, _hireDate,
            () => _hireDate.EditValue is DateTime date && User.IsValidHireDate(date),
            "Geçerli bir tarih seçin; bugünden sonra olamaz.");
    }
}
