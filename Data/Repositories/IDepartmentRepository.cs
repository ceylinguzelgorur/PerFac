using PerFac.Models;

namespace PerFac.Data.Repositories;

/// <summary>Genel depo işlemlerine departmana özel sorguları ekler.</summary>
public interface IDepartmentRepository : IRepository<Department>
{
    /// <summary>Ada göre sıralı bütün departmanlar. Yalnızca listelemek içindir.</summary>
    List<Department> GetAllSorted();

    /// <param name="exceptDepartmentId">Düzenlenen departmanın kendisi; yeni kayıtta null.</param>
    bool IsNameTaken(string name, int? exceptDepartmentId);

    int CountActive();
}
