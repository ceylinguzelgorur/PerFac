using PerFac.Models;

namespace PerFac.Data.Seed;

/// <summary>
/// Boş veritabanına başlangıç verisini ekler. Şifre appsettings.json'dan gelir, kodda yazılı değildir.
/// </summary>
public class DbSeeder
{
    private readonly PerFacDbContext _context;
    private readonly string? _temporaryPassword;

    public DbSeeder(PerFacDbContext context, string? temporaryPassword)
    {
        _context = context;
        _temporaryPassword = temporaryPassword;
    }

    public void Seed()
    {
        if (_context.Users.Any())
            return;

        if (string.IsNullOrWhiteSpace(_temporaryPassword))
            throw new InvalidOperationException(
                "İlk kullanıcıları oluşturmak için appsettings.json içindeki Seed:TemporaryPassword alanını doldurun.");

        // Ya hepsi eklenir ya hiçbiri; yarım kalan başlangıç verisi oluşmaz.
        using var transaction = _context.Database.BeginTransaction();

        var management = new Department("Yönetim");
        var software = new Department("Yazılım");

        var admin = new Admin("admin", HashPassword(), "Sistem", "Yöneticisi",
            "admin@perfac.example", management, new DateTime(2020, 1, 6));
        var ayse = new Employee("ayse.yilmaz", HashPassword(), "Ayşe", "Yılmaz",
            "ayse.yilmaz@perfac.example", software, new DateTime(2022, 3, 14));
        var mehmet = new Employee("mehmet.demir", HashPassword(), "Mehmet", "Demir",
            "mehmet.demir@perfac.example", software, new DateTime(2023, 9, 4));
        var zeynep = new Employee("zeynep.kaya", HashPassword(), "Zeynep", "Kaya",
            "zeynep.kaya@perfac.example", management, new DateTime(2024, 6, 3));

        _context.Users.AddRange(admin, ayse, mehmet, zeynep);
        _context.SaveChanges(); // İzin kararında adminin Id'si gerektiği için önce kullanıcılar kaydedilir.

        // Yıllık izin geçmişe istenemediği için (İZ2) örnek tarihler gelecek yıldan seçilir.
        // Hastalık izni rapor dosyası olmadan var olamaz (İZ7); bu yüzden örnek veride yoktur.
        int year = DateTime.Today.Year + 1;
        var approved = new AnnualLeave(ayse, new DateTime(year, 1, 11), new DateTime(year, 1, 15), "Aile ziyareti");
        approved.Approve(admin);

        var pending = new AnnualLeave(ayse, new DateTime(year, 2, 8), new DateTime(year, 2, 10), "Kişisel işler");

        var rejected = new AnnualLeave(mehmet, new DateTime(year, 3, 1), new DateTime(year, 3, 10), "Tatil");
        rejected.Reject(admin, "Bu tarihlerde proje teslimi var.");

        var secondPending = new AnnualLeave(mehmet, new DateTime(year, 4, 12), new DateTime(year, 4, 16), "Taşınma");

        var cancelled = new AnnualLeave(zeynep, new DateTime(year, 5, 3), new DateTime(year, 5, 5), "Tatil");
        cancelled.Cancel();

        _context.LeaveRequests.AddRange(approved, pending, rejected, secondPending, cancelled);
        _context.SaveChanges();

        transaction.Commit();
    }

    private string HashPassword() => BCrypt.Net.BCrypt.HashPassword(_temporaryPassword);
}
