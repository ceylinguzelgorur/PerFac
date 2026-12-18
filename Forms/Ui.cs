using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using PerFac.Exceptions;
using PerFac.Models;

namespace PerFac.Forms;

/// <summary>Bütün ekranların ortak ayarları: tek tema ve tek tip mesaj kutuları.</summary>
public static class Ui
{
    public const string AppName = "PerFac";

    // Programın renkleri yalnızca burada tanımlanır.
    public static readonly Color AccentColor = Color.FromArgb(91, 76, 240);
    public static readonly Color SuccessColor = Color.FromArgb(21, 128, 61);
    public static readonly Color WarningColor = Color.FromArgb(180, 95, 6);
    public static readonly Color DangerColor = Color.FromArgb(185, 28, 28);
    public static readonly Color MutedColor = Color.DimGray;

    public static void Initialize()
    {
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
        WindowsFormsSettings.SetAccentColor(AccentColor);
        Localizer.Active = new TurkishLocalizer();
    }

    /// <summary>İşlemi çalıştırır; beklenen bir hata olursa mesajını gösterip false döner.</summary>
    public static bool TryRun(IWin32Window owner, Action action)
    {
        try
        {
            action();
            return true;
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            ShowError(owner, ex);
            return false;
        }
    }

    /// <summary>TryRun'ın uzun süren işler için olanı; iş bitene kadar ekran donmaz.</summary>
    public static async Task<bool> TryRunAsync(IWin32Window owner, Func<Task> action)
    {
        try
        {
            await action();
            return true;
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            ShowError(owner, ex);
            return false;
        }
    }

    private static bool IsExpected(Exception exception) => exception is BusinessRuleException or DatabaseException;

    private static void ShowError(IWin32Window owner, Exception exception) =>
        XtraMessageBox.Show(owner, exception.Message, AppName, MessageBoxButtons.OK,
            exception is BusinessRuleException ? MessageBoxIcon.Warning : MessageBoxIcon.Error);

    public static string GetRoleName(UserRole role) => role == UserRole.Admin ? "Admin" : "Personel";

    public static string GetLeaveKindName(LeaveKind kind) =>
        kind == LeaveKind.Annual ? "Yıllık izin" : "Hastalık izni";

    public static string GetLeaveStatusName(LeaveStatus status) => status switch
    {
        LeaveStatus.Pending => "Bekliyor",
        LeaveStatus.Approved => "Onaylandı",
        LeaveStatus.Rejected => "Reddedildi",
        LeaveStatus.Cancelled => "İptal edildi",
        _ => throw new ArgumentOutOfRangeException(nameof(status))
    };

    public static Color GetLeaveStatusColor(LeaveStatus status) => status switch
    {
        LeaveStatus.Pending => WarningColor,
        LeaveStatus.Approved => SuccessColor,
        LeaveStatus.Rejected => DangerColor,
        _ => MutedColor
    };

    /// <summary>Durum yazısını her listede aynı renkte ve kalın gösterir.</summary>
    public static void StyleLeaveStatus(LeaveStatus status, AppearanceObject appearance)
    {
        appearance.ForeColor = GetLeaveStatusColor(status);
        appearance.FontStyleDelta = FontStyle.Bold;
    }

    public static string DescribeDates(LeaveRequest request) =>
        $"{request.StartDate:dd.MM.yyyy} - {request.EndDate:dd.MM.yyyy}";

    public static string GetDocumentTypeName(DocumentType type) => type switch
    {
        DocumentType.Identity => "Kimlik",
        DocumentType.Residence => "İkametgah",
        DocumentType.Diploma => "Diploma",
        DocumentType.MedicalReport => "Rapor",
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };

    public static void SetIcon(SimpleButton button, SvgImage icon)
    {
        button.ImageOptions.SvgImage = icon;
        button.ImageOptions.SvgImageSize = new Size(18, 18);
        button.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
    }

    /// <summary>Listeden seçim kutusunu hazırlar: ekranda ad görünür, EditValue olarak Id döner.</summary>
    public static void SetUpLookUp(LookUpEdit editor, string nullText, object items, string valueMember,
        string displayMember)
    {
        editor.Properties.DataSource = items;
        editor.Properties.ValueMember = valueMember;
        editor.Properties.DisplayMember = displayMember;
        editor.Properties.Columns.Add(new LookUpColumnInfo(displayMember));
        editor.Properties.ShowHeader = false;
        editor.Properties.ShowFooter = false;
        editor.Properties.NullText = nullText;
    }

    /// <summary>DevExpress mesaj kutularının, takvimin ve sağ tık menüsünün yazılarını Türkçeleştirir.</summary>
    private sealed class TurkishLocalizer : Localizer
    {
        public override string GetLocalizedString(StringId id) => id switch
        {
            StringId.XtraMessageBoxOkButtonText => "Tamam",
            StringId.XtraMessageBoxCancelButtonText => "İptal",
            StringId.XtraMessageBoxRetryButtonText => "Tekrar dene",
            StringId.XtraMessageBoxYesButtonText => "Evet",
            StringId.XtraMessageBoxNoButtonText => "Hayır",
            StringId.DateEditToday => "Bugün",
            StringId.DateEditClear => "Temizle",
            StringId.TextEditMenuUndo => "Geri al",
            StringId.TextEditMenuCut => "Kes",
            StringId.TextEditMenuCopy => "Kopyala",
            StringId.TextEditMenuPaste => "Yapıştır",
            StringId.TextEditMenuDelete => "Sil",
            StringId.TextEditMenuSelectAll => "Tümünü seç",
            _ => base.GetLocalizedString(id)
        };
    }
}
