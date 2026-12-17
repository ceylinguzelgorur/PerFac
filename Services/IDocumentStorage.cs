namespace PerFac.Services;

/// <summary>
/// Evrak dosyalarının saklandığı yer. Servisler dosyaların diskte mi başka bir yerde mi
/// durduğunu bilmez; yalnızca Save'in verdiği adı kullanır.
/// </summary>
public interface IDocumentStorage
{
    /// <summary>Dosyayı rastgele bir adla saklar ve bu adı döner (E4).</summary>
    string Save(DocumentFile file);

    byte[] Read(string storedName);

    void Delete(string storedName);
}
