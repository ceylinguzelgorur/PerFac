using Microsoft.EntityFrameworkCore;
using PerFac.Models;

namespace PerFac.Data.Repositories;

/// <summary>Add, GetById, GetAll ve Update'i üst sınıftan miras alır; yalnızca özel sorguları yazar.</summary>
public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(PerFacDbContext context) : base(context)
    {
    }

    // AsNoTracking: liste her açılışta veritabanındaki güncel hali gösterir.
    public List<User> GetAllWithDepartment() => DatabaseErrors.Run(() =>
        Context.Users.AsNoTracking()
            .Include(u => u.Department)
            .OrderBy(u => u.FirstName).ThenBy(u => u.LastName)
            .ToList());

    // Karşılaştırmayı MySQL yapar; böylece benzersiz indeksle aynı büyük/küçük harf kuralı geçerli olur.
    public bool IsUsernameTaken(string username, int? exceptUserId) => DatabaseErrors.Run(() =>
        Context.Users.Any(u => u.Username == username && u.Id != exceptUserId));

    public bool IsEmailTaken(string email, int? exceptUserId) => DatabaseErrors.Run(() =>
        Context.Users.Any(u => u.Email == email && u.Id != exceptUserId));

    public bool HasActiveUsers(int departmentId) => DatabaseErrors.Run(() =>
        Context.Users.Any(u => u.DepartmentId == departmentId && u.IsActive));

    public int CountActive() => DatabaseErrors.Run(() => Context.Users.Count(u => u.IsActive));

    public int CountPasswordRequests() => DatabaseErrors.Run(() =>
        Context.Users.Count(u => u.IsActive && u.PasswordRequestedAt != null));
}
