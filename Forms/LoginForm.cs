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
    private readonly BrandPanel _brand = new() { Dock = DockStyle.Fill };

    public LoginForm(IAuthService authService)
    {
        _authService = authService;

        Text = "PerFac - Giriş";
        ClientSize = new Size(820, 480);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        _password.Properties.UseSystemPasswordChar = true;

        var loginButton = new SimpleButton { Text = "Giriş", MinimumSize = new Size(0, 40) };
        Ui.SetIcon(loginButton, AppIcons.Login);
        AppTheme.MakePrimary(loginButton);
        loginButton.Click += (_, _) => Login();
        AcceptButton = loginButton;

        var layout = new LayoutControl
        {
            Dock = DockStyle.Fill,
            AllowCustomization = false,
            BackColor = Color.Transparent
        };
        layout.Root.Padding = new DevExpress.XtraLayout.Utils.Padding(0); // Kutular başlıkla aynı hizada başlasın.
        AddField(layout, "Kullanıcı adı", _username);
        AddField(layout, "Şifre", _password);
        LayoutControlItem buttonItem = layout.AddItem(string.Empty, loginButton);
        buttonItem.TextVisible = false;
        buttonItem.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 16, 2);
        var forgotLink = new HyperlinkLabelControl { Text = "Şifremi unuttum" };
        forgotLink.Click += (_, _) => XtraMessageBox.Show(this,
            "Şifrenizi sıfırlamak için yöneticinize başvurun.", Ui.AppName, MessageBoxButtons.OK,
            MessageBoxIcon.Information);
        LayoutControlItem forgotItem = layout.AddItem(string.Empty, forgotLink);
        forgotItem.TextVisible = false;
        forgotItem.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 10, 2);
        var message = new LabelControl { AutoSizeMode = LabelAutoSizeMode.Vertical };
        layout.AddItem(string.Empty, message).TextVisible = false;
        layout.Root.AddItem(new EmptySpaceItem());

        // Solda cam kart içinde form, sağda tanıtım alanı. Dock sırası: son eklenen en üste yerleşir.
        var formSide = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(30, 40, 30, 12) };
        var formFrame = new BackdropPanel { Dock = DockStyle.Left, Width = 390, Padding = new Padding(16, 16, 0, 16) };
        formFrame.Controls.Add(formSide);
        formSide.Controls.Add(layout);
        LabelControl subtitle = Ui.CreateText("Devam etmek için giriş yapın.", 0, 44, AppTheme.MutedText);
        subtitle.Appearance.TextOptions.VAlignment = VertAlignment.Top;
        formSide.Controls.Add(subtitle);
        formSide.Controls.Add(Ui.CreateText(Ui.AppName, 16, 56, AppTheme.Accent));
        Controls.Add(_brand);
        Controls.Add(formFrame);

        _rules = new FormRules(message, " ");
        _rules.Require(_username, "Kullanıcı adını girin.");
        _rules.Require(_password, "Şifreyi girin.");

        ScaleToScreen();
    }

    /// <summary>Giriş başarılıysa dolar; pencere kapatılırsa null kalır.</summary>
    public User? AuthenticatedUser { get; private set; }

    /// <summary>Simge durumundaki pencerede baloncuklar boşuna hareket etmesin.</summary>
    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        _brand?.SetAnimated(WindowState != FormWindowState.Minimized); // Üst sınıfın kurucusunda henüz null'dır.
    }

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
        item.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 6, 6);
        editor.MinimumSize = new Size(0, 34);
    }

    private void Login()
    {
        if (!_rules.Validate())
            return;

        User? user = null;
        bool succeeded = Ui.TryRun(this, () => user = _authService.Login(_username.Text, _password.Text));
        _password.Text = string.Empty;

        _brand.SetAnimated(!succeeded); // Giriş yapılınca animasyonun işi biter.
        if (!succeeded || user == null || !CompleteFirstLogin(user))
        {
            _brand.SetAnimated(true);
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
