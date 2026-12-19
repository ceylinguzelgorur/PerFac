using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms.Controls;

/// <summary>Açılışta görünen karşılama paneli; Admin ayrıca özet sayı kartlarını görür.</summary>
public class WelcomeControl : XtraUserControl
{
    private readonly IUserService _userService;
    private readonly IDepartmentService _departmentService;
    private readonly ILeaveService _leaveService;
    private readonly User _user;
    private readonly FlowLayoutPanel _cards = new()
    {
        Dock = DockStyle.Top,
        AutoSize = true,
        Padding = new Padding(16, 8, 16, 8)
    };

    public WelcomeControl(IUserService userService, IDepartmentService departmentService,
        ILeaveService leaveService, User user)
    {
        _userService = userService;
        _departmentService = departmentService;
        _leaveService = leaveService;
        _user = user;

        // Dock sırası: son eklenen en üste yerleşir.
        Controls.Add(_cards);
        Controls.Add(CreateText($"Rolünüz: {Ui.GetRoleName(user.Role)}. Soldaki menüden bir ekran seçin.",
            fontSizeDelta: 1, height: 36, AppTheme.MutedText));
        Controls.Add(CreateText($"Hoş geldiniz, {user.FullName}", fontSizeDelta: 10, height: 68, AppTheme.AccentDark));
    }

    protected override void OnLoad(EventArgs e)
    {
        if (_user.Role == UserRole.Admin)
            Ui.TryRun(this, AddCountCards);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        base.OnLoad(e);
    }

    private void AddCountCards()
    {
        AddCard("Aktif personel", _userService.CountActive(_user), AppIcons.Employees, AppTheme.AccentDark);
        AddCard("Aktif departman", _departmentService.CountActive(_user), AppIcons.Departments, AppTheme.SuccessText);
        AddCard("Bekleyen izin", _leaveService.CountPending(_user), AppIcons.Pending, AppTheme.WarningText);
    }

    private void AddCard(string title, int count, SvgImage icon, Color color)
    {
        var card = new PanelControl
        {
            Size = new Size(220, 110),
            Margin = new Padding(8),
            BorderStyle = BorderStyles.NoBorder
        };
        card.Appearance.BackColor = Color.White;
        card.Appearance.Options.UseBackColor = true;

        var stripe = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = color };
        var image = new SvgImageBox
        {
            SvgImage = icon,
            Bounds = new Rectangle(160, 18, 40, 40),
            SizeMode = SvgImageSizeMode.Zoom
        };
        var number = new LabelControl { Text = count.ToString(), Location = new Point(22, 14) };
        number.Appearance.FontSizeDelta = 18;
        number.Appearance.FontStyleDelta = FontStyle.Bold;
        number.Appearance.ForeColor = color;
        var caption = new LabelControl { Text = title, Location = new Point(22, 74) };

        card.Controls.AddRange([stripe, image, number, caption]);
        _cards.Controls.Add(card);
    }

    private static LabelControl CreateText(string text, int fontSizeDelta, int height, Color color)
    {
        var label = new LabelControl
        {
            Text = text,
            Dock = DockStyle.Top,
            AutoSizeMode = LabelAutoSizeMode.None,
            AutoEllipsis = true,
            Height = height,
            Padding = new Padding(24, 0, 24, 0)
        };
        label.Appearance.FontSizeDelta = fontSizeDelta;
        label.Appearance.ForeColor = color;
        return label;
    }
}
