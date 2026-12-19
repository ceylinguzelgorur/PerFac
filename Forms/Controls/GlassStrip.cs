namespace PerFac.Forms.Controls;

/// <summary>Kenardan kenara uzanan köşeli cam şerit: ana pencerenin üst çubuğu.</summary>
public class GlassStrip : BackdropPanel
{
    protected override void OnPaintBackground(PaintEventArgs e)
    {
        base.OnPaintBackground(e);
        PaintGlass(e.Graphics, e.ClipRectangle);
        using var line = new Pen(AppTheme.GlassBorder);
        e.Graphics.DrawLine(line, 0, Height - 1, Width, Height - 1);
    }

    /// <summary>Verilen alana kenarlıksız cam dolguyu sürer.</summary>
    public static void PaintGlass(Graphics graphics, Rectangle area)
    {
        using var fill = new SolidBrush(AppTheme.Glass);
        graphics.FillRectangle(fill, area);
    }
}
