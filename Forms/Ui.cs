using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using PerFac.Exceptions;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms;

/// <summary>Bütün ekranların ortak ayarları: Türkçe adlar ve tek tip mesaj kutuları. Renkler AppTheme'dedir.</summary>
public static class Ui
{
    public const string AppName = "PerFac";

    public static void Initialize()
    {
        AppTheme.Apply();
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

    public static string DescribeDates(LeaveRequest request) =>
        $"{request.StartDate:dd.MM.yyyy} - {request.EndDate:dd.MM.yyyy}";

    /// <summary>Dar yerler için: yıl yalnızca sonda yazar.</summary>
    public static string DescribeShortDates(LeaveRequest request) =>
        $"{request.StartDate:dd.MM} - {request.EndDate:dd.MM.yyyy}";

    public static string GetDocumentTypeName(DocumentType type) => DocumentTypes.GetName(type);

    public static string GetAuditActionName(AuditAction action) => action switch
    {
        AuditAction.LeaveApproved => "İzin onayı",
        AuditAction.LeaveRejected => "İzin reddi",
        AuditAction.DocumentUploaded => "Evrak yükleme",
        AuditAction.DocumentDeleted => "Evrak silme",
        AuditAction.UserCreated => "Personel ekleme",
        AuditAction.UserDeactivated => "Pasife alma",
        AuditAction.PasswordReset => "Şifre sıfırlama",
        _ => throw new ArgumentOutOfRangeException(nameof(action))
    };

    /// <summary>Kart ve pano yazısı: bir kenara yaslanır, sığmayan metin "..." ile biter; büyütülen yazı kalındır.</summary>
    public static LabelControl CreateText(string text, int fontSizeDelta, int height, Color color,
        DockStyle dock = DockStyle.Top) => new()
    {
        Text = text,
        Dock = dock,
        AutoSizeMode = LabelAutoSizeMode.None,
        AutoEllipsis = true,
        Height = height,
        Appearance =
        {
            FontSizeDelta = fontSizeDelta,
            FontStyleDelta = fontSizeDelta > 0 ? FontStyle.Bold : FontStyle.Regular,
            ForeColor = color
        }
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
