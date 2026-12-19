using System.Drawing.Drawing2D;

namespace PerFac.Forms.Controls;

/// <summary>Yuvarlak köşeli, hafif gölgeli beyaz kart. İçine konan kontroller beyaz zeminde görünür.</summary>
public class CardPanel : Panel
{
    private const int ShadowSize = 4;

    public CardPanel()
    {
        BackColor = AppTheme.Card;
        ForeColor = AppTheme.Text;
        Padding = new Padding(16);
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint
                 | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        Graphics graphics = e.Graphics;
        graphics.Clear(AppTheme.Background);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        float scale = DeviceDpi / 96F;
        float shadow = ShadowSize * scale;
        float radius = 12 * scale;
        var card = new RectangleF(shadow, shadow / 2, Width - 2 * shadow - 1, Height - 2 * shadow - 1);

        // Gölge: kartın altına doğru kayan, dışarı doğru açılan birkaç saydam katman.
        for (float offset = shadow; offset > 0; offset -= scale)
        {
            RectangleF layer = RectangleF.Inflate(card, offset / 2, offset / 2);
            layer.Offset(0, shadow / 2);
            using GraphicsPath shadowPath = CreateRoundedPath(layer, radius + offset / 2);
            using var shadowBrush = new SolidBrush(Color.FromArgb(10, AppTheme.AccentDark));
            graphics.FillPath(shadowBrush, shadowPath);
        }

        using GraphicsPath path = CreateRoundedPath(card, radius);
        using var brush = new SolidBrush(BackColor);
        using var border = new Pen(AppTheme.CardBorder, scale);
        graphics.FillPath(brush, path);
        graphics.DrawPath(border, path);
    }

    private static GraphicsPath CreateRoundedPath(RectangleF bounds, float radius)
    {
        float diameter = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
