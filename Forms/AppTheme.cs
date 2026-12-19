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
    public static readonly Color Background = Hex("#F4F1FB");
    public static readonly Color Card = Color.White;
    public static readonly Color CardBorder = Hex("#E2DBF3");
    public static readonly Color Highlight = Hex("#E7E0F8");

    // Vurgu: açık ton süslemede, koyu ton beyaz zemindeki yazıda ve beyaz yazılı düğmede kullanılır.
    public static readonly Color Accent = Hex("#7E6BC9");
    public static readonly Color AccentDark = Hex("#6450B4");

    public static readonly Color Text = Hex("#2B2540");
    public static readonly Color MutedText = Hex("#655E7D");

    // Durum dolguları; üstlerinde her zaman koyu yazı (Text) kullanılır.
    public static readonly Color Warning = Hex("#F2B84B");
    public static readonly Color Success = Hex("#4CAF7D");
    public static readonly Color Danger = Hex("#E06C75");
    public static readonly Color Neutral = Hex("#CFC9E0");

    // Aynı renklerin beyaz zeminde okunan koyu yazı tonları.
    public static readonly Color WarningText = Hex("#8A5A00");
    public static readonly Color SuccessText = Hex("#1E7A4C");
    public static readonly Color DangerText = Hex("#B23A45");

    /// <summary>
    /// Avatarların, grafik dilimlerinin ve departmanların renkleri. Sıra rastgele değildir:
    /// yan yana gelen renkler renk körü kullanıcıda da ayırt edilecek şekilde dizildi.
    /// </summary>
    private static readonly Color[] Categories =
    [
        Hex("#7E6BC9"), Hex("#17A398"), Hex("#4A84DB"), Hex("#3AA0C9"),
        Hex("#3D9A68"), Hex("#D79A1E"), Hex("#D0609A"), Hex("#E8845A")
    ];

    public static int CategoryCount => Categories.Length;

    /// <summary>Tek temayı (WXI) lavanta paletiyle açar. İlk pencereden önce bir kez çağrılır.</summary>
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

    /// <summary>Durum hücresini her listede aynı dolgu rengi ve kalın koyu yazıyla gösterir.</summary>
    public static void StyleBadge(AppearanceObject appearance, Color fill)
    {
        appearance.BackColor = fill;
        appearance.ForeColor = Text;
        appearance.FontStyleDelta = FontStyle.Bold;
        appearance.TextOptions.HAlignment = HorzAlignment.Center;
    }

    /// <summary>Ekrandaki asıl işi yapan düğmeyi mor zeminle öne çıkarır.</summary>
    public static void MakePrimary(SimpleButton button)
    {
        button.Appearance.BackColor = AccentDark;
        button.Appearance.ForeColor = Color.White;
        button.Appearance.FontStyleDelta = FontStyle.Bold;
        button.ImageOptions.AllowGlyphSkinning = DefaultBoolean.True; // Simge de yazı gibi beyaz olur.
    }

    // Adlar WXI paletinin kendi renk adlarıdır; listede olmayan renk WXI'deki gibi kalır.
    private static Color? GetSkinColor(string name) => name switch
    {
        "Background 200" => Card,
        "Background 100" => Hex("#FBFAFE"),
        "Background 0" => Background,
        "Background -100" => Hex("#EAE4F7"),
        "Background -200" => Hex("#DDD4F1"),
        "Foreground 100" => Text,
        "Edit Background -50" => Hex("#F8F6FD"),
        "Edit Background -100" => Highlight,
        "Edit Background -200" => Hex("#DCD2F5"),
        "Edit Background -300" => Highlight, // Listede seçili satır
        "Edit Foreground 100" => Text,
        "Edit Foreground 50" => MutedText,
        "Line 50" => Hex("#CDC3E6"),
        "Line 25" => CardBorder,
        "Primary Background 100" => Hex("#CFC4F0"),
        "Primary Background 0" or "Secondary Background 0" => AccentDark,
        "Primary Background -100" or "Secondary Background -100" => Hex("#574499"),
        "Primary Background -200" or "Secondary Background -200" => Hex("#4B3A87"),
        "Primary Foreground 25" or "Secondary Foreground 25" => Hex("#B7ABE0"),
        "Red" => Hex("#CF4F5A"),
        "Green" => Hex("#2F9563"),
        "Blue" => Accent,
        "Yellow" => Hex("#E0A02E"),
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
