using DevExpress.XtraBars.Navigation;

namespace PerFac.Forms.Controls;

/// <summary>Arkasında pencerenin ışık lekeleri görünen yan menü.</summary>
public class GlassMenu : AccordionControl
{
    public GlassMenu()
    {
        BackColor = Color.Transparent;
        Appearance.AccordionControl.BackColor = Color.Transparent;
    }

    protected override void OnPaintBackground(PaintEventArgs e) => PaintGlass(this, e);

    protected override void OnPaint(PaintEventArgs e)
    {
        PaintGlass(this, e);
        base.OnPaint(e);
    }

    /// <summary>Menünün ve menü düğmesinin ortak zemini.</summary>
    public static void PaintGlass(Control control, PaintEventArgs e)
    {
        Backdrop.Paint(control, e.Graphics, e.ClipRectangle);
        GlassStrip.PaintGlass(e.Graphics, e.ClipRectangle);
    }
}
