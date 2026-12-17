using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraLayout;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms;

/// <summary>Şifre değiştirme formu. Başarılı olursa DialogResult.OK döner.</summary>
public class ChangePasswordForm : AppForm
{
    private readonly IAuthService _authService;
    private readonly User _user;
    private readonly TextEdit _currentPassword = new();
    private readonly TextEdit _newPassword = new();
    private readonly TextEdit _repeatPassword = new();
    private readonly DXValidationProvider _validator = new() { ValidationMode = ValidationMode.Manual };

    public ChangePasswordForm(IAuthService authService, User user)
    {
        _authService = authService;
        _user = user;

        Text = "Şifre değiştir";
        ClientSize = new Size(460, 260);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;

        foreach (TextEdit editor in new[] { _currentPassword, _newPassword, _repeatPassword })
            editor.Properties.UseSystemPasswordChar = true;

        var info = new LabelControl
        {
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Text = (user.MustChangePassword ? "Devam etmek için geçici şifrenizi değiştirin. " : string.Empty)
                   + "Yeni şifre en az 8 karakter olmalı; büyük harf, küçük harf ve rakam içermelidir."
        };
        var saveButton = new SimpleButton { Text = "Kaydet" };
        Ui.SetIcon(saveButton, AppIcons.Save);
        saveButton.Click += (_, _) => Save();
        var cancelButton = new SimpleButton { Text = "Vazgeç", DialogResult = DialogResult.Cancel };
        Ui.SetIcon(cancelButton, AppIcons.Cancel);
        AcceptButton = saveButton;
        CancelButton = cancelButton;

        var layout = new LayoutControl { Dock = DockStyle.Fill, AllowCustomization = false };
        Controls.Add(layout);
        layout.AddItem(string.Empty, info).TextVisible = false;
        layout.AddItem("Mevcut şifre", _currentPassword);
        layout.AddItem("Yeni şifre", _newPassword);
        layout.AddItem("Yeni şifre (tekrar)", _repeatPassword);
        layout.AddItem(string.Empty, saveButton).TextVisible = false;
        layout.AddItem(string.Empty, cancelButton).TextVisible = false;
        layout.Root.AddItem(new EmptySpaceItem());

        FormRules.Require(_validator, _currentPassword, "Mevcut şifreyi girin.");
        FormRules.Require(_validator, _newPassword, "Yeni şifreyi girin.");
        FormRules.MustMatch(_validator, _repeatPassword, _newPassword, "Yeni şifreler birbiriyle aynı değil.");

        ScaleToScreen();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _validator.Dispose();
        base.Dispose(disposing);
    }

    private void Save()
    {
        if (!_validator.Validate())
            return;

        if (!Ui.TryRun(this, () => _authService.ChangePassword(_user, _currentPassword.Text, _newPassword.Text)))
            return;

        XtraMessageBox.Show(this, "Şifreniz değiştirildi.", Ui.AppName,
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        DialogResult = DialogResult.OK;
    }
}
