using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using PerFac.Forms.Controls;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms;

public class LoginForm : AppForm
{
    private readonly IAuthService _authService;
    private readonly TextEdit _username = new();
    private readonly TextEdit _password = new();
    private readonly FormRules _rules;

    public LoginForm(IAuthService authService)
    {
        _authService = authService;

        Text = "PerFac - Giriş";
        ClientSize = new Size(480, 530);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        _password.Properties.UseSystemPasswordChar = true;

        var loginButton = new SimpleButton { Text = "Giriş yap", MinimumSize = new Size(0, 40) };
        Ui.SetIcon(loginButton, AppIcons.Login);
        AppTheme.MakePrimary(loginButton);
        loginButton.Click += (_, _) => Login();
        AcceptButton = loginButton;

        var layout = new LayoutControl
        {
            Dock = DockStyle.Fill,
            AllowCustomization = false,
            BackColor = AppTheme.Card
        };
        AddField(layout, "Kullanıcı adı", _username);
        AddField(layout, "Şifre", _password);
        LayoutControlItem buttonItem = layout.AddItem(string.Empty, loginButton);
        buttonItem.TextVisible = false;
        buttonItem.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 16, 2);
        var message = new LabelControl { AutoSizeMode = LabelAutoSizeMode.Vertical };
        layout.AddItem(string.Empty, message).TextVisible = false;
        layout.Root.AddItem(new EmptySpaceItem());

        // Kart pencerenin ortasındadır. Dock sırası: son eklenen en üste yerleşir.
        var card = new CardPanel { Bounds = new Rectangle(50, 36, 380, 450), Padding = new Padding(24, 24, 24, 16) };
        card.Controls.Add(layout);
        LabelControl subtitle = Ui.CreateText("Personel, izin ve evrak yönetimi", 0, 34, AppTheme.MutedText);
        LabelControl title = Ui.CreateText(Ui.AppName, 14, 48, AppTheme.AccentDark);
        subtitle.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
        title.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
        card.Controls.Add(subtitle);
        card.Controls.Add(title);
        card.Controls.Add(new SvgImageBox
        {
            Dock = DockStyle.Top,
            Height = 64,
            SvgImage = AppIcons.Employees,
            SizeMode = SvgImageSizeMode.Zoom,
            BackColor = AppTheme.Card
        });
        Controls.Add(card);

        _rules = new FormRules(message, " ");
        _rules.Require(_username, "Kullanıcı adını girin.");
        _rules.Require(_password, "Şifreyi girin.");

        ScaleToScreen();
    }

    /// <summary>Giriş başarılıysa dolar; pencere kapatılırsa null kalır.</summary>
    public User? AuthenticatedUser { get; private set; }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _rules.Dispose();
        base.Dispose(disposing);
    }

    private static void AddField(LayoutControl layout, string caption, TextEdit editor)
    {
        LayoutControlItem item = layout.AddItem(caption, editor);
        item.TextLocation = Locations.Top;
        item.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 6, 6);
        editor.MinimumSize = new Size(0, 34);
    }

    private void Login()
    {
        if (!_rules.Validate())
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
