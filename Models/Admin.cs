namespace PerFac.Models;

public class Admin : User
{
    private Admin() : base(UserRole.Admin)
    {
    }

    public Admin(string username, string passwordHash, string firstName, string lastName,
        string email, Department department, DateTime hireDate)
        : base(UserRole.Admin, username, passwordHash, firstName, lastName, email, department, hireDate)
    {
    }
}
