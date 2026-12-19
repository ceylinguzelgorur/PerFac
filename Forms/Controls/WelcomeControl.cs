using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms.Controls;

/// <summary>
/// Ana sayfa panosu. Admin genel sayıları ve kalan izin grafiğini, personel yalnızca kendi izin bilgilerini görür.
/// </summary>
public class WelcomeControl : XtraUserControl
{
    private readonly IUserService _userService;
    private readonly IDepartmentService _departmentService;
    private readonly ILeaveService _leaveService;
    private readonly User _user;
    private readonly Action<AppScreen> _openScreen;
    private readonly Panel _body = new() { Dock = DockStyle.Fill, Padding = new Padding(20, 4, 20, 16) };
    private readonly TileControl _tiles = new()
    {
        Dock = DockStyle.Top,
        Height = 116,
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

    /// <param name="openScreen">Karta basılınca ilgili ekranı açar; yetkiyi ana pencere yine servise sorar.</param>
    public WelcomeControl(IUserService userService, IDepartmentService departmentService,
        ILeaveService leaveService, User user, Action<AppScreen> openScreen)
    {
        _userService = userService;
        _departmentService = departmentService;
        _leaveService = leaveService;
        _user = user;
        _openScreen = openScreen;

        _tiles.Groups.Add(_group);
        // Küçük pencerede grafik ezilmek yerine ekran kaydırılır.
        AutoScroll = true;
        AutoScrollMinSize = new Size(0, LogicalToDeviceUnits(620));

        // Dock sırası: son eklenen en üste yerleşir.
        Controls.Add(_body);
        Controls.Add(_tiles);
        LabelControl date = Ui.CreateText($"{DateTime.Today:d MMMM yyyy dddd}", 0, 30, AppTheme.MutedText);
        LabelControl greeting = Ui.CreateText($"Hoş geldiniz, {user.FullName}", 9, 54, AppTheme.AccentDark);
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

        _body.Controls.Add(new BalanceChartCard(_leaveService.GetAllBalances(_user, year), year));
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

        _body.Controls.Add(new LeaveUsageCard(balance) { Dock = DockStyle.Top });
    }

    private void AddTile(string caption, string value, SvgImage icon, Color color, AppScreen screen)
    {
        Color textColor = AppTheme.GetTextColorOn(color);
        var tile = new TileItem { ItemSize = TileItemSize.Wide, AllowGlyphSkinning = DevExpress.Utils.DefaultBoolean.True };
        tile.AppearanceItem.Normal.BackColor = color;
        tile.AppearanceItem.Normal.BorderColor = color;
        tile.AppearanceItem.Normal.ForeColor = textColor;
        tile.AppearanceItem.Hovered.BackColor = ControlPaint.Light(color, 0.25F);
        tile.AppearanceItem.Hovered.ForeColor = textColor;

        var number = new TileItemElement { Text = value, TextAlignment = TileItemContentAlignment.TopLeft };
        number.Appearance.Normal.FontSizeDelta = 15;
        number.Appearance.Normal.FontStyleDelta = FontStyle.Bold;
        var title = new TileItemElement { Text = caption, TextAlignment = TileItemContentAlignment.BottomLeft };
        title.Appearance.Normal.FontSizeDelta = 1;
        var image = new TileItemElement { Text = string.Empty };
        image.ImageOptions.SvgImage = icon;
        image.ImageOptions.SvgImageSize = new Size(34, 34);
        image.ImageOptions.ImageAlignment = TileItemContentAlignment.TopRight;

        tile.Elements.Add(number);
        tile.Elements.Add(title);
        tile.Elements.Add(image);
        tile.ItemClick += (_, _) => _openScreen(screen);
        _group.Items.Add(tile);
    }
}
