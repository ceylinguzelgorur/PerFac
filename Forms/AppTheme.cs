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
    // Yüzeyler
    public static readonly Color Background = Hex("#F5F5FB");
    public static readonly Color Card = Color.White;
    public static readonly Color EvenRow = Hex("#FAFAFD");
    public static readonly Color CardBorder = Hex("#E2E3F0");
    public static readonly Color Highlight = Hex("#E0E7FF");

    // Vurgu: düğmeler, başlıklar ve seçili öğeler. Beyaz yazı üstünde, kendisi de beyaz zeminde okunur.
    public static readonly Color Accent = Hex("#4F46E5");

    // Koyu kenar menü; giriş ekranındaki geçişli alan da MenuBackground'dan Accent'e gider.
    public static readonly Color MenuBackground = Hex("#1E1B4B");
    public static readonly Color MenuHover = Hex("#312E72");
    public static readonly Color MenuText = Hex("#E0E7FF");

    public static readonly Color Text = Hex("#1F2937");
    public static readonly Color MutedText = Hex("#5B6475");

    // Durum dolguları; üstlerinde her zaman koyu yazı (Text) kullanılır.
    public static readonly Color Warning = Hex("#F5B83D");
    public static readonly Color Success = Hex("#34B27B");
    public static readonly Color Danger = Hex("#E5646E");
    public static readonly Color Neutral = Hex("#CBD0DE");

    // Aynı renklerin beyaz zeminde okunan koyu yazı tonları.
    public static readonly Color WarningText = Hex("#8A5A00");
    public static readonly Color SuccessText = Hex("#1B7A50");
    public static readonly Color DangerText = Hex("#B8323E");

    /// <summary>
    /// Avatarların, grafik dilimlerinin ve departmanların renkleri. Sıra rastgele değildir:
    /// yan yana gelen renkler renk körü kullanıcıda da ayırt edilecek şekilde dizildi.
    /// </summary>
    private static readonly Color[] Categories =
    [
        Hex("#4F46E5"), Hex("#D0609A"), Hex("#D79A1E"), Hex("#3D9A68"),
        Hex("#2F93D1"), Hex("#E8845A"), Hex("#4A84DB"), Hex("#17A398")
    ];

    public static int CategoryCount => Categories.Length;

    /// <summary>Tek temayı (WXI) indigo paletiyle açar. İlk pencereden önce bir kez çağrılır.</summary>
    public static void Apply()
    {
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.5F);
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

        // WXI'nin kendi paleti değişmez; yalnızca aşağıda yazılan renklerin yerine bizimkiler geçer.
        SvgPalette original = CommonSkins.GetSkin(UserLookAndFeel.Default).SvgPalettes[Skin.DefaultSkinPaletteName];
        var palette = new SvgPalette();
        // Değeri boş olan renkler (ör. çizgi geçişleri) kopyalanmaz; kopyalanırsa siyah çizilir.
        foreach (SvgColor color in original.Colors.Where(c => !c.Value.IsEmpty))
            palette.Colors.Add(new SvgColor(color.Name, GetSkinColor(color.Name) ?? color.Value));
        original.CustomPalette = palette;
        LookAndFeelHelper.ForceDefaultLookAndFeelChanged();
    }

    public static Color GetCategoryColor(int index) => Categories[index % Categories.Length];

    /// <summary>Verilen zeminde daha iyi okunan yazı rengi: beyaz ya da koyu.</summary>
    public static Color GetTextColorOn(Color background) =>
        GetContrast(Color.White, background) >= 3.5 ? Color.White : Text;

    public static Color GetStatusColor(LeaveStatus status) => status switch
    {
        LeaveStatus.Pending => Warning,
        LeaveStatus.Approved => Success,
        LeaveStatus.Rejected => Danger,
        _ => Neutral
    };

    /// <summary>Durum hücresi: dolgu rengi değişir, yazı her zaman koyu ve kalındır.</summary>
    public static void StyleBadge(AppearanceObject appearance, Color fill)
    {
        appearance.BackColor = fill;
        appearance.ForeColor = Text;
        appearance.FontStyleDelta = FontStyle.Bold;
    }

    /// <summary>Ekrandaki asıl işi yapan düğmeyi indigo zeminle öne çıkarır.</summary>
    public static void MakePrimary(SimpleButton button)
    {
        button.Appearance.BackColor = Accent;
        button.Appearance.ForeColor = Color.White;
        button.Appearance.FontStyleDelta = FontStyle.Bold;
        button.ImageOptions.AllowGlyphSkinning = DefaultBoolean.True; // Simge de yazı gibi beyaz olur.
    }

    // Adlar WXI paletinin kendi renk adlarıdır; listede olmayan renk WXI'deki gibi kalır.
    private static Color? GetSkinColor(string name) => name switch
    {
        "Background 200" => Card,
        "Background 100" => Hex("#FBFBFE"),
        "Background 0" => Background,
        "Background -100" => Hex("#E9EAF5"),
        "Background -200" => Hex("#DADCEC"),
        "Foreground 100" => Text,
        "Edit Background -50" => Hex("#F8F8FD"),
        "Edit Background -100" => Highlight,
        "Edit Background -200" => Hex("#C7D2FE"),
        "Edit Background -300" => Highlight, // Listede seçili satır
        "Edit Foreground 100" => Text,
        "Edit Foreground 50" => MutedText,
        "Line 50" => Hex("#CBCEE2"),
        "Line 25" => CardBorder,
        "Primary Background 100" => Hex("#C7D2FE"),
        "Primary Background 0" or "Secondary Background 0" => Accent,
        "Primary Background -100" or "Secondary Background -100" => Hex("#4338CA"),
        "Primary Background -200" or "Secondary Background -200" => Hex("#3730A3"),
        "Primary Foreground 25" or "Secondary Foreground 25" => Hex("#A5B4FC"),
        "Red" => Hex("#D14A55"),
        "Green" => Hex("#24925F"),
        "Blue" => Accent,
        "Yellow" => Hex("#DFA02A"),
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
