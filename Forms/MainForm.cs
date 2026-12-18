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
    private static readonly Size MenuIconSize = new(20, 20);

    private readonly IAuthService _authService;
    private readonly IUserService _userService;
    private readonly IDepartmentService _departmentService;
    private readonly ILeaveService _leaveService;
    private readonly IDocumentService _documentService;
    private readonly ILeaveSummaryService _summaryService;
    private readonly User _user;
    private readonly AccordionControl _menu = new();
    private readonly PanelControl _content = new();

    public MainForm(IAuthService authService, IUserService userService, IDepartmentService departmentService,
        ILeaveService leaveService, IDocumentService documentService, ILeaveSummaryService summaryService, User user)
    {
        _authService = authService;
        _userService = userService;
        _departmentService = departmentService;
        _leaveService = leaveService;
        _documentService = documentService;
        _summaryService = summaryService;
        _user = user;

        Text = Ui.AppName;
        ClientSize = new Size(1100, 700);
        MinimumSize = new Size(800, 500);
        StartPosition = FormStartPosition.CenterScreen;

        _content.Dock = DockStyle.Fill;
        _menu.Dock = DockStyle.Left;
        _menu.Width = 220;
        _menu.AllowItemSelection = true;
        _menu.ElementClick += (_, e) => OpenScreen(e.Element);

        // Dock sırası: son eklenen kenara önce yerleşir.
        Controls.Add(_content);
        Controls.Add(_menu);
        Controls.Add(CreateHeader());

        ScaleToScreen();
    }

    /// <summary>Çıkış yap'a basıldıysa true; pencere kapatıldıysa false (G4).</summary>
    public bool LogoutRequested { get; private set; }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Ui.TryRun(this, BuildMenu);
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

        _menu.SelectedElement = _menu.Elements[0];
        OpenScreen(_menu.Elements[0]);
    }

    private void OpenScreen(AccordionControlElement element)
    {
        // Karşılama paneli herkese açıktır, bu yüzden AppScreen listesinde yer almaz.
        if (element.Tag is not AppScreen screen)
        {
            ShowControl(new WelcomeControl(_userService, _departmentService, _leaveService, _user));
            return;
        }

        Ui.TryRun(this, () =>
        {
            _authService.EnsureCanOpen(_user, screen);
            ShowControl(CreateScreen(screen));
        });
    }

    private void ShowControl(Control control)
    {
        foreach (Control old in _content.Controls.Cast<Control>().ToList())
            old.Dispose(); // Dispose, kontrolü panelden de çıkarır.

        control.Dock = DockStyle.Fill;
        _content.Controls.Add(control);
    }

    // Henüz yapılmayan ekran (Profilim) boş yer tutucuyla açılır.
    private Control CreateScreen(AppScreen screen) => screen switch
    {
        AppScreen.Employees => new UsersControl(_userService, _departmentService, _user),
        AppScreen.Departments => new DepartmentsControl(_departmentService, _user),
        AppScreen.LeaveApprovals => new LeaveApprovalsControl(
            _leaveService, _documentService, _summaryService, _user),
        AppScreen.Documents => new DocumentsControl(_documentService, _userService, _user),
        AppScreen.MyLeaves => new MyLeavesControl(_leaveService, _user),
        AppScreen.MyDocuments => new MyDocumentsControl(_documentService, _user),
        _ => new EmptyScreenControl(GetTitle(screen))
    };

    private static string GetTitle(AppScreen screen) => screen switch
    {
        AppScreen.Employees => "Personel",
        AppScreen.Departments => "Departmanlar",
        AppScreen.LeaveApprovals => "İzin onayları",
        AppScreen.Documents => "Evraklar",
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
        AppScreen.MyProfile => AppIcons.Profile,
        AppScreen.MyLeaves => AppIcons.Calendar,
        _ => throw new ArgumentOutOfRangeException(nameof(screen))
    };

    private PanelControl CreateHeader()
    {
        var userLabel = new LabelControl
        {
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None,
            AutoEllipsis = true, // Uzun ad düğmelerin altında kesilmek yerine "..." ile biter.
            Text = $"{_user.FullName} ({Ui.GetRoleName(_user.Role)})"
        };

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

        var header = new PanelControl { Dock = DockStyle.Top, Height = 56, Padding = new Padding(16, 10, 10, 10) };
        header.Controls.Add(userLabel);
        header.Controls.Add(changePasswordButton);
        header.Controls.Add(logoutButton);
        return header;
    }
}
