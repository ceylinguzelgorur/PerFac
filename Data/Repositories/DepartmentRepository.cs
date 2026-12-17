using Microsoft.EntityFrameworkCore;
using PerFac.Models;

namespace PerFac.Data.Repositories;

public class DepartmentRepository : Repository<Department>, IDepartmentRepository
{
    public DepartmentRepository(PerFacDbContext context) : base(context)
    {
    }

    public List<Department> GetAllSorted() => DatabaseErrors.Run(() =>
        Context.Departments.AsNoTracking().OrderBy(d => d.Name).ToList());

    public bool IsNameTaken(string name, int? exceptDepartmentId) => DatabaseErrors.Run(() =>
        Context.Departments.Any(d => d.Name == name && d.Id != exceptDepartmentId));

    public int CountActive() => DatabaseErrors.Run(() => Context.Departments.Count(d => d.IsActive));
}
