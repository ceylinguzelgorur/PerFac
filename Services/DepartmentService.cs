using PerFac.Data.Repositories;
using PerFac.Exceptions;
using PerFac.Models;

namespace PerFac.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _departments;
    private readonly IUserRepository _users;

    public DepartmentService(IDepartmentRepository departments, IUserRepository users)
    {
        _departments = departments;
        _users = users;
    }

    public List<Department> GetAll(User caller)
    {
        AdminGuard.EnsureAdmin(_users, caller);
        return _departments.GetAllSorted();
    }

    public int CountActive(User caller)
    {
        AdminGuard.EnsureAdmin(_users, caller);
        return _departments.CountActive();
    }

    public void Create(User caller, string name)
    {
        AdminGuard.EnsureAdmin(_users, caller);
        _departments.Add(new Department(ValidateName(name, null)));
    }

    public void Update(User caller, int departmentId, string name)
    {
        AdminGuard.EnsureAdmin(_users, caller);
        Department department = Find(departmentId);
        department.Name = ValidateName(name, departmentId);
        _departments.Update(department);
    }

    public void Deactivate(User caller, int departmentId)
    {
        AdminGuard.EnsureAdmin(_users, caller);
        Department department = Find(departmentId);

        if (_users.HasActiveUsers(departmentId)) // P3
            throw new BusinessRuleException(
                $"\"{department.Name}\" departmanında aktif personel var. "
                + "Önce bu personeli başka departmana taşıyın veya pasife alın.");

        department.Deactivate();
        _departments.Update(department);
    }

    public void Activate(User caller, int departmentId)
    {
        AdminGuard.EnsureAdmin(_users, caller);
        Department department = Find(departmentId);
        department.Activate();
        _departments.Update(department);
    }

    private Department Find(int departmentId) =>
        _departments.GetById(departmentId) ?? throw new BusinessRuleException("Departman bulunamadı.");

    /// <summary>Adı kontrol eder ve baştaki/sondaki boşlukları atılmış halini döner (H1).</summary>
    private string ValidateName(string name, int? exceptDepartmentId)
    {
        name = name.Trim();
        if (name.Length == 0)
            throw new BusinessRuleException("Departman adı boş olamaz.");
        if (name.Length > Department.MaxNameLength)
            throw new BusinessRuleException($"Departman adı en fazla {Department.MaxNameLength} karakter olabilir.");
        if (_departments.IsNameTaken(name, exceptDepartmentId))
            throw new BusinessRuleException($"\"{name}\" adında bir departman zaten var (pasif departmanlar dahil).");
        return name;
    }
}
