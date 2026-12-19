using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using PerFac.Models;

namespace PerFac.Forms;

/// <summary>Programın bütün renkleri ve DevExpress temasının ayarı. Başka hiçbir dosyada renk kodu yazılmaz.</summary>
public static class AppTheme
{
    // Yüzeyler: siyah-grafit zemin, üstünde koyu gri paneller
    public static readonly Color Background = Hex("#0F1115");
    public static readonly Color Card = Hex("#181B22");
    public static readonly Color EvenRow = Hex("#1C2028");
    public static readonly Color HoverRow = Hex("#262B36");
    public static readonly Color CardBorder = Hex("#2A2F3A");
    public static readonly Color Highlight = Hex("#2F3542");

    // Cam: arka plan resminin üstüne bu yarı saydam renkler sürülür (bkz. Backdrop ve CardPanel).
    public static readonly Color Glass = Color.FromArgb(178, Card);
    public static readonly Color GlassBorder = Color.FromArgb(34, Color.White);
    public static readonly Color GlassHover = Color.FromArgb(26, Color.White);

    // Vurgu: düğmeler, seçili öğeler ve önemli sayılar. Turuncunun üstünde koyu yazı okunur, beyaz okunmaz.
    public static readonly Color Accent = Hex("#FF7A1A");
    public static readonly Color AccentHover = Hex("#FF9445");

    public static readonly Color Heading = Color.White;
    public static readonly Color Text = Hex("#C9CED8");
    public static readonly Color MutedText = Hex("#8B93A1");

    // Durum dolguları; üstlerinde her zaman koyu yazı (BadgeText) kullanılır. Sarı, turuncu vurgudan ayrışır.
    public static readonly Color Warning = Hex("#FFD54A");
    public static readonly Color Success = Hex("#3CCB7F");
    public static readonly Color Danger = Hex("#F76C88");
    public static readonly Color Neutral = Hex("#8B93A1");
    public static readonly Color BadgeText = Hex("#0F1115");

    // Aynı anlamların koyu zemine doğrudan yazılan tonları.
    public static readonly Color WarningText = Warning;
    public static readonly Color SuccessText = Success;
    public static readonly Color DangerText = Hex("#FF8FA3");

    // Raporlardaki ikinci seri: turuncunun yanında açık gri.
    public static readonly Color ChartGray = Hex("#A9B1BF");
    public static readonly Color ChartMutedGray = Hex("#596274");

    /// <summary>
    /// Avatarların ve grafik dilimlerinin renkleri: turuncu ve gri tonları. Yan yana gelen iki renk
    /// açıklık olarak da ayrılır; böylece renk körü kullanıcı da dilimleri ayırt eder.
    /// </summary>
    private static readonly Color[] Categories =
    [
        Hex("#FF7A1A"), Hex("#DDE1E8"), Hex("#B4500A"), Hex("#FFC58F"),
        Hex("#6B7486"), Hex("#FFA25C"), Hex("#5F6879"), Hex("#A9B1BF")
    ];

    private const string DarkPaletteName = "Darkness";

    public static int CategoryCount => Categories.Length;

    /// <summary>Tek temayı (WXI) koyu paletle açar. İlk pencereden önce bir kez çağrılır.</summary>
    public static void Apply()
    {
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.5F);
        UserLookAndFeel.Default.SetSkinStyle(SkinSvgPalette.WXI.Darkness); // WXI temasının koyu paleti

        // Hazır paletin yalnızca aşağıda yazılan renklerinin yerine bizimkiler geçer.
        SvgPalette original = CommonSkins.GetSkin(UserLookAndFeel.Default).CustomSvgPalettes[DarkPaletteName];
        var palette = new SvgPalette();
        foreach (SvgColor color in original.Colors)
        {
            // Değeri boş olan renk (ör. çizgi geçişi) ancak aşağıda karşılığı varsa yazılır; boş kopyalanırsa siyah çizilir.
            Color value = GetSkinColor(color.Name) ?? color.Value;
            if (!value.IsEmpty)
                palette.Colors.Add(new SvgColor(color.Name, value));
        }
        original.CustomPalette = palette;
        LookAndFeelHelper.ForceDefaultLookAndFeelChanged();
    }

    public static Color GetCategoryColor(int index) => Categories[index % Categories.Length];

    /// <summary>Verilen zeminde daha iyi okunan yazı rengi: beyaz ya da koyu.</summary>
    public static Color GetTextColorOn(Color background) =>
        GetContrast(Color.White, background) >= 4.5 ? Color.White : BadgeText;

    public static Color GetStatusColor(LeaveStatus status) => status switch
    {
        LeaveStatus.Pending => Warning,
        LeaveStatus.Approved => Success,
        LeaveStatus.Rejected => Danger,
        _ => Neutral
    };

    /// <summary>Denetim kaydındaki işlemin rengi: onay ve ekleme yeşil, ret ve silme kırmızı.</summary>
    public static Color GetAuditColor(AuditAction action) => action switch
    {
        AuditAction.LeaveApproved or AuditAction.UserCreated => Success,
        AuditAction.LeaveRejected or AuditAction.DocumentDeleted => Danger,
        AuditAction.PasswordReset => Warning,
        AuditAction.DocumentUploaded => ChartGray,
        _ => Neutral
    };

    /// <summary>Panel rengine, verilen renkten istenen oranda (0-1) karıştırır.</summary>
    public static Color BlendWithCard(Color color, double ratio)
    {
        int Mix(byte from, byte to) => (int)Math.Round(from + (to - from) * ratio);
        return Color.FromArgb(Mix(Card.R, color.R), Mix(Card.G, color.G), Mix(Card.B, color.B));
    }

    /// <summary>Ekrandaki asıl işi yapan düğmeyi turuncu zeminle öne çıkarır.</summary>
    public static void MakePrimary(SimpleButton button)
    {
        button.Appearance.FontStyleDelta = FontStyle.Bold;
        button.AppearanceHovered.BackColor = AccentHover;
        // Kapalı düğme de turuncu kalsaydı basılabilir sanılırdı.
        void SetFill() => button.Appearance.BackColor = button.Enabled ? Accent : Highlight;
        SetFill();
        button.EnabledChanged += (_, _) => SetFill();

        // WXI renkli düğmenin yazısını hep beyaz çizer; turuncunun üstünde okunsun diye simge ve yazı elle çizilir.
        button.CustomDraw += (_, e) =>
        {
            e.DefaultDrawBackground();
            DrawPrimaryContent(button, e.Graphics, e.Bounds);
            e.Handled = true;
        };
    }

    private static void DrawPrimaryContent(SimpleButton button, Graphics graphics, Rectangle bounds)
    {
        const TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter
                                      | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis;
        Color color = button.Enabled ? BadgeText : MutedText;
        Font font = button.Appearance.GetFont();
        int iconSize = button.ImageOptions.SvgImage == null ? 0 : button.LogicalToDeviceUnits(18);
        int gap = iconSize == 0 ? 0 : button.LogicalToDeviceUnits(6);
        int textWidth = Math.Min(bounds.Width - iconSize - gap,
            TextRenderer.MeasureText(graphics, button.Text, font, bounds.Size, flags).Width);
        int left = bounds.X + (bounds.Width - iconSize - gap - textWidth) / 2;

        if (iconSize > 0)
        {
            using Bitmap icon = AppIcons.Render(button.ImageOptions.SvgImage, iconSize, color);
            graphics.DrawImage(icon, left, bounds.Y + (bounds.Height - iconSize) / 2, iconSize, iconSize);
        }
        TextRenderer.DrawText(graphics, button.Text, font,
            new Rectangle(left + iconSize + gap, bounds.Y, textWidth, bounds.Height), color, flags);
    }

    // Adlar WXI paletinin kendi renk adlarıdır; listede olmayan renk WXI'deki gibi kalır.
    private static Color? GetSkinColor(string name) => name switch
    {
        "Background 200" => Card,
        "Background 100" => Hex("#15181E"),
        "Background 0" => Background,
        "Background -100" => Hex("#22262F"),
        "Background -200" => Hex("#2C313C"),
        "Foreground 100" => Text,
        "Foreground 50" => MutedText,
        "Edit Background 0" => Hex("#1D2129"),
        "Edit Background -50" => Hex("#1A1D24"),
        "Edit Background -100" => Hex("#2A2F3A"),
        "Edit Background -200" => Hex("#363C49"),
        "Edit Background -300" => Hex("#3A2A1E"), // Listede seçili satır: çok koyu turuncu
        "Edit Foreground 100" => Text,
        "Edit Foreground 50" => MutedText,
        "Line 100" => Hex("#5A6272"),
        "Line Gradient 100" => Hex("#5A6272"), // Kutuların ve düğmelerin kenarı
        "Line Gradient 50" or "Line 50" => Hex("#3A404D"),
        "Line 25" => CardBorder,
        "Primary Background 100" => Hex("#FFB27A"),
        "Primary Background 0" => Accent,
        "Primary Background -100" => AccentHover,
        "Primary Background -200" => Hex("#E0650C"),
        "Primary Foreground 100" => BadgeText,
        "Primary Foreground 25" => Hex("#6B3A12"),
        "Red" => Danger,
        "Green" => Success,
        "Blue" => Accent,
        "Yellow" => Warning,
        "Purple" => Accent,
        _ => null
    };

    private static double GetContrast(Color first, Color second)
    {
        double a = GetLuminance(first), b = GetLuminance(second);
        return (Math.Max(a, b) + 0.05) / (Math.Min(a, b) + 0.05);
    }

    // WCAG parlaklık formülü.
    private static double GetLuminance(Color color)
    {
        static double Linear(byte channel)
        {
            double value = channel / 255.0;
            return value <= 0.03928 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
        }
        return 0.2126 * Linear(color.R) + 0.7152 * Linear(color.G) + 0.0722 * Linear(color.B);
    }

    private static Color Hex(string code) => ColorTranslator.FromHtml(code);
}
