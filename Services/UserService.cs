using PerFac.Data.Repositories;
using PerFac.Exceptions;
using PerFac.Models;

namespace PerFac.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _users;
    private readonly IDepartmentRepository _departments;
    private readonly IAuditService _audit;
    private readonly string? _temporaryPassword;

    /// <param name="temporaryPassword">appsettings.json içindeki Seed:TemporaryPassword.</param>
    public UserService(IUserRepository users, IDepartmentRepository departments, IAuditService audit,
        string? temporaryPassword)
    {
        _users = users;
        _departments = departments;
        _audit = audit;
        _temporaryPassword = temporaryPassword;
    }

    public List<User> GetAll(User caller)
    {
        AdminGuard.EnsureAdmin(_users, caller);
        return _users.GetAllWithDepartment();
    }

    public int CountActive(User caller)
    {
        AdminGuard.EnsureAdmin(_users, caller);
        return _users.CountActive();
    }

    public int CountPasswordRequests(User caller)
    {
        AdminGuard.EnsureAdmin(_users, caller);
        return _users.CountPasswordRequests();
    }

    public void Create(User caller, UserRole role, UserData data)
    {
        AdminGuard.EnsureAdmin(_users, caller);
        data = Validate(data, null);
        Department department = FindActiveDepartment(data.DepartmentId);
        string passwordHash = HashTemporaryPassword();

        // Kurucu, SetTemporaryPassword'ü çağırdığı için MustChangePassword true olur.
        User user = role switch
        {
            UserRole.Admin => new Admin(data.Username, passwordHash, data.FirstName, data.LastName,
                data.Email, department, data.HireDate),
            UserRole.Employee => new Employee(data.Username, passwordHash, data.FirstName, data.LastName,
                data.Email, department, data.HireDate),
            _ => throw new BusinessRuleException("Geçerli bir rol seçin.")
        };
        user.Phone = data.Phone;
        _users.Add(user);
        _audit.Record(caller, AuditAction.UserCreated, user,
            role == UserRole.Admin ? "Admin hesabı eklendi." : "Personel hesabı eklendi.");
    }

    public void Update(User caller, int userId, UserData data)
    {
        AdminGuard.EnsureAdmin(_users, caller);
        User user = Find(userId);

        // Önce bütün kontroller, sonra atamalar: hatalı girdide nesne yarım değişmiş kalmaz.
        data = Validate(data, userId);
        if (data.DepartmentId != user.DepartmentId)
            FindActiveDepartment(data.DepartmentId);

        user.Username = data.Username;
        user.FirstName = data.FirstName;
        user.LastName = data.LastName;
        user.Email = data.Email;
        user.Phone = data.Phone;
        user.DepartmentId = data.DepartmentId;
        user.HireDate = data.HireDate;
        _users.Update(user);
    }

    public void Deactivate(User caller, int userId)
    {
        AdminGuard.EnsureAdmin(_users, caller);

        // Böylece sistemde her zaman en az bir aktif Admin kalır.
        if (caller.Id == userId)
            throw new BusinessRuleException("Kendi hesabınızı pasife alamazsınız.");

        User user = Find(userId);
        user.Deactivate();
        _users.Update(user);
        _audit.Record(caller, AuditAction.UserDeactivated, user, "Hesap pasife alındı.");
    }

    public void Activate(User caller, int userId)
    {
        AdminGuard.EnsureAdmin(_users, caller);
        User user = Find(userId);

        // P3'ün diğer yüzü: pasif departmanda aktif personel oluşmamalı.
        if (_departments.GetById(user.DepartmentId) is not { IsActive: true })
            throw new BusinessRuleException(
                "Bu kişinin departmanı pasif. Önce departmanı aktifleştirin veya kişinin departmanını değiştirin.");

        user.Activate();
        _users.Update(user);
    }

    public string ResetPassword(User caller, int userId)
    {
        AdminGuard.EnsureAdmin(_users, caller);
        if (caller.Id == userId)
            throw new BusinessRuleException("Kendi şifrenizi üstteki \"Şifre değiştir\" düğmesiyle değiştirin.");

        User user = Find(userId);
        string password = TemporaryPassword.Create();
        user.SetTemporaryPassword(BCrypt.Net.BCrypt.HashPassword(password));
        _users.Update(user);
        _audit.Record(caller, AuditAction.PasswordReset, user, "Geçici şifre verildi."); // Şifre yazılmaz.
        return password;
    }

    private User Find(int userId) =>
        _users.GetById(userId) ?? throw new BusinessRuleException("Personel bulunamadı.");

    private Department FindActiveDepartment(int departmentId) =>
        _departments.GetById(departmentId) is { IsActive: true } department
            ? department
            : throw new BusinessRuleException("Aktif bir departman seçin.");

    private string HashTemporaryPassword()
    {
        if (string.IsNullOrWhiteSpace(_temporaryPassword))
            throw new BusinessRuleException(
                "Geçici şifre tanımlı değil. appsettings.json içindeki Seed:TemporaryPassword alanını doldurun.");
        return BCrypt.Net.BCrypt.HashPassword(_temporaryPassword);
    }

    /// <summary>Bütün alanları kontrol eder (H1, P1) ve boşlukları temizlenmiş halini döner.</summary>
    private UserData Validate(UserData data, int? exceptUserId)
    {
        data = data with
        {
            Username = RequireText(data.Username, "Kullanıcı adı", User.MaxUsernameLength),
            FirstName = RequireText(data.FirstName, "Ad", User.MaxNameLength),
            LastName = RequireText(data.LastName, "Soyad", User.MaxNameLength),
            Email = RequireText(data.Email, "E-posta", User.MaxEmailLength),
            Phone = string.IsNullOrWhiteSpace(data.Phone) ? null : data.Phone.Trim(),
            HireDate = data.HireDate.Date
        };

        if (!User.IsValidUsername(data.Username))
            throw new BusinessRuleException(
                "Kullanıcı adında yalnızca İngilizce harfler, rakam, nokta, tire ve alt çizgi kullanılabilir.");
        if (!User.IsValidEmail(data.Email))
            throw new BusinessRuleException("Geçerli bir e-posta adresi girin.");
        if (data.Phone != null && !User.IsValidPhone(data.Phone))
            throw new BusinessRuleException("Geçerli bir telefon numarası girin (örnek: 0532 123 45 67).");
        if (!User.IsValidHireDate(data.HireDate))
            throw new BusinessRuleException("İşe giriş tarihi 1950'den önce veya bugünden sonra olamaz.");

        if (_users.IsUsernameTaken(data.Username, exceptUserId))
            throw new BusinessRuleException(
                $"\"{data.Username}\" kullanıcı adı zaten kullanılıyor (pasif personel dahil).");
        if (_users.IsEmailTaken(data.Email, exceptUserId))
            throw new BusinessRuleException(
                $"\"{data.Email}\" e-posta adresi zaten kullanılıyor (pasif personel dahil).");

        return data;
    }

    private static string RequireText(string value, string fieldName, int maxLength)
    {
        value = value.Trim();
        if (value.Length == 0)
            throw new BusinessRuleException($"{fieldName} boş olamaz.");
        if (value.Length > maxLength)
            throw new BusinessRuleException($"{fieldName} en fazla {maxLength} karakter olabilir.");
        return value;
    }
}
