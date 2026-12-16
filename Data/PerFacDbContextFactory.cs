using Microsoft.EntityFrameworkCore.Design;

namespace PerFac.Data;

/// <summary>Yalnızca "dotnet ef" komutları kullanır (migration üretme ve uygulama).</summary>
public class PerFacDbContextFactory : IDesignTimeDbContextFactory<PerFacDbContext>
{
    public PerFacDbContext CreateDbContext(string[] args)
    {
        var configuration = AppConfiguration.Load(Directory.GetCurrentDirectory());
        return new PerFacDbContext(AppConfiguration.CreateDbOptions(configuration));
    }
}
