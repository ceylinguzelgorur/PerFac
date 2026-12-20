using System.Drawing.Drawing2D;

namespace PerFac.Forms.Controls;

/// <summary>
/// Cam kart: pencerenin arka plan resmini, üstüne sürülen yarı saydam koyu dolguyu ve ince açık kenarlığı çizer.
/// WinForms'ta gerçek saydamlık olmadığı için arkadaki görüntü yeniden çizilir.
/// </summary>
public class CardPanel : BackdropPanel
{
    public CardPanel()
    {
        Padding = new Padding(16);
    }

    /// <summary>Kenarlık rengi; verilmezse ince açık gri.</summary>
    public Color BorderColor { get; init; } = AppTheme.GlassBorder;

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        base.OnPaintBackground(e);
        PaintGlass(e.Graphics, ClientRectangle, DeviceDpi / 96F, BorderColor);
    }

    /// <summary>Verilen alana yuvarlak köşeli cam yüzeyi çizer.</summary>
    public static void PaintGlass(Graphics graphics, Rectangle bounds, float scale, Color borderColor)
    {
        if (bounds.Width < 2 || bounds.Height < 2)
            return;

        SmoothingMode oldMode = graphics.SmoothingMode;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var area = new RectangleF(bounds.X + 0.5F, bounds.Y + 0.5F, bounds.Width - 1.5F, bounds.Height - 1.5F);
        using GraphicsPath path = CreateRoundedPath(area, 12 * scale);
        using var fill = new SolidBrush(AppTheme.Glass);
        using var border = new Pen(borderColor, scale);
        graphics.FillPath(fill, path);
        graphics.DrawPath(border, path);
        graphics.SmoothingMode = oldMode;
    }

    internal static GraphicsPath CreateRoundedPath(RectangleF bounds, float radius)
    {
        float diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
        var path = new GraphicsPath();
        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
