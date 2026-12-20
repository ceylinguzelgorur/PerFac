using PerFac.Data.Repositories;
using PerFac.Exceptions;
using PerFac.Models;

namespace PerFac.Services;

public class AuthService : IAuthService
{
    private const int MinPasswordLength = 8;

    private static readonly Dictionary<UserRole, AppScreen[]> ScreensByRole = new()
    {
        [UserRole.Admin] =
        [
            AppScreen.Employees, AppScreen.Departments, AppScreen.LeaveApprovals, AppScreen.Documents,
            AppScreen.Reports, AppScreen.AuditLog
        ],
        [UserRole.Employee] =
        [
            AppScreen.MyProfile, AppScreen.MyLeaves, AppScreen.MyDocuments
        ]
    };

    private readonly IRepository<User> _users;

    public AuthService(IRepository<User> users)
    {
        _users = users;
    }

    public User Login(string username, string password)
    {
        User? user = FindByUsername(username);

        // G3: kullanıcı yok, pasif ya da şifre yanlış; üçünde de aynı mesaj verilir.
        if (user is not { IsActive: true } || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            throw new BusinessRuleException("Kullanıcı adı veya şifre hatalı.");

        // Giriş yapabilen kişi şifresini hatırlamıştır; bekleyen talebi Admin'i oyalamasın.
        if (user.HasPasswordRequest)
        {
            user.ClosePasswordRequest();
            _users.Update(user);
        }
        return user;
    }

    public void RequestPasswordReset(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new BusinessRuleException("Kullanıcı adını girin.");

        // GetById kaydı tazeler: giriş ekranı açıkken Admin kişiyi pasife almış ya da şifre vermiş olabilir.
        if (FindByUsername(username) is not { } found || _users.GetById(found.Id) is not { IsActive: true } user)
            return;

        user.RequestPassword();
        _users.Update(user);
    }

    public void ChangePassword(User caller, string currentPassword, string newPassword)
    {
        User? user = _users.GetById(caller.Id);

        if (user is not { IsActive: true } || !BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
            throw new BusinessRuleException("Mevcut şifre hatalı.");

        EnsureStrongPassword(newPassword);

        // Aksi halde geçici şifre "değiştirilmiş" sayılıp aynen kalabilirdi (G1).
        if (newPassword == currentPassword)
            throw new BusinessRuleException("Yeni şifre mevcut şifreyle aynı olamaz.");

        user.ChangePassword(BCrypt.Net.BCrypt.HashPassword(newPassword));
        _users.Update(user);
    }

    public IReadOnlyList<AppScreen> GetAllowedScreens(User caller)
    {
        if (caller.MustChangePassword)
            throw new BusinessRuleException("Devam etmek için önce geçici şifrenizi değiştirin."); // G1

        return ScreensByRole[caller.Role];
    }

    public void EnsureCanOpen(User caller, AppScreen screen)
    {
        if (!GetAllowedScreens(caller).Contains(screen))
            throw new BusinessRuleException("Bu ekranı açma yetkiniz yok.");
    }

    private User? FindByUsername(string username) =>
        _users.GetAll().FirstOrDefault(u =>
            string.Equals(u.Username, username.Trim(), StringComparison.OrdinalIgnoreCase));

    /// <summary>G2: en az 8 karakter, büyük harf, küçük harf ve rakam.</summary>
    private static void EnsureStrongPassword(string password)
    {
        if (password.Length < MinPasswordLength
            || !password.Any(char.IsUpper)
            || !password.Any(char.IsLower)
            || !password.Any(char.IsDigit))
        {
            throw new BusinessRuleException(
                $"Yeni şifre en az {MinPasswordLength} karakter olmalı; büyük harf, küçük harf ve rakam içermelidir.");
        }
    }
}
