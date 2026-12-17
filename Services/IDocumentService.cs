using PerFac.Models;

namespace PerFac.Services;

/// <summary>
/// Evrak işlemleri sözleşmesi. Personel yalnızca kendi evraklarına erişir (İZ10), Admin hepsini okur;
/// yetkisi olmayan çağrıda BusinessRuleException fırlatılır.
/// </summary>
public interface IDocumentService
{
    List<Document> GetOwn(User caller);

    /// <summary>Bütün personelin evrakları; yalnızca Admin görebilir.</summary>
    List<Document> GetAll(User caller);

    /// <summary>Personelin henüz yüklemediği türler. Rapor yalnızca hastalıkta gerektiği için eksik sayılmaz.</summary>
    List<DocumentType> GetMissingTypes(User caller, int employeeId);

    /// <summary>Personelin kendi evrakını yükler; rapor dışındaki türlerde eskisinin yerine geçer (E1-E4).</summary>
    void Upload(User caller, DocumentType documentType, string sourcePath);

    /// <summary>Evrakın dosyasını açmak veya indirmek için okur.</summary>
    DocumentFile Read(User caller, int documentId);

    /// <summary>Personelin kendi evrakını siler; onaylı izne bağlı rapor silinemez (E5).</summary>
    void Delete(User caller, int documentId);
}
