using System.Drawing.Drawing2D;

namespace PerFac.Forms.Controls;

/// <summary>Giriş ekranının sağındaki indigo geçişli tanıtım alanı. Resim dosyası kullanmaz, her şeyi kendisi çizer.</summary>
public class BrandPanel : Panel
{
    private static readonly string[] Features =
    [
        "İzin talepleri tek yerde",
        "Evrak takibi",
        "Yapay zekâ destekli onay"
    ];

    public BrandPanel()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint
                 | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        AccessibleName = $"{Ui.AppName}: {string.Join(", ", Features)}"; // Çizilen yazıyı ekran okuyucu göremez.
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (ClientSize.Width == 0 || ClientSize.Height == 0)
            return;

        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var background = new LinearGradientBrush(ClientRectangle, AppTheme.MenuBackground, AppTheme.Accent, 50F);
        graphics.FillRectangle(background, ClientRectangle);

        // Köşelerde hafif görünen iki daire, düz zemini canlandırır.
        float scale = DeviceDpi / 96F;
        using var circle = new SolidBrush(Color.FromArgb(18, Color.White));
        graphics.FillEllipse(circle, Width - 150 * scale, -90 * scale, 240 * scale, 240 * scale);
        graphics.FillEllipse(circle, -110 * scale, Height - 130 * scale, 240 * scale, 240 * scale);

        // Koordinatlar %100 ölçeğe göredir; yazıların puan boyutu ekran ölçeğiyle kendiliğinden büyür.
        float left = 44 * scale;
        float top = Height / 2F - 120 * scale;
        using var titleFont = new Font("Segoe UI Semibold", 30F);
        using var textFont = new Font("Segoe UI", 12F);
        using var white = new SolidBrush(Color.White);
        using var soft = new SolidBrush(AppTheme.MenuText);
        graphics.DrawString(Ui.AppName, titleFont, white, left - 6 * scale, top);

        top += 90 * scale;
        foreach (string feature in Features)
        {
            DrawCheckMark(graphics, left, top, scale);
            graphics.DrawString(feature, textFont, soft, left + 34 * scale, top - scale);
            top += 44 * scale;
        }
    }

    private static void DrawCheckMark(Graphics graphics, float x, float y, float scale)
    {
        using var fill = new SolidBrush(Color.FromArgb(50, Color.White));
        graphics.FillEllipse(fill, x, y, 24 * scale, 24 * scale);
        using var pen = new Pen(Color.White, 2 * scale) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        graphics.DrawLines(pen,
        [
            new PointF(x + 7 * scale, y + 12.5F * scale),
            new PointF(x + 10.5F * scale, y + 16 * scale),
            new PointF(x + 17 * scale, y + 8.5F * scale)
        ]);
    }
}
