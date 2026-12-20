using System.Net.Mail;
using System.Text.RegularExpressions;
using PerFac.Exceptions;

namespace PerFac.Models;

/// <summary>
/// Admin ve personelin ortak alanları. Soyut olduğu için doğrudan "new User()" yazılamaz.
/// </summary>
public abstract class User
{
    public const int MaxUsernameLength = 50;
    public const int MaxNameLength = 50;
    public const int MaxEmailLength = 150;
    public const int MaxPhoneLength = 20;

    private string _username = string.Empty;
    private string _firstName = string.Empty;
    private string _lastName = string.Empty;
    private string _email = string.Empty;

    protected User(UserRole role)
    {
        Role = role;
    }

    protected User(UserRole role, string username, string passwordHash, string firstName,
        string lastName, string email, Department department, DateTime hireDate) : this(role)
    {
        Username = username;
        SetTemporaryPassword(passwordHash);
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Department = department;
        HireDate = hireDate.Date;
    }

    public int Id { get; private set; }

    /// <summary>Tek tablo kalıtımında ayrıştırıcı sütun; alt sınıf belirler, sonradan değişmez.</summary>
    public UserRole Role { get; private set; }

    public string Username
    {
        get => _username;
        set => _username = Require(value, "Kullanıcı adı");
    }

    /// <summary>Şifrenin kendisi hiçbir yerde tutulmaz, yalnızca BCrypt özeti saklanır.</summary>
    public string PasswordHash { get; private set; } = string.Empty;

    public bool MustChangePassword { get; private set; }

    /// <summary>Giriş ekranından şifre talebi açıldığı an; bekleyen talep yoksa null (G5).</summary>
    public DateTime? PasswordRequestedAt { get; private set; }

    public bool HasPasswordRequest => PasswordRequestedAt != null;

    public string FirstName
    {
        get => _firstName;
        set => _firstName = Require(value, "Ad");
    }

    public string LastName
    {
        get => _lastName;
        set => _lastName = Require(value, "Soyad");
    }

    public string FullName => $"{FirstName} {LastName}";

    public string Email
    {
        get => _email;
        set
        {
            string email = Require(value, "E-posta");
            if (!IsValidEmail(email))
                throw new BusinessRuleException("Geçerli bir e-posta adresi girin.");
            _email = email;
        }
    }

    public string? Phone { get; set; }

    public int DepartmentId { get; set; }

    public Department? Department { get; set; }

    public DateTime HireDate { get; set; }

    public bool IsActive { get; private set; } = true;

    public void Activate() => IsActive = true;

    /// <summary>Kullanıcı silinmez, pasife alınır (P2).</summary>
    public void Deactivate()
    {
        IsActive = false;
        ClosePasswordRequest();
    }

    /// <summary>Şifre talebi açar; zaten bekleyen talep varsa ilk tarihi korunur.</summary>
    public void RequestPassword() => PasswordRequestedAt ??= DateTime.Now;

    public void ClosePasswordRequest() => PasswordRequestedAt = null;

    /// <summary>Kullanıcının kendi belirlediği şifre.</summary>
    public void ChangePassword(string newPasswordHash)
    {
        PasswordHash = Require(newPasswordHash, "Şifre");
        MustChangePassword = false;
        ClosePasswordRequest();
    }

    /// <summary>Başkasının verdiği geçici şifre; ilk girişte değiştirilmesi zorunludur.</summary>
    public void SetTemporaryPassword(string passwordHash)
    {
        PasswordHash = Require(passwordHash, "Şifre");
        MustChangePassword = true;
        ClosePasswordRequest();
    }

    // Biçim kuralları tek yerde durur; form da servis de bunları kullanır (H1).
    public static bool IsValidUsername(string username) => Regex.IsMatch(username, @"\A[A-Za-z0-9._-]+\z");

    public static bool IsValidEmail(string email) =>
        MailAddress.TryCreate(email, out MailAddress? parsed)
        && parsed.Address == email
        && parsed.Host.Contains('.');

    /// <summary>En az 10 rakam; aralarda boşluk, tire ve parantez olabilir.</summary>
    public static bool IsValidPhone(string phone) =>
        phone.Length <= MaxPhoneLength
        && Regex.IsMatch(phone, @"\A\+?[0-9 ()-]+\z")
        && phone.Count(char.IsDigit) >= 10;

    public static bool IsValidHireDate(DateTime date) => date.Year >= 1950 && date.Date <= DateTime.Today;

    private static string Require(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new BusinessRuleException($"{fieldName} boş olamaz.");
        return value.Trim();
    }
}
