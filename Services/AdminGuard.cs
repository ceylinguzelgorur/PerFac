using PerFac.Data.Repositories;
using PerFac.Exceptions;
using PerFac.Models;

namespace PerFac.Services;

/// <summary>Yalnızca Admin'in yapabileceği işlemlerin ortak yetki kontrolü.</summary>
internal static class AdminGuard
{
    /// <summary>
    /// Çağıran, aktif bir Admin değilse BusinessRuleException fırlatır.
    /// Kayıt yeniden okunur; oturumu açıkken pasife alınan Admin de durdurulur. Güncel Admin kaydını döner.
    /// </summary>
    public static Admin EnsureAdmin(IUserRepository users, User caller) =>
        users.GetById(caller.Id) is Admin { IsActive: true, MustChangePassword: false } admin
            ? admin
            : throw new BusinessRuleException("Bu işlem için Admin yetkisi gerekir.");
}
