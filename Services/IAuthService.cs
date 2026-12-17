using PerFac.Models;

namespace PerFac.Services;

/// <summary>Giriş, şifre ve ekran yetkisi sözleşmesi. Formlar yalnızca bu arayüzü tanır.</summary>
public interface IAuthService
{
    /// <summary>Bilgiler doğruysa kullanıcıyı döner, değilse BusinessRuleException fırlatır (G3).</summary>
    User Login(string username, string password);

    void ChangePassword(User caller, string currentPassword, string newPassword);

    /// <summary>Kullanıcının rolüne göre açabileceği ekranlar; menü bu listeden kurulur.</summary>
    IReadOnlyList<AppScreen> GetAllowedScreens(User caller);

    /// <summary>Kullanıcı bu ekranı açamıyorsa BusinessRuleException fırlatır.</summary>
    void EnsureCanOpen(User caller, AppScreen screen);
}
