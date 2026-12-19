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
}
