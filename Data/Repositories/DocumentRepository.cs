using Microsoft.EntityFrameworkCore;
using PerFac.Models;

namespace PerFac.Data.Repositories;

public class DocumentRepository : Repository<Document>, IDocumentRepository
{
    public DocumentRepository(PerFacDbContext context) : base(context)
    {
    }

    public List<Document> GetByEmployee(int employeeId) => DatabaseErrors.Run(() =>
        Context.Documents.AsNoTracking()
            .Include(d => d.LeaveRequest)
            .Where(d => d.EmployeeId == employeeId)
            .OrderByDescending(d => d.UploadedAt).ThenByDescending(d => d.Id)
            .ToList());

    public List<Document> GetAllWithEmployee() => DatabaseErrors.Run(() =>
        Context.Documents.AsNoTracking()
            .Include(d => d.Employee)
            .Include(d => d.LeaveRequest)
            .OrderByDescending(d => d.UploadedAt).ThenByDescending(d => d.Id)
            .ToList());

    public Document? GetByIdWithLeave(int id) => DatabaseErrors.Run(() =>
    {
        // Bellekteki eski kopyalar unutulur; izin bu arada başka bilgisayarda onaylanmış olabilir.
        Context.ChangeTracker.Clear();
        return Context.Documents.Include(d => d.LeaveRequest).FirstOrDefault(d => d.Id == id);
    });

    // SaveChanges, içindeki bütün değişiklikleri tek bir veritabanı işleminde yapar.
    public void AddAndRemoveOld(Document document, List<Document> oldDocuments) => Save(() =>
    {
        // Liste takip edilmeyen kopyalardan oluşur; silme, EF Core'un takip ettiği kayıt üzerinden yapılmalıdır.
        foreach (Document old in oldDocuments)
        {
            if (Context.Documents.Find(old.Id) is { } tracked)
                Context.Documents.Remove(tracked);
        }
        Context.Documents.Add(document);
    });

    public void Delete(Document document) => Save(() => Context.Documents.Remove(document));
}
