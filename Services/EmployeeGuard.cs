using PerFac.Data.Repositories;
using PerFac.Exceptions;
using PerFac.Models;

namespace PerFac.Services;

/// <summary>Personelin yalnızca kendi adına yapabileceği işlemlerin ortak yetki kontrolü (İZ10).</summary>
internal static class EmployeeGuard
{
    /// <summary>Çağıranı yeniden okur; aktif bir personel değilse (Admin dahil) işlemi durdurur.</summary>
    public static Employee FindEmployee(IUserRepository users, User caller) =>
        users.GetById(caller.Id) is Employee { IsActive: true, MustChangePassword: false } employee
            ? employee
            : throw new BusinessRuleException("Bu işlemi yalnızca personel kendi hesabıyla yapabilir.");
}
