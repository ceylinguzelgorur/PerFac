using System.Runtime.InteropServices;
using DevExpress.XtraEditors;

namespace PerFac.Forms.Controls;

/// <summary>Ana pencerede açılan ekranların ortak üst sınıfı: cam görünümünün arka planı.</summary>
public abstract class ScreenControl : XtraUserControl
{
    protected ScreenControl()
    {
        DoubleBuffered = true;
        BackColor = Color.Transparent;
        ForeColor = AppTheme.Text;
    }

    protected override void OnPaintBackground(PaintEventArgs e) => Backdrop.Paint(this, e.Graphics, e.ClipRectangle);

    // Windows'un kendi kaydırma çubuğu beyazdır; koyu türü yalnızca tema adıyla istenebilir.
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        SetWindowTheme(Handle, "DarkMode_Explorer", null);
    }

    // Arka plan pencereye sabittir; ekran kaydırılınca eski parçalar kaymış görünmesin diye yeniden çizilir.
    protected override void OnScroll(ScrollEventArgs e)
    {
        base.OnScroll(e);
        Invalidate(true);
    }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        if (VerticalScroll.Visible)
            Invalidate(true);
    }

    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
    private static extern int SetWindowTheme(IntPtr window, string appName, string? idList);
}
