using DevExpress.XtraEditors;
using PerFac.Forms.Controls;
using PerFac.Services;

namespace PerFac.Forms;

/// <summary>Admin'in "Kartı Gör" ile açtığı pencere: seçilen personelin salt okunur kişi kartı.</summary>
public class PersonCardForm : AppForm
{
    public PersonCardForm(EmployeeProfile profile)
    {
        Text = $"Kişi kartı - {profile.Employee.FullName}";
        ClientSize = new Size(900, 640);
        MinimumSize = new Size(760, 640);
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;

        var closeButton = new SimpleButton { Text = "Kapat", Dock = DockStyle.Right, Width = 110 };
        closeButton.Click += (_, _) => Close();
        CancelButton = closeButton; // Esc de pencereyi kapatır.

        var bottom = new BackdropPanel { Dock = DockStyle.Bottom, Height = 44, Padding = new Padding(0, 10, 4, 0) };
        bottom.Controls.Add(closeButton);
        var body = new BackdropPanel { Dock = DockStyle.Fill, Padding = new Padding(16) };
        body.Controls.Add(new PersonCardView(profile, profile.RecentRequests));
        body.Controls.Add(bottom);
        Controls.Add(body);

        ScaleToScreen();
    }
}
