using System.Drawing.Drawing2D;

namespace PerFac.Forms.Controls;

/// <summary>Yuvarlak köşeli renkli etiket ("Bekliyor", "9 gün"). Tabloda ve pencerede aynı çizim kullanılır.</summary>
public class Badge : Control
{
    private readonly Color _fill;

    public Badge(Color fill)
    {
        _fill = fill;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                 | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw
                 | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }

    /// <summary>Etiketi verilen alanın ortasına çizer; genişliği yazıya göre belirlenir.</summary>
    public static void Draw(Graphics graphics, Rectangle area, string text, Color fill, Font font)
    {
        const TextFormatFlags flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                                      | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis;
        Size textSize = TextRenderer.MeasureText(graphics, text, font, area.Size, flags);
        int height = Math.Min(area.Height - 4, textSize.Height + textSize.Height / 3);
        int width = Math.Min(area.Width - 8, textSize.Width + height);
        if (height <= 0 || width <= height)
            return;

        var bounds = new Rectangle(area.X + (area.Width - width) / 2, area.Y + (area.Height - height) / 2,
            width, height);
        SmoothingMode oldMode = graphics.SmoothingMode;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, height, height, 90, 180);
        path.AddArc(bounds.Right - height, bounds.Y, height, height, 270, 180);
        path.CloseFigure();
        using var brush = new SolidBrush(fill);
        graphics.FillPath(brush, path);
        graphics.SmoothingMode = oldMode;
        TextRenderer.DrawText(graphics, text, font, bounds, AppTheme.GetTextColorOn(fill), flags);
    }

    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e) =>
        Draw(e.Graphics, ClientRectangle, Text, _fill, Font);
}
