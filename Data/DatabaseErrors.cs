using MySqlConnector;
using PerFac.Exceptions;

namespace PerFac.Data;

/// <summary>MySQL hatalarını kullanıcının anlayacağı mesaja çevirir (H2).</summary>
public static class DatabaseErrors
{
    public static DatabaseException Translate(Exception exception)
    {
        string message = FindMySqlError(exception) switch
        {
            MySqlErrorCode.UnableToConnectToHost =>
                "Veritabanına bağlanılamadı. MySQL'in çalıştığından emin olup tekrar deneyin.",
            MySqlErrorCode.AccessDenied or MySqlErrorCode.DatabaseAccessDenied =>
                "MySQL kullanıcı adı veya şifresi kabul edilmedi. appsettings.json içindeki bağlantı bilgilerini kontrol edin.",
            MySqlErrorCode.UnknownDatabase =>
                "Veritabanı bulunamadı. appsettings.json içindeki veritabanı adını kontrol edin.",
            _ => "Veritabanı işlemi tamamlanamadı. MySQL bağlantısını kontrol edip tekrar deneyin."
        };
        return new DatabaseException(message, exception);
    }

    private static MySqlErrorCode? FindMySqlError(Exception? exception)
    {
        for (; exception != null; exception = exception.InnerException)
        {
            if (exception is MySqlException mySqlException)
                return mySqlException.ErrorCode;
        }
        return null;
    }
}
