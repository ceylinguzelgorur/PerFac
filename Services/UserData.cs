namespace PerFac.Services;

/// <summary>
/// Personel formundan servise giden bilgiler. Şifre burada yoktur; geçici şifreyi servis verir.
/// </summary>
public record UserData(
    string Username,
    string FirstName,
    string LastName,
    string Email,
    string? Phone,
    int DepartmentId,
    DateTime HireDate);
