namespace PerFac.Exceptions;

/// <summary>
/// Yapay zekâ servisi cevap veremediğinde fırlatılır. Mesajı kısa bir nedendir ve kullanıcıya gösterilir;
/// bu yüzden API anahtarı ya da sunucudan gelen ham metin hiçbir zaman yazılmaz.
/// </summary>
public class AiServiceException : Exception
{
    public AiServiceException(string message) : base(message)
    {
    }
}
