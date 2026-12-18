using System.Globalization;
using Microsoft.EntityFrameworkCore;
using PerFac.Models;

namespace PerFac.Data.Repositories;

public class DepartmentRepository : Repository<Department>, IDepartmentRepository
{
    private static readonly CompareInfo TurkishCompare = CultureInfo.GetCultureInfo("tr-TR").CompareInfo;

    public DepartmentRepository(PerFacDbContext context) : base(context)
    {
    }

    public List<Department> GetAllSorted() => DatabaseErrors.Run(() =>
        Context.Departments.AsNoTracking().OrderBy(d => d.Name).ToList());

    // MySQL benzersiz indeksle aynı kuralı uygular ama "ı" ile "I"yı farklı harf sayar;
    // "Yazılım" varken "YAZILIM" eklenmesin diye adlar bir de Türkçe kurallarla karşılaştırılır.
    public bool IsNameTaken(string name, int? exceptDepartmentId) => DatabaseErrors.Run(() =>
    {
        IQueryable<Department> others = Context.Departments.Where(d => d.Id != exceptDepartmentId);
        return others.Any(d => d.Name == name)
               || others.Select(d => d.Name).ToList()
                   .Any(other => TurkishCompare.Compare(other, name, CompareOptions.IgnoreCase) == 0);
    });

    public int CountActive() => DatabaseErrors.Run(() => Context.Departments.Count(d => d.IsActive));
}
