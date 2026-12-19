using DevExpress.XtraEditors;
using PerFac.Forms.Controls;

namespace PerFac.Forms;

/// <summary>Geçici şifreyi Admin'e bir kez gösterir. Pencere kapanınca şifre bir daha görüntülenemez.</summary>
public class TemporaryPasswordForm : AppForm
{
    public TemporaryPasswordForm(string fullName, string password)
    {
        Text = "Geçici şifre";
        ClientSize = new Size(440, 260);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;

        // Salt okunur kutu: şifre fareyle seçilip kopyalanabilir ama değiştirilemez.
        var passwordBox = new TextEdit { Text = password, Dock = DockStyle.Top };
        passwordBox.Properties.ReadOnly = true;
        passwordBox.Properties.Appearance.FontSizeDelta = 6;
        passwordBox.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

        var closeButton = new SimpleButton { Text = "Kapat", Dock = DockStyle.Right, Width = 110 };
        AppTheme.MakePrimary(closeButton);
        closeButton.Click += (_, _) => Close();
        AcceptButton = CancelButton = closeButton;

        // Dock sırası: son eklenen en üste yerleşir.
        var card = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(22, 14, 22, 14) };
        card.Controls.Add(Ui.CreateText("İlk girişte yeni şifre belirlemesi zorunludur.", 0, 28, AppTheme.MutedText));
        card.Controls.Add(Ui.CreateText("Bu şifre bir daha gösterilmez; şimdi not alıp kişiye iletin.", 0, 32,
            AppTheme.WarningText));
        card.Controls.Add(passwordBox);
        card.Controls.Add(Ui.CreateText(fullName, 2, 38, AppTheme.Heading));

        var bottom = new BackdropPanel { Dock = DockStyle.Bottom, Height = 44, Padding = new Padding(0, 10, 4, 0) };
        bottom.Controls.Add(closeButton);
        var body = new BackdropPanel { Dock = DockStyle.Fill, Padding = new Padding(16) };
        body.Controls.Add(card);
        body.Controls.Add(bottom);
        Controls.Add(body);

        ScaleToScreen();
    }
}
