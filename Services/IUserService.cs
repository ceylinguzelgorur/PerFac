using PerFac.Models;

namespace PerFac.Services;

/// <summary>
/// Personel yönetimi sözleşmesi. Her metot çağıranı (caller) alır ve Admin değilse
/// BusinessRuleException fırlatır.
/// </summary>
public interface IUserService
{
    /// <summary>Aktif ve pasif bütün kullanıcılar, departmanlarıyla birlikte.</summary>
    List<User> GetAll(User caller);

    /// <summary>Aktif kullanıcı sayısı; Personel listesindeki gibi Admin hesapları da dahildir.</summary>
    int CountActive(User caller);

    /// <summary>Giriş ekranından şifre talebi açmış kullanıcı sayısı (G5).</summary>
    int CountPasswordRequests(User caller);

    /// <summary>Kullanıcıyı geçici şifreyle ekler; ilk girişte şifre değiştirmek zorunludur.</summary>
    void Create(User caller, UserRole role, UserData data);

    /// <summary>Rol ve şifre dışındaki bilgileri günceller.</summary>
    void Update(User caller, int userId, UserData data);

    void Deactivate(User caller, int userId);

    void Activate(User caller, int userId);

    /// <summary>
    /// Şifresini unutan kullanıcıya rastgele bir geçici şifre verir (P2) ve varsa talebini kapatır. Dönen şifre hiçbir yerde saklanmaz;
    /// ekranda bir kez gösterilir.
    /// </summary>
    string ResetPassword(User caller, int userId);
}
