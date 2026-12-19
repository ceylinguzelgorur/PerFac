using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace PerFac.Forms;

/// <summary>
/// Cam görünümünün arkasındaki resim: koyu zeminde bulanık turuncu ve gri ışık lekeleri.
/// Lekeler program boyunca bir kez hesaplanır; her pencere yalnızca kendi boyutundaki kopyasını saklar.
/// </summary>
public sealed class Backdrop : IDisposable
{
    private static readonly Lazy<Bitmap> Master = new(CreateMaster);

    private Bitmap? _copy;

    /// <summary>
    /// Kontrolün arkasına denk gelen parçayı çizer. Parça pencereye göre seçilir; bu yüzden yan yana duran
    /// paneller tek bir resmin üstündeymiş gibi görünür.
    /// </summary>
    public static void Paint(Control control, Graphics graphics, Rectangle clip)
    {
        if (control.FindForm() is AppForm { ClientSize: { Width: > 0, Height: > 0 } } form)
            form.Backdrop.Draw(graphics, form.ClientSize, form.PointToClient(control.PointToScreen(Point.Empty)), clip);
        else
            graphics.Clear(AppTheme.Background);
    }

    public void Dispose()
    {
        _copy?.Dispose();
        _copy = null;
    }

    private void Draw(Graphics graphics, Size formSize, Point origin, Rectangle clip)
    {
        if (_copy?.Size != formSize)
        {
            Dispose();
            _copy = Resize(Master.Value, formSize);
        }

        var source = new Rectangle(clip.X + origin.X, clip.Y + origin.Y, clip.Width, clip.Height);
        // Resim saydam değildir ve boyutu aynıdır; karıştırma ve yumuşatma kapatılınca çizim çok ucuzlar.
        GraphicsState state = graphics.Save();
        graphics.CompositingMode = CompositingMode.SourceCopy;
        graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        graphics.PixelOffsetMode = PixelOffsetMode.Half;
        graphics.DrawImage(_copy!, clip, source, GraphicsUnit.Pixel);
        graphics.Restore(state);
    }

    private static Bitmap Resize(Bitmap source, Size size)
    {
        var bitmap = new Bitmap(size.Width, size.Height, PixelFormat.Format32bppPArgb);
        using Graphics graphics = Graphics.FromImage(bitmap);
        graphics.InterpolationMode = InterpolationMode.HighQualityBilinear;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        using var attributes = new ImageAttributes();
        attributes.SetWrapMode(WrapMode.TileFlipXY); // Kenarlarda saydam çizgi kalmasın.
        graphics.DrawImage(source, new Rectangle(Point.Empty, size), 0, 0, source.Width, source.Height,
            GraphicsUnit.Pixel, attributes);
        return bitmap;
    }

    // Küçük çizilip büyütüldüğü için hem ucuzdur hem de kenarları kendiliğinden yumuşar.
    private static Bitmap CreateMaster()
    {
        var bitmap = new Bitmap(640, 400, PixelFormat.Format32bppPArgb);
        using Graphics graphics = Graphics.FromImage(bitmap);
        graphics.Clear(AppTheme.Background);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        AddLight(graphics, new RectangleF(-170, -190, 460, 420), AppTheme.Accent, 92);
        AddLight(graphics, new RectangleF(400, 190, 420, 360), AppTheme.Accent, 72);
        AddLight(graphics, new RectangleF(300, -200, 480, 380), AppTheme.ChartGray, 62);
        AddLight(graphics, new RectangleF(-120, 230, 420, 330), AppTheme.ChartGray, 52);
        return bitmap;
    }

    /// <summary>Ortadan kenara doğru sönen bir ışık lekesi.</summary>
    private static void AddLight(Graphics graphics, RectangleF bounds, Color color, int alpha)
    {
        using var path = new GraphicsPath();
        path.AddEllipse(bounds);
        using var brush = new PathGradientBrush(path);
        brush.InterpolationColors = new ColorBlend
        {
            // 0 kenar, 1 merkezdir. Ara duraklar ışığın keskin bir halka gibi bitmesini önler.
            Positions = [0F, 0.3F, 0.65F, 1F],
            Colors =
            [
                Color.FromArgb(0, color), Color.FromArgb(alpha / 8, color), Color.FromArgb(alpha / 2, color),
                Color.FromArgb(alpha, color)
            ]
        };
        graphics.FillPath(brush, path);
    }
}
