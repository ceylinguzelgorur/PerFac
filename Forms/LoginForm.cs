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
    private readonly LoginBackground _background = new() { Dock = DockStyle.Fill };

    // Videonun üstünde saydamlık çalışmaz; bu yüzden kart opaktır.
    private readonly Panel _card = new()
    {
        Size = new Size(420, 430),
        Padding = new Padding(36, 34, 36, 12),
        BackColor = AppTheme.Card
    };

    public LoginForm(IAuthService authService)
    {
        _authService = authService;

        Text = "PerFac - Giriş";
        ClientSize = new Size(1280, 800); // Ekranı kaplama kapatılınca bu boyuta döner.
        MinimumSize = new Size(900, 560);
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;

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

        // Dock sırası: son eklenen en üste yerleşir.
        _card.Controls.Add(layout);
        _card.Controls.Add(Ui.CreateText("Personel ve izin yönetimi", 1, 44, AppTheme.Text));
        _card.Controls.Add(Ui.CreateText(Ui.AppName, 16, 56, AppTheme.Accent));
        _card.Paint += (_, e) => ControlPaint.DrawBorder(e.Graphics, _card.ClientRectangle, AppTheme.Accent,
            ButtonBorderStyle.Solid);
        _background.Controls.Add(_card);
        _background.SizeChanged += (_, _) => CenterCard();
        Controls.Add(_background);

        _rules = new FormRules(message, " ");
        _rules.Require(_username, "Kullanıcı adını girin.");
        _rules.Require(_password, "Şifreyi girin.");

        ScaleToScreen();
        CenterCard();
    }

    /// <summary>Giriş başarılıysa dolar; pencere kapatılırsa null kalır.</summary>
    public User? AuthenticatedUser { get; private set; }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        CenterCard();
        _background.StartVideo();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        _background?.SetPaused(WindowState == FormWindowState.Minimized); // Üst sınıfın kurucusunda henüz null'dır.
    }

    /// <summary>Giriş yapılınca ya da pencere kapatılınca video, ana pencere açılmadan durur.</summary>
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _background.StopVideo();
        base.OnFormClosed(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _rules.Dispose();
        base.Dispose(disposing);
    }

    private void CenterCard() =>
        _card.Location = new Point((_background.Width - _card.Width) / 2, (_background.Height - _card.Height) / 2);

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
