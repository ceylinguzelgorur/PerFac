using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using Timer = System.Windows.Forms.Timer;

namespace PerFac.Forms.Controls;

/// <summary>
/// Giriş ekranının sağındaki tanıtım alanı: yavaşça yükselen yarı saydam baloncuklar ve üstünde kısa bilgiler.
/// Programdaki tek animasyon budur; alan görünmüyorken zamanlayıcı durur.
/// </summary>
public class BrandPanel : BackdropPanel
{
    private const int FrameInterval = 50; // Saniyede en çok 20 kare

    private static readonly string[] Features =
    [
        "İzin talepleri tek yerde",
        "Evrak takibi",
        "Yapay zekâ destekli onay"
    ];

    private readonly Timer _timer = new() { Interval = FrameInterval };
    private readonly Bubble[] _bubbles = CreateBubbles();

    // Yazılar ve baloncuklar bir kez resme çizilir; her karede yalnızca bu hazır resimler kopyalanır.
    private Bitmap? _textLayer;

    public BrandPanel()
    {
        _timer.Tick += (_, _) => MoveBubbles();
        AccessibleName = $"{Ui.AppName}: {string.Join(", ", Features)}"; // Çizilen yazıyı ekran okuyucu göremez.
    }

    /// <summary>Baloncukları yürütür ya da dondurur; gizli alanda hiç başlamaz.</summary>
    public void SetAnimated(bool isAnimated) => _timer.Enabled = isAnimated && Visible && !IsDisposed;

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        SetAnimated(Visible);
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        ReleaseImages();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timer.Dispose();
            ReleaseImages();
        }
        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        float scale = DeviceDpi / 96F;
        foreach (Bubble bubble in _bubbles)
        {
            Rectangle bounds = GetBounds(bubble, scale);
            if (bounds.IntersectsWith(e.ClipRectangle))
                e.Graphics.DrawImage(bubble.Image ??= CreateBubbleImage(bubble, bounds.Size, scale), bounds);
        }

        _textLayer ??= CreateTextLayer(scale);
        e.Graphics.DrawImage(_textLayer, new Rectangle(0, (Height - _textLayer.Height) / 2,
            _textLayer.Width, _textLayer.Height));
    }

    private void ReleaseImages()
    {
        _textLayer?.Dispose();
        _textLayer = null;
        foreach (Bubble bubble in _bubbles ?? []) // Üst sınıfın kurucusunda henüz null'dır.
        {
            bubble.Image?.Dispose();
            bubble.Image = null;
        }
    }

    /// <summary>Her karede yalnızca baloncukların eski ve yeni yerleri yeniden çizilir.</summary>
    private void MoveBubbles()
    {
        float scale = DeviceDpi / 96F;
        foreach (Bubble bubble in _bubbles)
        {
            Rectangle old = GetBounds(bubble, scale);
            bubble.Move();
            Rectangle current = GetBounds(bubble, scale);
            if (current == old)
                continue;

            Invalidate(old);
            Invalidate(current);
        }
    }

    private Rectangle GetBounds(Bubble bubble, float scale)
    {
        int size = (int)(bubble.Size * scale);
        // X ve Y, alanın genişliğine ve yüksekliğine oranlıdır; Y alttan (1) üste (0) azalır.
        return new Rectangle((int)(bubble.X * Width) - size / 2, (int)(bubble.Y * (Height + size)) - size, size, size);
    }

    private static Bitmap CreateBubbleImage(Bubble bubble, Size size, float scale)
    {
        var image = new Bitmap(size.Width, size.Height, PixelFormat.Format32bppPArgb);
        using Graphics graphics = Graphics.FromImage(image);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var circle = new RectangleF(scale, scale, size.Width - 2 * scale - 1, size.Height - 2 * scale - 1);
        using var fill = new SolidBrush(Color.FromArgb(bubble.Alpha, bubble.Color));
        using var edge = new Pen(Color.FromArgb(bubble.Alpha + 22, bubble.Color), scale);
        graphics.FillEllipse(fill, circle);
        graphics.DrawEllipse(edge, circle);
        return image;
    }

    private Bitmap CreateTextLayer(float scale)
    {
        // Koordinatlar %100 ölçeğe göredir; yazıların puan boyutu ekran ölçeğiyle kendiliğinden büyür.
        var image = new Bitmap(Math.Max(1, Width), (int)(240 * scale), PixelFormat.Format32bppPArgb);
        image.SetResolution(DeviceDpi, DeviceDpi);
        using Graphics graphics = Graphics.FromImage(image);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.TextRenderingHint = TextRenderingHint.AntiAlias; // ClearType saydam zeminde kirli kenar bırakır.

        using var titleFont = new Font("Segoe UI Semibold", 30F);
        using var textFont = new Font("Segoe UI", 12F);
        using var title = new SolidBrush(AppTheme.Heading);
        using var text = new SolidBrush(AppTheme.Text);
        float left = 44 * scale;
        graphics.DrawString(Ui.AppName, titleFont, title, left - 6 * scale, 0);

        float top = 90 * scale;
        foreach (string feature in Features)
        {
            DrawCheckMark(graphics, left, top, scale);
            graphics.DrawString(feature, textFont, text, left + 34 * scale, top - scale);
            top += 44 * scale;
        }
        return image;
    }

    private static void DrawCheckMark(Graphics graphics, float x, float y, float scale)
    {
        using var fill = new SolidBrush(Color.FromArgb(60, AppTheme.Accent));
        graphics.FillEllipse(fill, x, y, 24 * scale, 24 * scale);
        using var pen = new Pen(AppTheme.Accent, 2 * scale) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        graphics.DrawLines(pen,
        [
            new PointF(x + 7 * scale, y + 12.5F * scale),
            new PointF(x + 10.5F * scale, y + 16 * scale),
            new PointF(x + 17 * scale, y + 8.5F * scale)
        ]);
    }

    private static Bubble[] CreateBubbles()
    {
        var random = new Random(8); // Sabit tohum: baloncuklar her açılışta aynı dengeli düzende başlar.
        return Enumerable.Range(0, 11).Select(i => new Bubble
        {
            X = (i + 0.5F) / 11,
            Y = random.NextSingle(),
            Size = 22 + random.Next(74),
            Speed = 0.0008F + random.NextSingle() * 0.0012F,
            Alpha = 22 + random.Next(26),
            Color = i % 2 == 0 ? AppTheme.Accent : AppTheme.ChartGray
        }).ToArray();
    }

    private sealed class Bubble
    {
        public required float X { get; init; }
        public required float Y { get; set; }
        public required int Size { get; init; }
        public required float Speed { get; init; }
        public required int Alpha { get; init; }
        public required Color Color { get; init; }
        public Bitmap? Image { get; set; }

        /// <summary>Yavaşça yükselir; üstten çıkınca alttan yeniden girer.</summary>
        public void Move() => Y = Y > 0 ? Y - Speed : 1;
    }
}
