using PerFac.Models;

namespace PerFac.Data.Repositories;

/// <summary>
/// Genel depo işlemlerine evraka özel sorguları ve silmeyi ekler. Silme yalnızca buradadır;
/// personel ve departman silinmediği için ortak IRepository'de yer almaz (P2).
/// </summary>
public interface IDocumentRepository : IRepository<Document>
{
    /// <summary>Bir personelin evrakları, en yeni üstte. Yalnızca okumak içindir.</summary>
    List<Document> GetByEmployee(int employeeId);

    /// <summary>Bütün evraklar, sahipleriyle birlikte. Yalnızca listelemek içindir.</summary>
    List<Document> GetAllWithEmployee();

    /// <summary>Evrakı, bağlı olduğu izin talebinin güncel haliyle birlikte okur.</summary>
    Document? GetByIdWithLeave(int id);

    /// <summary>Yeni evrakı ekler ve eskileri siler; ya hepsi olur ya hiçbiri (E3).</summary>
    void AddAndRemoveOld(Document document, List<Document> oldDocuments);

    void Delete(Document document);
}
