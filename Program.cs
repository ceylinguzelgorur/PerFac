using DevExpress.XtraEditors;
using Microsoft.EntityFrameworkCore;
using PerFac.Data;
using PerFac.Data.Seed;
using PerFac.Forms;

namespace PerFac;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            PrepareDatabase();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Veritabanı hazırlanamadı.\n\n{ex.Message}", "PerFac",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new MainForm());
    }

    /// <summary>Eksik migration'ları uygular ve veritabanı boşsa başlangıç verisini ekler.</summary>
    private static void PrepareDatabase()
    {
        var configuration = AppConfiguration.Load(AppContext.BaseDirectory);
        using var context = new PerFacDbContext(AppConfiguration.CreateDbOptions(configuration));
        context.Database.Migrate();
        new DbSeeder(context, configuration["Seed:TemporaryPassword"]).Seed();
    }
}
