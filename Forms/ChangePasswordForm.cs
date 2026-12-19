using DevExpress.XtraEditors;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms;

/// <summary>Şifre değiştirme formu. Başarılı olursa DialogResult.OK döner.</summary>
public class ChangePasswordForm : EditForm
{
    private readonly IAuthService _authService;
    private readonly User _user;
    private readonly TextEdit _currentPassword = new();
    private readonly TextEdit _newPassword = new();
    private readonly TextEdit _repeatPassword = new();

    public ChangePasswordForm(IAuthService authService, User user)
        : base("Şifre değiştir", new Size(460, 280))
    {
        _authService = authService;
        _user = user;

        foreach (TextEdit editor in new[] { _currentPassword, _newPassword, _repeatPassword })
            editor.Properties.UseSystemPasswordChar = true;

        AddInfo((user.MustChangePassword ? "Devam etmek için geçici şifrenizi değiştirin. " : string.Empty)
                + "Yeni şifre en az 8 karakter olmalı; büyük harf, küçük harf ve rakam içermelidir.");
        AddField("Mevcut şifre", _currentPassword, isRequired: true);
        AddField("Yeni şifre", _newPassword, isRequired: true);
        AddField("Yeni şifre (tekrar)", _repeatPassword, isRequired: true);
        AddButtons();

        Rules.Require(_currentPassword, "Mevcut şifreyi girin.");
        Rules.Require(_newPassword, "Yeni şifreyi girin.");
        Rules.MustMatch(_repeatPassword, _newPassword, "Yeni şifreler birbiriyle aynı değil.");
    }

    protected override void SaveRecord()
    {
        _authService.ChangePassword(_user, _currentPassword.Text, _newPassword.Text);
        XtraMessageBox.Show(this, "Şifreniz değiştirildi.", Ui.AppName,
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
