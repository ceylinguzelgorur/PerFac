using System.Runtime.InteropServices;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using PerFac.Forms.Controls;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms;

/// <summary>Ana pencere. Soldaki menü, servisin kullanıcıya izin verdiği ekranlardan oluşur.</summary>
public class MainForm : AppForm
{
    private const int SetRedraw = 0x000B; // WM_SETREDRAW

    private static readonly Size MenuIconSize = new(20, 20);

    private readonly IAuthService _authService;
    private readonly IUserService _userService;
    private readonly IDepartmentService _departmentService;
    private readonly ILeaveService _leaveService;
    private readonly IDocumentService _documentService;
    private readonly ILeaveSummaryService _summaryService;
    private readonly IProfileService _profileService;
    private readonly IReportService _reportService;
    private readonly IAuditService _auditService;
    private readonly User _user;
    private readonly GlassMenu _menu = new();
    private readonly BackdropPanel _content = new() { Dock = DockStyle.Fill };
    private readonly Bitmap _avatar;

    public MainForm(IAuthService authService, IUserService userService, IDepartmentService departmentService,
        ILeaveService leaveService, IDocumentService documentService, ILeaveSummaryService summaryService,
        IProfileService profileService, IReportService reportService, IAuditService auditService, User user)
    {
        _authService = authService;
        _userService = userService;
        _departmentService = departmentService;
        _leaveService = leaveService;
        _documentService = documentService;
        _summaryService = summaryService;
        _profileService = profileService;
        _reportService = reportService;
        _auditService = auditService;
        _user = user;
        _avatar = Avatars.Create(user, 80); // Yüksek ekran ölçeğinde de net kalsın diye büyük çizilir.

        Text = Ui.AppName;
        ClientSize = new Size(1100, 700);
        MinimumSize = new Size(900, 560);
        StartPosition = FormStartPosition.CenterScreen;

        PrepareMenu();
        _menu.ElementClick += (_, e) => OpenScreen(e.Element);

        // Dock sırası: son eklenen kenara önce yerleşir.
        Controls.Add(_content);
        Controls.Add(_menu);
        Controls.Add(CreateHeader());

        ScaleToScreen();
    }

    /// <summary>Çıkış yap'a basıldıysa true; pencere kapatıldıysa false (G4).</summary>
    public bool LogoutRequested { get; private set; }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _avatar.Dispose();
        base.Dispose(disposing);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Ui.TryRun(this, BuildMenu);
    }

    /// <summary>Menü, sol üstteki düğmeyle simge şeridine daralır; içerik alanı genişler.</summary>
    private void PrepareMenu()
    {
        _menu.Dock = DockStyle.Left;
        _menu.Width = 220;
        _menu.ViewType = AccordionControlViewType.HamburgerMenu;
        _menu.OptionsHamburgerMenu.DisplayMode = AccordionControlDisplayMode.Inline;
        _menu.ScrollBarMode = ScrollBarMode.Auto;
        _menu.AllowItemSelection = true;
        _menu.AllowGlyphSkinning = DefaultBoolean.True; // Simgeler de menü yazısının rengini alır.
        _menu.Appearance.Item.Normal.ForeColor = AppTheme.Text;
        _menu.Appearance.Item.Normal.FontSizeDelta = 1;
        _menu.Appearance.Item.Hovered.FontSizeDelta = 1;
        _menu.Appearance.Item.Hovered.BackColor = AppTheme.HoverRow;
        _menu.Appearance.Item.Hovered.ForeColor = AppTheme.Heading;
        _menu.Appearance.Item.Pressed.BackColor = AppTheme.Accent;
        _menu.Appearance.Item.Pressed.ForeColor = AppTheme.BadgeText; // Turuncunun üstünde koyu yazı okunur.
        _menu.Appearance.Item.Pressed.FontStyleDelta = FontStyle.Bold;
    }

    private void BuildMenu()
    {
        _menu.Elements.Add(new AccordionControlElement(ElementStyle.Item)
        {
            Text = "Ana sayfa",
            ImageOptions = { SvgImage = AppIcons.Home, SvgImageSize = MenuIconSize }
        });

        foreach (AppScreen screen in _authService.GetAllowedScreens(_user))
        {
            _menu.Elements.Add(new AccordionControlElement(ElementStyle.Item)
            {
                Text = GetTitle(screen),
                Tag = screen,
                ImageOptions = { SvgImage = GetIcon(screen), SvgImageSize = MenuIconSize }
            });
        }

        // Menü düğmesinin durduğu üst şerit saydam olamaz; bu yüzden üstüne aynı cam zemin çizilir.
        _menu.Header.Paint += (_, e) => PaintMenuHeader(e, _menu.Header);

        _menu.SelectedElement = _menu.Elements[0];
        OpenScreen(_menu.Elements[0]);
    }

    /// <summary>Cam zemin ve üç çizgili menü simgesi. Düğmenin kendisi altta durur, tıklama ona gider.</summary>
    private static void PaintMenuHeader(PaintEventArgs e, Control header)
    {
        GlassMenu.PaintGlass(header, e);
        float scale = header.DeviceDpi / 96F;
        float middle = header.Height / 2F;
        using var pen = new Pen(AppTheme.Text, 1.6F * scale);
        for (int line = -1; line <= 1; line++)
            e.Graphics.DrawLine(pen, 16 * scale, middle + line * 5 * scale, 33 * scale, middle + line * 5 * scale);
    }

    private void OpenScreen(AccordionControlElement element)
    {
        // Karşılama paneli herkese açıktır, bu yüzden AppScreen listesinde yer almaz.
        if (element.Tag is not AppScreen screen)
        {
            ShowControl(new WelcomeControl(_userService, _departmentService, _leaveService, _profileService, _user,
                OpenFromCard, OpenReport));
            return;
        }

        Ui.TryRun(this, () =>
        {
            _authService.EnsureCanOpen(_user, screen);
            ShowControl(CreateScreen(screen));
        });
    }

    /// <summary>Panodaki ya da profildeki karta basılınca menüdeki aynı ekran açılır; yetki kontrolü OpenScreen'dedir.</summary>
    private void OpenFromCard(AppScreen screen)
    {
        AccordionControlElement? element = _menu.Elements.FirstOrDefault(e => screen.Equals(e.Tag));
        if (element == null)
            return;

        _menu.SelectedElement = element;
        OpenScreen(element);
    }

    /// <summary>Ana sayfadaki rapor kartı: Raporlar ekranı seçilen raporla açılır.</summary>
    private void OpenReport(ReportKind report) => Ui.TryRun(this, () =>
    {
        _authService.EnsureCanOpen(_user, AppScreen.Reports);
        _menu.SelectedElement = _menu.Elements.First(e => AppScreen.Reports.Equals(e.Tag));
        ShowControl(new ReportsControl(_reportService, _user, report));
    });

    private void ShowControl(Control control)
    {
        // Eski ekran silinip yenisi kurulurken ara hâller çizilmez; sonuç tek seferde görünür.
        SendMessage(_content.Handle, SetRedraw, 0, 0);
        try
        {
            foreach (Control old in _content.Controls.Cast<Control>().ToList())
                old.Dispose(); // Dispose, kontrolü panelden de çıkarır.

            control.Dock = DockStyle.Fill;
            _content.Controls.Add(control);
        }
        finally
        {
            SendMessage(_content.Handle, SetRedraw, 1, 0);
            _content.Invalidate(true);
        }
    }

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr window, int message, nint wParam, nint lParam);

    private Control CreateScreen(AppScreen screen) => screen switch
    {
        AppScreen.Employees => new UsersControl(
            _userService, _departmentService, _leaveService, _profileService, _user),
        AppScreen.Departments => new DepartmentsControl(_departmentService, _user),
        AppScreen.LeaveApprovals => new LeaveApprovalsControl(
            _leaveService, _documentService, _summaryService, _user),
        AppScreen.Documents => new DocumentsControl(_documentService, _userService, _user),
        AppScreen.Reports => new ReportsControl(_reportService, _user),
        AppScreen.AuditLog => new AuditLogControl(_auditService, _userService, _user),
        AppScreen.MyLeaves => new MyLeavesControl(_leaveService, _user),
        AppScreen.MyDocuments => new MyDocumentsControl(_documentService, _user),
        AppScreen.MyProfile => new ProfileControl(_profileService, _leaveService, _user, OpenFromCard),
        _ => throw new ArgumentOutOfRangeException(nameof(screen))
    };

    private static string GetTitle(AppScreen screen) => screen switch
    {
        AppScreen.Employees => "Personeller",
        AppScreen.Departments => "Departmanlar",
        AppScreen.LeaveApprovals => "İzin onayları",
        AppScreen.Documents => "Evraklar",
        AppScreen.Reports => "Raporlar",
        AppScreen.AuditLog => "Denetim kaydı",
        AppScreen.MyProfile => "Profilim",
        AppScreen.MyLeaves => "İzinlerim",
        AppScreen.MyDocuments => "Evraklarım",
        _ => throw new ArgumentOutOfRangeException(nameof(screen))
    };

    private static SvgImage GetIcon(AppScreen screen) => screen switch
    {
        AppScreen.Employees => AppIcons.Employees,
        AppScreen.Departments => AppIcons.Departments,
        AppScreen.LeaveApprovals => AppIcons.Approvals,
        AppScreen.Documents or AppScreen.MyDocuments => AppIcons.Documents,
        AppScreen.Reports => AppIcons.Reports,
        AppScreen.AuditLog => AppIcons.AuditLog,
        AppScreen.MyProfile => AppIcons.Profile,
        AppScreen.MyLeaves => AppIcons.Calendar,
        _ => throw new ArgumentOutOfRangeException(nameof(screen))
    };

    private GlassStrip CreateHeader()
    {
        var avatar = new PictureBox
        {
            Dock = DockStyle.Left,
            Width = 40,
            SizeMode = PictureBoxSizeMode.Zoom,
            Image = _avatar
        };
        var userLabel = new LabelControl
        {
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None,
            AutoEllipsis = true, // Uzun ad düğmelerin altında kesilmek yerine "..." ile biter.
            Padding = new Padding(10, 0, 10, 0),
            Text = $"{_user.FullName} ({Ui.GetRoleName(_user.Role)})"
        };
        userLabel.Appearance.FontSizeDelta = 1;
        userLabel.Appearance.FontStyleDelta = FontStyle.Bold;
        userLabel.Appearance.ForeColor = AppTheme.Heading;

        var changePasswordButton = new SimpleButton { Text = "Şifre değiştir", Dock = DockStyle.Right, Width = 140 };
        Ui.SetIcon(changePasswordButton, AppIcons.Key);
        changePasswordButton.Click += (_, _) =>
        {
            using var form = new ChangePasswordForm(_authService, _user);
            form.ShowDialog(this);
        };

        var logoutButton = new SimpleButton { Text = "Çıkış yap", Dock = DockStyle.Right, Width = 120 };
        Ui.SetIcon(logoutButton, AppIcons.Logout);
        logoutButton.Click += (_, _) =>
        {
            LogoutRequested = true;
            Close();
        };

        var header = new GlassStrip
        {
            Dock = DockStyle.Top,
            Height = 60,
            Padding = new Padding(14, 10, 14, 10)
        };
        header.Controls.Add(userLabel);
        header.Controls.Add(avatar);
        header.Controls.Add(changePasswordButton);
        header.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 8 }); // İki düğmenin arası
        header.Controls.Add(logoutButton);
        return header;
    }
}
