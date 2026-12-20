using PerFac.Models;

namespace PerFac.Data.Repositories;

/// <summary>Genel depo işlemlerine kullanıcıya özel sorguları ekler.</summary>
public interface IUserRepository : IRepository<User>
{
    /// <summary>Bütün kullanıcılar, departmanlarıyla birlikte. Yalnızca listelemek içindir.</summary>
    List<User> GetAllWithDepartment();

    /// <param name="exceptUserId">Düzenlenen kullanıcının kendisi; yeni kayıtta null.</param>
    bool IsUsernameTaken(string username, int? exceptUserId);

    /// <param name="exceptUserId">Düzenlenen kullanıcının kendisi; yeni kayıtta null.</param>
    bool IsEmailTaken(string email, int? exceptUserId);

    bool HasActiveUsers(int departmentId);

    int CountActive();

    /// <summary>Şifre talebi bekleyen aktif kullanıcı sayısı.</summary>
    int CountPasswordRequests();
}
