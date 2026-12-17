using DevExpress.XtraEditors;

namespace PerFac.Forms.Controls;

/// <summary>Henüz yapılmamış ekranların yer tutucusu. Sonraki adımlarda gerçek ekranlar yerini alacak.</summary>
public class EmptyScreenControl : XtraUserControl
{
    public EmptyScreenControl(string title)
    {
        var label = new LabelControl
        {
            Text = title,
            Location = new Point(24, 20)
        };
        label.Appearance.FontSizeDelta = 6;
        Controls.Add(label);
    }
}
