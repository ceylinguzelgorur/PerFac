using DevExpress.XtraEditors;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms;

/// <summary>Giriş ekranındaki "Şifremi unuttum": Admin'e görünen bir şifre talebi açar (G5).</summary>
public class ForgotPasswordForm : EditForm
{
    private readonly IAuthService _authService;
    private readonly TextEdit _username = new();

    /// <param name="username">Giriş ekranında yazılmış kullanıcı adı; kişi ikinci kez yazmasın.</param>
    public ForgotPasswordForm(IAuthService authService, string username)
        : base("Şifremi unuttum", new Size(460, 220))
    {
        _authService = authService;
        _username.Text = username.Trim();
        _username.Properties.MaxLength = User.MaxUsernameLength;

        AddInfo("Talebiniz yöneticinin ekranında görünür. Yönetici, siz olduğunuzu doğruladıktan sonra "
                + "size geçici bir şifre verir.");
        AddField("Kullanıcı adı", _username, isRequired: true);
        AddButtons("Talep gönder", AppIcons.Send);

        Rules.Require(_username, "Kullanıcı adını girin.");
    }

    protected override void SaveRecord()
    {
        _authService.RequestPasswordReset(_username.Text);
        // Kullanıcı adı kayıtlı olsa da olmasa da aynı mesaj gösterilir.
        XtraMessageBox.Show(this,
            "Bu kullanıcı adı kayıtlıysa talebiniz yöneticiye iletildi.\n\nGeçici şifrenizi yöneticinizden alın.",
            Ui.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
