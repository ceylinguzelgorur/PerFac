using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraLayout;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms;

public class LoginForm : AppForm
{
    private readonly IAuthService _authService;
    private readonly TextEdit _username = new();
    private readonly TextEdit _password = new();
    private readonly DXValidationProvider _validator = new() { ValidationMode = ValidationMode.Manual };

    public LoginForm(IAuthService authService)
    {
        _authService = authService;

        Text = "PerFac - Giriş";
        ClientSize = new Size(400, 160);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        _password.Properties.UseSystemPasswordChar = true;

        var loginButton = new SimpleButton { Text = "Giriş yap" };
        Ui.SetIcon(loginButton, AppIcons.Login);
        loginButton.Click += (_, _) => Login();
        AcceptButton = loginButton;

        var layout = new LayoutControl { Dock = DockStyle.Fill, AllowCustomization = false };
        Controls.Add(layout);
        layout.AddItem("Kullanıcı adı", _username);
        layout.AddItem("Şifre", _password);
        layout.AddItem(string.Empty, loginButton).TextVisible = false;
        layout.Root.AddItem(new EmptySpaceItem());

        FormRules.Require(_validator, _username, "Kullanıcı adını girin.");
        FormRules.Require(_validator, _password, "Şifreyi girin.");

        ScaleToScreen();
    }

    /// <summary>Giriş başarılıysa dolar; pencere kapatılırsa null kalır.</summary>
    public User? AuthenticatedUser { get; private set; }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _validator.Dispose();
        base.Dispose(disposing);
    }

    private void Login()
    {
        if (!_validator.Validate())
            return;

        User? user = null;
        bool succeeded = Ui.TryRun(this, () => user = _authService.Login(_username.Text, _password.Text));
        _password.Text = string.Empty;

        if (!succeeded || user == null || !CompleteFirstLogin(user))
        {
            _password.Focus();
            return;
        }

        AuthenticatedUser = user;
        Close();
    }

    /// <summary>Geçici şifre değiştirilmeden ana pencereye geçilmez (G1).</summary>
    private bool CompleteFirstLogin(User user)
    {
        if (!user.MustChangePassword)
            return true;

        using var form = new ChangePasswordForm(_authService, user);
        return form.ShowDialog(this) == DialogResult.OK;
    }
}
