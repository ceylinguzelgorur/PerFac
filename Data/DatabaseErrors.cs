using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using PerFac.Exceptions;

namespace PerFac.Data;

/// <summary>MySQL hatalarını kullanıcının anlayacağı mesaja çevirir (H2).</summary>
public static class DatabaseErrors
{
    /// <summary>Veritabanı işini çalıştırır; hata olursa üst katmanların tanıdığı DatabaseException'a çevirir.</summary>
    public static TResult Run<TResult>(Func<TResult> operation)
    {
        try
        {
            return operation();
        }
        // EF Core bağlantı hatasını bazen InvalidOperationException içine sarar.
        catch (Exception ex) when (ex is DbException or DbUpdateException
                                   || ex is InvalidOperationException && ex.InnerException is DbException)
        {
            throw Translate(ex);
        }
    }

    public static void Run(Action operation) =>
        Run(() =>
        {
            operation();
            return true;
        });

    private static DatabaseException Translate(Exception exception)
    {
        string message = FindMySqlError(exception) switch
        {
            MySqlErrorCode.UnableToConnectToHost =>
                "Veritabanına bağlanılamadı. MySQL'in çalıştığından emin olup tekrar deneyin.",
            MySqlErrorCode.AccessDenied or MySqlErrorCode.DatabaseAccessDenied =>
                "MySQL kullanıcı adı veya şifresi kabul edilmedi. appsettings.json içindeki bağlantı bilgilerini kontrol edin.",
            MySqlErrorCode.UnknownDatabase =>
                "Veritabanı bulunamadı. appsettings.json içindeki veritabanı adını kontrol edin.",
            MySqlErrorCode.DuplicateKeyEntry =>
                "Bu bilgilerle kayıtlı başka bir kayıt var. Listeyi yenileyip tekrar deneyin.",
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
