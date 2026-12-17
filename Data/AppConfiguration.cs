using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace PerFac.Data;

/// <summary>appsettings.json dosyasını okur. Şifre ve bağlantı dizesi kodda yazılı değildir.</summary>
public static class AppConfiguration
{
    // Sürüm sabit verilir; böylece migration üretirken veritabanına bağlanmak gerekmez.
    private static readonly MySqlServerVersion ServerVersion = new(new Version(8, 0, 46));

    public static IConfiguration Load(string folder) =>
        new ConfigurationBuilder()
            .SetBasePath(folder)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

    public static DbContextOptions<PerFacDbContext> CreateDbOptions(IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("PerFac")
            ?? throw new InvalidOperationException("appsettings.json içinde ConnectionStrings:PerFac bulunamadı.");

        return new DbContextOptionsBuilder<PerFacDbContext>()
            .UseMySql(connectionString, ServerVersion)
            .Options;
    }

    /// <summary>Evrak dosyalarının klasörü. Storage:Path boşsa kullanıcının AppData klasörü kullanılır.</summary>
    public static string GetDocumentFolder(IConfiguration configuration)
    {
        string? folder = configuration["Storage:Path"];
        if (string.IsNullOrWhiteSpace(folder))
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PerFac", "Evraklar");

        // Göreli yol, programın nereden açıldığına göre değişirdi ve dosyalar kaybolmuş görünürdü.
        return Path.IsPathFullyQualified(folder)
            ? folder
            : throw new InvalidOperationException(
                "appsettings.json içindeki Storage:Path tam bir klasör yolu olmalı (ör. D:\\PerFacEvraklar).");
    }
}
