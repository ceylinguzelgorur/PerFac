using DevExpress.XtraEditors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PerFac.Data;
using PerFac.Data.Repositories;
using PerFac.Data.Seed;
using PerFac.Exceptions;
using PerFac.Forms;
using PerFac.Models;
using PerFac.Services;

namespace PerFac;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        // Beklenmeyen bir hata programı kapatmasın, mesaj olarak görünsün.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
            ShowError($"Beklenmeyen bir hata oluştu.\n\n{e.Exception.Message}", MessageBoxButtons.OK);

        ApplicationConfiguration.Initialize();
        Ui.Initialize();

        DbContextOptions<PerFacDbContext>? options = PrepareDatabaseWithRetry();
        if (options == null)
            return;

        while (RunSession(options))
        {
            // Çıkış yapıldı: yeni oturum giriş formuyla baştan başlar (G4).
        }
    }

    /// <summary>
    /// Bir oturumu baştan sona yürütür. Nesneler burada elle bağlanır:
    /// DbContext → Repository → Service → Form. Çıkış yapıldıysa true döner.
    /// </summary>
    private static bool RunSession(DbContextOptions<PerFacDbContext> options)
    {
        using var context = new PerFacDbContext(options);
        IRepository<User> users = new Repository<User>(context);
        IAuthService authService = new AuthService(users);

        using var loginForm = new LoginForm(authService);
        Application.Run(loginForm);
        if (loginForm.AuthenticatedUser == null)
            return false;

        using var mainForm = new MainForm(authService, loginForm.AuthenticatedUser);
        Application.Run(mainForm);
        return mainForm.LogoutRequested;
    }

    /// <summary>MySQL kapalıysa program çökmez; kullanıcı düzeltip tekrar deneyebilir (H2).</summary>
    private static DbContextOptions<PerFacDbContext>? PrepareDatabaseWithRetry()
    {
        while (true)
        {
            try
            {
                return PrepareDatabase();
            }
            catch (Exception ex)
            {
                string message = ex is DatabaseException
                    ? ex.Message
                    : $"Program başlatılamadı.\n\n{ex.Message}";
                if (ShowError(message, MessageBoxButtons.RetryCancel) != DialogResult.Retry)
                    return null;
            }
        }
    }

    /// <summary>Ayarları okur, eksik migration'ları uygular ve veritabanı boşsa başlangıç verisini ekler.</summary>
    private static DbContextOptions<PerFacDbContext> PrepareDatabase()
    {
        IConfiguration configuration = LoadConfiguration();
        DbContextOptions<PerFacDbContext> options = AppConfiguration.CreateDbOptions(configuration);

        using var context = new PerFacDbContext(options);
        DatabaseErrors.Run(() =>
        {
            context.Database.Migrate();
            new DbSeeder(context, configuration["Seed:TemporaryPassword"]).Seed();
        });
        return options;
    }

    private static IConfiguration LoadConfiguration()
    {
        try
        {
            return AppConfiguration.Load(AppContext.BaseDirectory);
        }
        catch (FileNotFoundException)
        {
            throw new InvalidOperationException(
                "appsettings.json bulunamadı. appsettings.example.json dosyasını bu adla kopyalayıp doldurun.");
        }
    }

    private static DialogResult ShowError(string message, MessageBoxButtons buttons) =>
        XtraMessageBox.Show(message, Ui.AppName, buttons, MessageBoxIcon.Error);
}
