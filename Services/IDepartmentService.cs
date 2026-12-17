using PerFac.Models;

namespace PerFac.Services;

/// <summary>
/// Departman yönetimi sözleşmesi. Her metot çağıranı (caller) alır ve Admin değilse
/// BusinessRuleException fırlatır.
/// </summary>
public interface IDepartmentService
{
    List<Department> GetAll(User caller);

    int CountActive(User caller);

    void Create(User caller, string name);

    void Update(User caller, int departmentId, string name);

    /// <summary>İçinde aktif personel varsa BusinessRuleException fırlatır (P3).</summary>
    void Deactivate(User caller, int departmentId);

    void Activate(User caller, int departmentId);
}
