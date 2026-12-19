using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms.Controls;

/// <summary>Kişi kartı: büyük avatar, ad, departman ve rol, küçük ikonlu düğmeler ve iletişim bilgileri.</summary>
public class PersonCard : CardPanel
{
    // Bundan uzun bir soyadı büyük yazıyla karta sığmaz.
    private const int LongWordLength = 16;

    private readonly Bitmap _avatar;
    private readonly FlowLayoutPanel _buttons = new()
    {
        Dock = DockStyle.Top,
        Height = 48,
        WrapContents = false,
        Visible = false // İlk düğme eklenince görünür.
    };

    public PersonCard(EmployeeProfile profile)
    {
        Employee employee = profile.Employee;
        _avatar = Avatars.Create(employee, 192); // Yüksek ekran ölçeğinde de net kalsın diye büyük çizilir.
        Padding = new Padding(22, 22, 22, 16);

        LabelControl name = CreateCentered(employee.FullName,
            employee.FullName.Split(' ').Max(w => w.Length) > LongWordLength ? 2 : 5, AppTheme.Heading);
        LabelControl role = CreateCentered($"{profile.DepartmentName} · {Ui.GetRoleName(employee.Role)}", 0,
            AppTheme.Accent);

        // Dock sırası: son eklenen en üste yerleşir.
        AddInfo("Durum", employee.IsActive ? "Aktif" : "Pasif");
        AddInfo("İşe giriş", employee.HireDate.ToString("d MMMM yyyy"));
        AddInfo("Telefon", employee.Phone ?? "-");
        AddInfo("E-posta", employee.Email);
        AddInfo("Kullanıcı adı", employee.Username);
        Controls.Add(_buttons);
        Controls.Add(role);
        Controls.Add(name);
        Controls.Add(new PictureBox
        {
            Dock = DockStyle.Top,
            Height = 104,
            SizeMode = PictureBoxSizeMode.Zoom,
            Image = _avatar
        });
        _buttons.Resize += (_, _) => CenterButtons();
    }

    /// <summary>Adın altına yalnızca simgeden oluşan küçük bir düğme ekler; ne yaptığı ipucunda yazar.</summary>
    public void AddAction(string toolTip, SvgImage icon, Action onClick)
    {
        var button = new SimpleButton
        {
            Size = new Size(38, 34),
            Margin = new Padding(4, 8, 4, 4),
            ToolTip = toolTip,
            AccessibleName = toolTip
        };
        Ui.SetIcon(button, icon);
        button.ImageOptions.Location = ImageLocation.MiddleCenter;
        button.Click += (_, _) => onClick();
        _buttons.Controls.Add(button);
        _buttons.Visible = true;
        CenterButtons();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _avatar.Dispose();
        base.Dispose(disposing);
    }

    private void CenterButtons()
    {
        int width = _buttons.Controls.Cast<Control>().Sum(c => c.Width + c.Margin.Horizontal);
        _buttons.Padding = new Padding(Math.Max(0, (_buttons.Width - width) / 2), 0, 0, 0);
    }

    private void AddInfo(string caption, string value)
    {
        LabelControl text = Ui.CreateText(value, 0, 24, AppTheme.Text);
        text.ToolTip = value; // Uzun e-posta "..." ile biterse tamamı ipucunda okunur.
        Controls.Add(text);
        LabelControl title = Ui.CreateText(caption, 0, 26, AppTheme.MutedText);
        title.Appearance.TextOptions.VAlignment = VertAlignment.Bottom;
        title.Appearance.FontSizeDelta = -1;
        Controls.Add(title);
    }

    /// <summary>Ortalanmış yazı; uzun ad kesilmez, alt satıra geçer.</summary>
    private static LabelControl CreateCentered(string text, int fontSizeDelta, Color color)
    {
        LabelControl label = Ui.CreateText(text, fontSizeDelta, 30, color);
        label.AutoSizeMode = LabelAutoSizeMode.Vertical;
        label.Padding = new Padding(0, 4, 0, 2);
        label.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
        label.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        return label;
    }
}
