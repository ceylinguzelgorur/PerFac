namespace PerFac.Exceptions;

/// <summary>
/// Veritabanına ulaşılamadığında fırlatılır. Asıl hata InnerException'da durur, mesajı kullanıcıya gösterilebilir.
/// </summary>
public class DatabaseException : Exception
{
    public DatabaseException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
