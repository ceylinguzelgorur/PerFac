using PerFac.Exceptions;

namespace PerFac.Models;

public class Department
{
    public const int MaxNameLength = 100;

    private string _name = string.Empty;

    // EF Core nesneyi veritabanından okurken bu kurucuyu kullanır.
    private Department()
    {
    }

    public Department(string name)
    {
        Name = name;
    }

    public int Id { get; private set; }

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new BusinessRuleException("Departman adı boş olamaz.");
            _name = value.Trim();
        }
    }

    public bool IsActive { get; private set; } = true;

    public List<User> Users { get; private set; } = new();

    public void Activate() => IsActive = true;

    /// <summary>Departman silinmez, pasife alınır. Aktif personel kontrolü (P3) serviste yapılır.</summary>
    public void Deactivate() => IsActive = false;
}
