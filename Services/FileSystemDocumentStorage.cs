using PerFac.Exceptions;

namespace PerFac.Services;

/// <summary>Evrakları ayarlarda belirtilen klasörde, GUID adlı dosyalar olarak saklar.</summary>
public class FileSystemDocumentStorage : IDocumentStorage
{
    private readonly string _folder;

    public FileSystemDocumentStorage(string folder)
    {
        _folder = folder;
    }

    public string Save(DocumentFile file)
    {
        // Ad kullanıcıdan gelmez; uzantı da DocumentFile'ın izin verdiği türlerden biridir.
        string storedName = $"{Guid.NewGuid():N}{file.Extension}";
        FileErrors.Run(() =>
        {
            Directory.CreateDirectory(_folder);
            File.WriteAllBytes(GetPath(storedName), file.Content);
        }, "Dosya kaydedilemedi. Evrak klasörüne yazılabildiğinden ve diskte yer olduğundan emin olun.");
        return storedName;
    }

    public byte[] Read(string storedName) =>
        FileErrors.Run(() => File.ReadAllBytes(GetPath(storedName)),
            "Evrak dosyası bulunamadı veya okunamadı. Dosya bu bilgisayardaki evrak klasöründe olmayabilir.");

    public void Delete(string storedName) =>
        FileErrors.Run(() =>
        {
            string path = GetPath(storedName);
            if (File.Exists(path))
                File.Delete(path);
        }, "Evrakın dosyası diskten silinemedi.");

    /// <summary>
    /// Yalnızca Save'in ürettiği biçimdeki adları kabul eder. Böylece veritabanına "..\" içeren
    /// bir ad yazılmış olsa bile klasörün dışına çıkılamaz.
    /// </summary>
    private string GetPath(string storedName)
    {
        bool isGenerated = Path.GetFileName(storedName) == storedName
                           && Guid.TryParseExact(Path.GetFileNameWithoutExtension(storedName), "N", out _);
        return isGenerated
            ? Path.Combine(_folder, storedName)
            : throw new BusinessRuleException("Evrak dosyasının kaydı geçersiz.");
    }
}
