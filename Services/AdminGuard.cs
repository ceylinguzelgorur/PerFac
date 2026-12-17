using PerFac.Data.Repositories;
using PerFac.Exceptions;
using PerFac.Models;

namespace PerFac.Services;

/// <summary>Yalnızca Admin'in yapabileceği işlemlerin ortak yetki kontrolü.</summary>
internal static class AdminGuard
{
    /// <summary>
    /// Çağıran, aktif bir Admin değilse BusinessRuleException fırlatır.
    /// Kayıt yeniden okunur; oturumu açıkken pasife alınan Admin de durdurulur.
    /// </summary>
    public static void EnsureAdmin(IUserRepository users, User caller)
    {
        if (users.GetById(caller.Id) is not Admin { IsActive: true, MustChangePassword: false })
            throw new BusinessRuleException("Bu işlem için Admin yetkisi gerekir.");
    }
}
