using PerFac.Models;

namespace PerFac.Services;

/// <summary>Kişi kartının salt okunur bilgileri.</summary>
public interface IProfileService
{
    /// <summary>
    /// Çağıranın kendi kartı. Başka kişinin Id'si istenemez; böylece personel yalnızca kendi kaydını görür (İZ10).
    /// </summary>
    EmployeeProfile GetOwn(User caller);
}
