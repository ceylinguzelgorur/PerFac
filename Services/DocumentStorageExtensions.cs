using PerFac.Exceptions;

namespace PerFac.Services;

/// <summary>Her IDocumentStorage ile çalışan ortak adımlar.</summary>
internal static class DocumentStorageExtensions
{
    /// <summary>
    /// Dosyayı saklar, sonra verilen veritabanı kaydını yapar. Kayıt başarısız olursa dosyayı geri siler;
    /// böylece diskte sahipsiz dosya kalmaz.
    /// </summary>
    public static void SaveWith(this IDocumentStorage storage, DocumentFile file, Action<string> saveRecord)
    {
        string storedName = storage.Save(file);
        try
        {
            saveRecord(storedName);
        }
        catch
        {
            storage.TryDelete(storedName);
            throw;
        }
    }

    /// <summary>Asıl işlemin sonucunu değiştirmemesi gereken temizlikler için; hata verirse dosya yerinde kalır.</summary>
    public static void TryDelete(this IDocumentStorage storage, string storedName)
    {
        try
        {
            storage.Delete(storedName);
        }
        catch (BusinessRuleException)
        {
            // Sahipsiz kalan dosyaya hiçbir kayıttan ulaşılamaz; kullanıcıyı durdurmaya gerek yok.
        }
    }
}
