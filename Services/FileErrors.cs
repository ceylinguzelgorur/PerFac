using PerFac.Exceptions;

namespace PerFac.Services;

/// <summary>Dosya hatalarını (disk dolu, dosya kilitli, izin yok) kullanıcının anlayacağı mesaja çevirir.</summary>
public static class FileErrors
{
    public static TResult Run<TResult>(Func<TResult> operation, string errorMessage)
    {
        try
        {
            return operation();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new BusinessRuleException(errorMessage);
        }
    }

    public static void Run(Action operation, string errorMessage) =>
        Run(() =>
        {
            operation();
            return true;
        }, errorMessage);
}
