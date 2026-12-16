using DevExpress.XtraEditors;

namespace PerFac.Forms;

/// <summary>Ana pencere. Role göre menü Adım 2'de eklenecek.</summary>
public class MainForm : XtraForm
{
    public MainForm()
    {
        Text = "PerFac";
        ClientSize = new Size(1100, 700);
        StartPosition = FormStartPosition.CenterScreen;
    }
}
