using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms.Controls;

/// <summary>
/// Ana sayfa panosu. Admin genel sayıları, yaklaşan izinleri, kalan izin grafiğini ve
/// rapor kısayollarını; personel yalnızca kendi izin bilgilerini görür.
/// </summary>
public class WelcomeControl : ScreenControl
{
    private const int MaxTilesInNarrowRow = 3;
    private const int TileRowHeight = 98; // %100 ölçekte bir kutu ve altındaki boşluk

    private readonly IUserService _userService;
    private readonly IDepartmentService _departmentService;
    private readonly ILeaveService _leaveService;
    private readonly IProfileService _profileService;
    private readonly User _user;
    private readonly Action<AppScreen> _openScreen;
    private readonly Action<ReportKind> _openReport;
    private readonly BackdropPanel _body = new() { Dock = DockStyle.Fill, Padding = new Padding(14, 0, 14, 10) };
    private readonly TileControl _tiles = new()
    {
        Dock = DockStyle.Top,
        Height = 110,
        ItemSize = 92,
        IndentBetweenItems = 14,
        Padding = new Padding(24, 8, 24, 8),
        AllowDrag = false,
        AnimateArrival = false, // Kartlar beklemeden görünsün.
        AllowItemHover = true,
        HorizontalContentAlignment = DevExpress.Utils.HorzAlignment.Near,
        VerticalContentAlignment = DevExpress.Utils.VertAlignment.Top
    };
    private readonly TileGroup _group = new();
    private readonly List<Bitmap> _icons = [];
    private int _tileRowCount = 1;
    private bool _isScaled;
    private TableLayoutPanel? _cards;

    /// <param name="openScreen">Karta basılınca ilgili ekranı açar; yetkiyi ana pencere yine servise sorar.</param>
    /// <param name="openReport">Rapor kartına basılınca o raporu açar.</param>
    public WelcomeControl(IUserService userService, IDepartmentService departmentService,
        ILeaveService leaveService, IProfileService profileService, User user, Action<AppScreen> openScreen,
        Action<ReportKind> openReport)
    {
        _userService = userService;
        _departmentService = departmentService;
        _leaveService = leaveService;
        _profileService = profileService;
        _user = user;
        _openScreen = openScreen;
        _openReport = openReport;

        _tiles.Groups.Add(_group);
        AutoScroll = true; // Küçük pencerede kartlar ezilmek yerine ekran kaydırılır (bkz. ArrangeCards).

        // Dock sırası: son eklenen en üste yerleşir.
        Controls.Add(_body);
        Controls.Add(_tiles);
        LabelControl date = Ui.CreateText($"{DateTime.Today:d MMMM yyyy dddd}", 0, 26, AppTheme.MutedText);
        LabelControl greeting = Ui.CreateText($"Hoş geldiniz, {user.FullName}", 9, 48, AppTheme.Heading);
        date.Padding = greeting.Padding = new Padding(24, 0, 24, 0);
        Controls.Add(date);
        Controls.Add(greeting);
    }

    protected override void OnLoad(EventArgs e)
    {
        Ui.TryRun(this, _user.Role == UserRole.Admin ? ShowAdminBoard : ShowEmployeeBoard);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        base.OnLoad(e);
        _isScaled = true;
        ArrangeCards();
    }

    // Odak listeye gidince ekran kendiliğinden aşağı kaymasın; kaydırmayı yalnızca kullanıcı yapar.
    protected override Point ScrollToControl(Control activeControl) => AutoScrollPosition;

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        ArrangeCards();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
            _icons.ForEach(i => i.Dispose());
    }

    /// <summary>İki ana kart geniş pencerede yan yana, dar pencerede alt alta durur.</summary>
    private void ArrangeCards()
    {
        // Ölçekten önce verilen yükseklik ölçeklenince ikinci kez büyürdü.
        if (_cards == null || !_isScaled)
            return;

        bool isNarrow = Width < LogicalToDeviceUnits(760);
        ArrangeTiles(isNarrow);
        int height = !isNarrow ? 620 : _user.Role == UserRole.Admin ? 900 : 640;
        AutoScrollMinSize = new Size(0, LogicalToDeviceUnits(height + (_tileRowCount - 1) * TileRowHeight));
        if (_cards.ColumnCount == (isNarrow ? 1 : 2))
            return;

        _cards.SuspendLayout();
        _cards.ColumnStyles.Clear();
        _cards.RowStyles.Clear();
        _cards.ColumnCount = isNarrow ? 1 : 2;
        _cards.RowCount = isNarrow ? 2 : 1;
        for (int i = 0; i < 2; i++)
        {
            _cards.SetCellPosition(_cards.Controls[i],
                isNarrow ? new TableLayoutPanelCellPosition(0, i) : new TableLayoutPanelCellPosition(i, 0));
            if (isNarrow)
                _cards.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            else
                _cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        }
        if (isNarrow)
            _cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        else
            _cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        _cards.ResumeLayout();
    }

    /// <summary>Şifre talebi kutusu da varsa dört kutu dar pencereye sığmaz; iki sıraya bölünür.</summary>
    private void ArrangeTiles(bool isNarrow)
    {
        int rowCount = isNarrow && _group.Items.Count > MaxTilesInNarrowRow ? 2 : 1;
        if (rowCount == _tileRowCount)
            return;

        _tiles.Height += LogicalToDeviceUnits((rowCount - _tileRowCount) * TileRowHeight);
        _tiles.RowCount = rowCount;
        _tileRowCount = rowCount;
    }

    private void ShowAdminBoard()
    {
        int year = DateTime.Today.Year;
        AddTile("Bekleyen izin talebi", _leaveService.CountPending(_user).ToString(), AppIcons.Pending,
            AppTheme.Warning, AppScreen.LeaveApprovals);
        AddTile("Aktif personel", _userService.CountActive(_user).ToString(), AppIcons.Employees,
            AppTheme.Accent, AppScreen.Employees);
        AddTile("Aktif departman", _departmentService.CountActive(_user).ToString(), AppIcons.Departments,
            AppTheme.Success, AppScreen.Departments);

        int passwordRequests = _userService.CountPasswordRequests(_user);
        if (passwordRequests > 0) // Nadir bir iş; bekleyen yokken yer kaplamasın.
        {
            AddTile("Şifre talebi", passwordRequests.ToString(), AppIcons.Key, AppTheme.Danger, AppScreen.Employees);
            _tiles.ItemSize = 84; // Dördüncü kutu varsayılan pencerede de aynı sıraya sığsın.
        }

        List<EmployeeBalance> balances = _leaveService.GetAllBalances(_user, year);
        // Dock sırası: son eklenen en alta yerleşir.
        _body.Controls.Add(_cards = CreateColumns(
            new UpcomingLeavesCard(GetAllRequests(balances), r => GetName(balances, r), ShowPersonCard),
            new BalanceChartCard(balances, year)));
        _body.Controls.Add(CreateReportLinks());
    }

    private void ShowEmployeeBoard()
    {
        int year = DateTime.Today.Year;
        LeaveBalance balance = _leaveService.GetOwnBalance(_user, year);
        List<LeaveRequest> requests = _leaveService.GetOwnRequests(_user);

        AddTile($"{year} kalan izin günü", balance.RemainingDays.ToString(), AppIcons.Calendar,
            AppTheme.Accent, AppScreen.MyLeaves);
        AddTile("Bekleyen talebim", requests.Count(r => r.Status == LeaveStatus.Pending).ToString(),
            AppIcons.Pending, AppTheme.Warning, AppScreen.MyLeaves);
        AddTile("Onaylanan talebim", requests.Count(r => r.Status == LeaveStatus.Approved).ToString(),
            AppIcons.Approvals, AppTheme.Success, AppScreen.MyLeaves);

        var usage = new BackdropPanel { Dock = DockStyle.Fill };
        usage.Controls.Add(new LeaveUsageCard(balance, _leaveService.GetOwnBalance(_user, year + 1)) { Dock = DockStyle.Top });
        _body.Controls.Add(_cards = CreateColumns(
            new UpcomingLeavesCard(requests, r => $"{r.DayCount} gün izin",
                _ => _openScreen(AppScreen.MyLeaves)),
            usage));
    }

    /// <summary>Aktif personelin talepleri. Servis kişi kartının verisini kişi kişi verdiği için tek tek okunur.</summary>
    private List<LeaveRequest> GetAllRequests(List<EmployeeBalance> balances) =>
        balances.SelectMany(b => _profileService.GetForAdmin(_user, b.Employee.Id).RecentRequests).ToList();

    private static string GetName(List<EmployeeBalance> balances, LeaveRequest request) =>
        balances.First(b => b.Employee.Id == request.EmployeeId).Employee.FullName;

    private void ShowPersonCard(LeaveRequest request) => Ui.TryRun(this, () =>
    {
        using var form = new PersonCardForm(_profileService.GetForAdmin(_user, request.EmployeeId));
        form.ShowDialog(this);
    });

    private static TableLayoutPanel CreateColumns(params Control[] cards)
    {
        var columns = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = cards.Length, RowCount = 1 };
        columns.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Kartlar alanın dışına taşmasın.
        foreach (Control card in cards)
        {
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(6);
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / cards.Length));
            columns.Controls.Add(card);
        }
        return columns;
    }

    private BackdropPanel CreateReportLinks()
    {
        var links = new BackdropPanel { Dock = DockStyle.Bottom, Height = 122 };
        links.Controls.Add(CreateColumns(
            CreateReportLink(ReportKind.Departments, "Kullanılan ve kalan günler", AppIcons.Departments),
            CreateReportLink(ReportKind.Months, "Yılın on iki ayında izin günleri", AppIcons.Calendar),
            CreateReportLink(ReportKind.Employees, "Kişilerin kullandığı gün sayısı", AppIcons.Employees)));
        LabelControl title = Ui.CreateText("Raporlar", 2, 30, AppTheme.Heading);
        title.Padding = new Padding(10, 0, 0, 0);
        links.Controls.Add(title);
        return links;
    }

    private ReportLinkCard CreateReportLink(ReportKind report, string note, SvgImage icon) =>
        new(ReportsControl.GetTitle(report), note, icon, () => _openReport(report));

    private void AddTile(string caption, string value, SvgImage icon, Color color, AppScreen screen)
    {
        // Zemin camdır; rengi simge ve sayı taşır.
        var tile = new TileItem { ItemSize = TileItemSize.Wide };
        tile.AppearanceItem.Normal.BackColor = AppTheme.Glass;
        tile.AppearanceItem.Normal.BorderColor = AppTheme.GlassBorder;
        tile.AppearanceItem.Normal.ForeColor = color;
        tile.AppearanceItem.Hovered.BackColor = AppTheme.HoverRow;
        tile.AppearanceItem.Hovered.BorderColor = color;
        tile.AppearanceItem.Hovered.ForeColor = color;

        var number = new TileItemElement { Text = value, TextAlignment = TileItemContentAlignment.TopLeft };
        number.Appearance.Normal.FontSizeDelta = 15;
        number.Appearance.Normal.FontStyleDelta = FontStyle.Bold;
        var title = new TileItemElement { Text = caption, TextAlignment = TileItemContentAlignment.BottomLeft };
        title.Appearance.Normal.FontSizeDelta = 1;
        title.Appearance.Normal.ForeColor = title.Appearance.Hovered.ForeColor = AppTheme.Text;
        var image = new TileItemElement { Text = string.Empty };
        Bitmap picture = AppIcons.Render(icon, LogicalToDeviceUnits(34), color);
        _icons.Add(picture);
        image.ImageOptions.Image = picture;
        image.ImageOptions.ImageAlignment = TileItemContentAlignment.TopRight;

        tile.Elements.Add(number);
        tile.Elements.Add(title);
        tile.Elements.Add(image);
        tile.ItemClick += (_, _) => _openScreen(screen);
        _group.Items.Add(tile);
    }
}
