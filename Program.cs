using System.Globalization;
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
using PerFac.Services.Ai;

namespace PerFac;

internal static class Program
{
    // Program boyunca tek HttpClient kullanılır; her istekte yenisini açmak bağlantı israfıdır.
    private static readonly HttpClient HttpClient = new();

    [STAThread]
    private static void Main()
    {
        // Beklenmeyen bir hata programı kapatmasın, mesaj olarak görünsün.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
            ShowError($"Beklenmeyen bir hata oluştu.\n\n{e.Exception.Message}", MessageBoxButtons.OK);

        // Tarihler ve büyük/küçük harf (ı-I, i-İ) İngilizce Windows'ta da Türkçe kurallarla çalışsın.
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture;

        ApplicationConfiguration.Initialize();
        Ui.Initialize();

        StartupSettings? settings = PrepareDatabaseWithRetry();
        if (settings == null)
            return;

        bool continueWithNewSession;
        do
        {
            // Çıkış yapıldıysa yeni oturum giriş formuyla baştan başlar (G4).
            continueWithNewSession = RunSession(settings);
            DocumentFiles.DeleteTemporaryCopies();
        } while (continueWithNewSession);
    }

    /// <summary>
    /// Bir oturumu baştan sona yürütür. Nesneler burada elle bağlanır:
    /// DbContext → Repository → Service → Form. Çıkış yapıldıysa true döner.
    /// </summary>
    private static bool RunSession(StartupSettings settings)
    {
        using var context = new PerFacDbContext(settings.DbOptions);
        IUserRepository users = new UserRepository(context);
        IDepartmentRepository departments = new DepartmentRepository(context);
        ILeaveRepository leaveRequests = new LeaveRepository(context);
        IDocumentRepository documents = new DocumentRepository(context);
        IDocumentStorage documentStorage = new FileSystemDocumentStorage(settings.DocumentFolder);
        IAuditRepository auditLogs = new AuditRepository(context);
        IAuditService auditService = new AuditService(auditLogs, users);
        IAuthService authService = new AuthService(users);
        IUserService userService = new UserService(users, departments, auditService, settings.TemporaryPassword);
        IDepartmentService departmentService = new DepartmentService(departments, users);
        ILeaveService leaveService = new LeaveService(leaveRequests, users, documentStorage, auditService);
        IDocumentService documentService = new DocumentService(documents, users, documentStorage, auditService);
        ILeaveSummaryService summaryService = new LeaveSummaryService(leaveRequests, users, settings.Assistant);
        IProfileService profileService = new ProfileService(users, departments, leaveRequests);
        IReportService reportService = new ReportService(leaveRequests, users, leaveService);

        using var loginForm = new LoginForm(authService);
        Application.Run(loginForm);
        if (loginForm.AuthenticatedUser == null)
            return false;

        using var mainForm = new MainForm(authService, userService, departmentService, leaveService,
            documentService, summaryService, profileService, reportService, auditService,
            loginForm.AuthenticatedUser);
        Application.Run(mainForm);
        return mainForm.LogoutRequested;
    }

    /// <summary>MySQL kapalıysa program çökmez; kullanıcı düzeltip tekrar deneyebilir (H2).</summary>
    private static StartupSettings? PrepareDatabaseWithRetry()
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
    private static StartupSettings PrepareDatabase()
    {
        IConfiguration configuration = LoadConfiguration();
        var settings = new StartupSettings(
            AppConfiguration.CreateDbOptions(configuration), configuration["Seed:TemporaryPassword"],
            AppConfiguration.GetDocumentFolder(configuration), CreateAssistant(configuration));

        using var context = new PerFacDbContext(settings.DbOptions);
        DatabaseErrors.Run(() =>
        {
            context.Database.Migrate();
            new DbSeeder(context, settings.TemporaryPassword).Seed();
        });
        return settings;
    }

    /// <summary>Anahtar boşsa da aynı nesne kurulur; yedeğe geçme kararını FallbackAiAssistant verir.</summary>
    private static IAiAssistant CreateAssistant(IConfiguration configuration) =>
        new FallbackAiAssistant(
            new GeminiAssistant(HttpClient, configuration["Gemini:ApiKey"], configuration["Gemini:Model"]),
            new RuleBasedAssistant());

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

    private sealed record StartupSettings(DbContextOptions<PerFacDbContext> DbOptions, string? TemporaryPassword,
        string DocumentFolder, IAiAssistant Assistant);
}
