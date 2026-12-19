using PerFac.Data.Repositories;
using PerFac.Exceptions;
using PerFac.Models;

namespace PerFac.Services;

public class DocumentService : IDocumentService
{
    private readonly IDocumentRepository _documents;
    private readonly IUserRepository _users;
    private readonly IDocumentStorage _storage;
    private readonly IAuditService _audit;

    public DocumentService(IDocumentRepository documents, IUserRepository users, IDocumentStorage storage,
        IAuditService audit)
    {
        _documents = documents;
        _users = users;
        _storage = storage;
        _audit = audit;
    }

    public List<Document> GetOwn(User caller) =>
        _documents.GetByEmployee(EmployeeGuard.FindEmployee(_users, caller).Id);

    public List<Document> GetAll(User caller)
    {
        AdminGuard.EnsureAdmin(_users, caller);
        return _documents.GetAllWithEmployee();
    }

    public List<DocumentType> GetMissingTypes(User caller, int employeeId)
    {
        EnsureCanRead(caller, employeeId);
        IEnumerable<DocumentType> uploaded = _documents.GetByEmployee(employeeId).Select(d => d.DocumentType);
        return Enum.GetValues<DocumentType>()
            .Where(type => type != DocumentType.MedicalReport)
            .Except(uploaded)
            .ToList();
    }

    public void Upload(User caller, DocumentType documentType, string sourcePath)
    {
        Employee employee = EmployeeGuard.FindEmployee(_users, caller);
        if (!Enum.IsDefined(documentType)) // E1
            throw new BusinessRuleException("Geçerli bir evrak türü seçin.");

        DocumentFile file = DocumentFile.ReadFrom(sourcePath); // E2
        List<Document> oldDocuments = documentType == DocumentType.MedicalReport
            ? []
            : _documents.GetByEmployee(employee.Id).Where(d => d.DocumentType == documentType).ToList(); // E3

        _storage.SaveWith(file, storedName => // E4
            _documents.AddAndRemoveOld(
                new Document(employee, documentType, file.FileName, storedName), oldDocuments));

        // Yeni evrak kaydedildi; eski dosya silinemezse işlem başarısız sayılmaz.
        foreach (Document old in oldDocuments)
            _storage.TryDelete(old.StoredPath);

        // Dosya adı kişisel bilgi içerebilir; kayda yalnızca evrakın türü yazılır.
        _audit.Record(caller, AuditAction.DocumentUploaded, employee,
            $"{DocumentTypes.GetName(documentType)} evrakı yüklendi"
            + (oldDocuments.Count > 0 ? "; eskisinin yerine geçti." : "."));
    }

    public DocumentFile Read(User caller, int documentId)
    {
        Document document = Find(documentId);
        EnsureCanRead(caller, document.EmployeeId);
        return new DocumentFile(document.FileName, _storage.Read(document.StoredPath));
    }

    public void Delete(User caller, int documentId)
    {
        Employee employee = EmployeeGuard.FindEmployee(_users, caller);
        Document document = Find(documentId);
        if (document.EmployeeId != employee.Id)
            throw NotFound();
        if (document.IsLinkedToApprovedLeave) // E5
            throw new BusinessRuleException("Onaylanmış bir izne bağlı rapor silinemez.");

        // Önce kayıt silinir: tersi olsaydı ve veritabanı hata verseydi, dosyası olmayan bir kayıt kalırdı.
        _documents.Delete(document);
        _audit.Record(caller, AuditAction.DocumentDeleted, employee,
            $"{DocumentTypes.GetName(document.DocumentType)} evrakı silindi.");
        _storage.Delete(document.StoredPath);
    }

    private Document Find(int documentId) => _documents.GetByIdWithLeave(documentId) ?? throw NotFound();

    /// <summary>Admin her evrakı, personel yalnızca kendisininkini okuyabilir (İZ10).</summary>
    private void EnsureCanRead(User caller, int employeeId)
    {
        if (caller.Role == UserRole.Admin)
            AdminGuard.EnsureAdmin(_users, caller);
        else if (EmployeeGuard.FindEmployee(_users, caller).Id != employeeId)
            throw NotFound(); // Başkasının evrakı "yok" sayılır; var olduğu bilgisi bile verilmez.
    }

    private static BusinessRuleException NotFound() => new("Evrak bulunamadı.");
}
