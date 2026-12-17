using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using PerFac.Exceptions;

namespace PerFac.Forms;

/// <summary>Bütün ekranların ortak ayarları: tek tema ve tek tip mesaj kutuları.</summary>
public static class Ui
{
    public const string AppName = "PerFac";

    public static void Initialize()
    {
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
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
        catch (BusinessRuleException ex)
        {
            XtraMessageBox.Show(owner, ex.Message, AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (DatabaseException ex)
        {
            XtraMessageBox.Show(owner, ex.Message, AppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return false;
    }

    /// <summary>DevExpress mesaj kutularının düğmelerini Türkçeleştirir.</summary>
    private sealed class TurkishLocalizer : Localizer
    {
        public override string GetLocalizedString(StringId id) => id switch
        {
            StringId.XtraMessageBoxOkButtonText => "Tamam",
            StringId.XtraMessageBoxCancelButtonText => "İptal",
            StringId.XtraMessageBoxRetryButtonText => "Tekrar dene",
            StringId.XtraMessageBoxYesButtonText => "Evet",
            StringId.XtraMessageBoxNoButtonText => "Hayır",
            _ => base.GetLocalizedString(id)
        };
    }
}
