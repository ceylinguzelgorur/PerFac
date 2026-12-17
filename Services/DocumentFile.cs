using PerFac.Exceptions;

namespace PerFac.Services;

/// <summary>
/// Bir evrak dosyasının adı ve içeriği. Kuralları yapıcı metot kontrol eder;
/// bu yüzden geçersiz türde veya çok büyük bir DocumentFile nesnesi var olamaz (E2).
/// </summary>
public sealed class DocumentFile
{
    public const int MaxSizeInMegabytes = 10;

    private const int MaxSizeInBytes = MaxSizeInMegabytes * 1024 * 1024;

    // Her türün dosya başındaki sabit baytları. Uzantısı değiştirilmiş bir dosya bunlarla yakalanır.
    private static readonly Dictionary<string, byte[]> SignaturesByExtension = new()
    {
        [".pdf"] = "%PDF-"u8.ToArray(),
        [".jpg"] = [0xFF, 0xD8, 0xFF],
        [".jpeg"] = [0xFF, 0xD8, 0xFF],
        [".png"] = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]
    };

    public DocumentFile(string fileName, byte[] content)
    {
        FileName = Path.GetFileName(fileName);
        Extension = GetAllowedExtension(fileName);
        EnsureSize(content.Length);
        if (!content.AsSpan().StartsWith(SignaturesByExtension[Extension]))
            throw new BusinessRuleException(
                "Dosyanın içeriği uzantısıyla uyuşmuyor. Geçerli bir PDF, JPG veya PNG dosyası seçin.");
        Content = content;
    }

    /// <summary>Kullanıcının gördüğü ad; diskteki yol bundan oluşturulmaz (E4).</summary>
    public string FileName { get; }

    /// <summary>Küçük harfli uzantı; yalnızca izin verilen türlerden biri olabilir.</summary>
    public string Extension { get; }

    public byte[] Content { get; }

    /// <summary>Kullanıcının seçtiği dosyayı okur. Tür ve boyut, dosya belleğe alınmadan önce kontrol edilir.</summary>
    public static DocumentFile ReadFrom(string path)
    {
        GetAllowedExtension(path);
        byte[] content = FileErrors.Run(() =>
        {
            EnsureSize(new FileInfo(path).Length);
            return File.ReadAllBytes(path);
        }, "Seçilen dosya okunamadı. Dosyanın yerinde olduğundan ve başka bir programda açık olmadığından emin olun.");
        return new DocumentFile(path, content);
    }

    private static string GetAllowedExtension(string fileName)
    {
        string extension = Path.GetExtension(fileName).ToLowerInvariant();
        return SignaturesByExtension.ContainsKey(extension)
            ? extension
            : throw new BusinessRuleException("Yalnızca PDF, JPG ve PNG dosyaları yüklenebilir.");
    }

    private static void EnsureSize(long size)
    {
        if (size > MaxSizeInBytes)
            throw new BusinessRuleException($"Dosya en fazla {MaxSizeInMegabytes} MB olabilir.");
    }
}
