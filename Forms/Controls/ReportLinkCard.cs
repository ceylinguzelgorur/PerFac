using DevExpress.Utils.Svg;

namespace PerFac.Forms.Controls;

/// <summary>Ana sayfadaki rapor kısayolu: simge, başlık ve kısa açıklama. Tıklanınca ya da Enter'a basılınca çalışır.</summary>
public class ReportLinkCard : CardPanel
{
    private const TextFormatFlags TextFlags = TextFormatFlags.Left | TextFormatFlags.NoPadding
                                              | TextFormatFlags.EndEllipsis | TextFormatFlags.WordBreak;

    private readonly string _title;
    private readonly string _note;
    private readonly SvgImage _icon;
    private bool _isHot;

    public ReportLinkCard(string title, string note, SvgImage icon, Action onClick)
    {
        _title = title;
        _note = note;
        _icon = icon;
        Cursor = Cursors.Hand;
        TabStop = true;
        AccessibleName = title;
        AccessibleRole = AccessibleRole.PushButton;
        SetStyle(ControlStyles.Selectable, true);
        Click += (_, _) => onClick();
        KeyDown += (_, e) =>
        {
            if (e.KeyCode is Keys.Enter or Keys.Space)
                onClick();
        };
    }

    protected override void OnMouseEnter(EventArgs e) => SetHot(true, e, base.OnMouseEnter);

    protected override void OnMouseLeave(EventArgs e) => SetHot(false, e, base.OnMouseLeave);

    protected override void OnGotFocus(EventArgs e) => SetHot(true, e, base.OnGotFocus);

    protected override void OnLostFocus(EventArgs e) => SetHot(false, e, base.OnLostFocus);

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        float scale = DeviceDpi / 96F;
        int Scale(int value) => (int)(value * scale);

        if (_isHot)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var path = CreateRoundedPath(new RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F), 12 * scale);
            using var fill = new SolidBrush(AppTheme.GlassHover);
            using var border = new Pen(AppTheme.Accent, scale);
            e.Graphics.FillPath(fill, path);
            e.Graphics.DrawPath(border, path);
        }

        int iconSize = Scale(26);
        using Bitmap icon = AppIcons.Render(_icon, iconSize, AppTheme.Accent);
        e.Graphics.DrawImage(icon, Scale(14), Scale(14), iconSize, iconSize);

        int left = Scale(52), width = Width - left - Scale(12);
        using var titleFont = new Font(Font, FontStyle.Bold);
        var titleArea = new Rectangle(left, Scale(11), width, Height - Scale(16));
        // Uzun başlık ikinci satıra geçer; açıklama kalan yere yazılır.
        Size titleSize = TextRenderer.MeasureText(e.Graphics, _title, titleFont, titleArea.Size, TextFlags);
        titleArea.Height = Math.Min(titleSize.Height, titleFont.Height * 2);
        TextRenderer.DrawText(e.Graphics, _title, titleFont, titleArea, AppTheme.Heading, TextFlags);
        int noteTop = titleArea.Bottom + Scale(3);
        int noteLines = Math.Clamp((Height - noteTop - Scale(6)) / Font.Height, 1, 2); // Yarım satır görünmesin.
        TextRenderer.DrawText(e.Graphics, _note, Font,
            new Rectangle(left, noteTop, width, noteLines * Font.Height), AppTheme.MutedText, TextFlags);
    }

    private void SetHot(bool isHot, EventArgs e, Action<EventArgs> raise)
    {
        raise(e);
        _isHot = isHot || Focused;
        Invalidate();
    }
}
