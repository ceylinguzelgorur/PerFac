using System.Drawing.Drawing2D;
using PerFac.Models;

namespace PerFac.Forms.Controls;

/// <summary>İzin durumunu renkli, yuvarlak köşeli bir etiketle gösterir.</summary>
public class StatusBadge : Control
{
    private readonly Color _fill;

    public StatusBadge(LeaveStatus status)
    {
        _fill = AppTheme.GetStatusColor(status);
        Text = Ui.GetLeaveStatusName(status);
        Size = new Size(104, 26);
        BackColor = AppTheme.Card;
        ForeColor = AppTheme.Text;
        Font = new Font("Segoe UI Semibold", 9F);
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                 | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        int diameter = Height - 1;
        using var path = new GraphicsPath();
        path.AddArc(0, 0, diameter, diameter, 90, 180);
        path.AddArc(Width - 1 - diameter, 0, diameter, diameter, 270, 180);
        path.CloseFigure();
        using var brush = new SolidBrush(_fill);
        e.Graphics.FillPath(brush, path);
        TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            Font.Dispose();
        base.Dispose(disposing);
    }
}
