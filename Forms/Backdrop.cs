using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace PerFac.Forms;

/// <summary>
/// Cam görünümünün arkasındaki resim: koyu zeminde bulanık turuncu ve gri ışık lekeleri ya da gömülü bir resim.
/// Lekeler program boyunca bir kez hesaplanır; her pencere yalnızca kendi boyutundaki kopyasını saklar.
/// </summary>
public sealed class Backdrop : IDisposable
{
    private static readonly Lazy<Bitmap> Master = new(CreateMaster);

    private const int CopySource = 0x00CC0020; // SRCCOPY

    private readonly string? _imageResource;
    private Size _copySize;

    // Pencere boyutundaki kopya Windows'un kendi resim biçiminde tutulur. Ekran geçişinde onlarca kez çizildiği
    // için BitBlt kullanılır; Graphics.DrawImage aynı işi 20 kattan fazla yavaş yapıyordu.
    private IntPtr _copyContext;
    private IntPtr _copyBitmap;
    private IntPtr _originalBitmap;

    /// <param name="imageResource">Gömülü resmin adı; boşsa ya da bulunamazsa ışık lekeleri çizilir.</param>
    public Backdrop(string? imageResource = null)
    {
        _imageResource = imageResource;
    }

    ~Backdrop() => ReleaseCopy();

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
        ReleaseCopy();
        GC.SuppressFinalize(this);
    }

    private void Draw(Graphics graphics, Size formSize, Point origin, Rectangle clip)
    {
        if (_copyContext == IntPtr.Zero || _copySize != formSize)
            CreateCopy(formSize);

        // Windows işlevi Graphics'in kaydırmasını bilmez; hedef konuma elle eklenir.
        var offset = graphics.TransformElements.Translation;
        IntPtr target = graphics.GetHdc();
        try
        {
            BitBlt(target, clip.X + (int)offset.X, clip.Y + (int)offset.Y, clip.Width, clip.Height,
                _copyContext, clip.X + origin.X, clip.Y + origin.Y, CopySource);
        }
        finally
        {
            graphics.ReleaseHdc(target);
        }
    }

    private void CreateCopy(Size size)
    {
        ReleaseCopy();
        using Image? image = LoadImage();
        using Bitmap copy = image == null
            ? Resize(Master.Value, size, new Rectangle(Point.Empty, size))
            : Resize(image, size, GetCoverBounds(image.Size, size));
        _copyBitmap = copy.GetHbitmap();
        _copyContext = CreateCompatibleDC(IntPtr.Zero);
        _originalBitmap = SelectObject(_copyContext, _copyBitmap);
        _copySize = size;
    }

    private void ReleaseCopy()
    {
        if (_copyContext == IntPtr.Zero)
            return;

        SelectObject(_copyContext, _originalBitmap);
        DeleteObject(_copyBitmap);
        DeleteDC(_copyContext);
        _copyContext = IntPtr.Zero;
    }

    private Image? LoadImage()
    {
        if (_imageResource == null)
            return null;

        using Stream? stream = typeof(Backdrop).Assembly.GetManifestResourceStream(_imageResource);
        if (stream == null)
            return null;
        using Image image = Image.FromStream(stream);
        return new Bitmap(image); // Kopya, akış kapandıktan sonra da kullanılabilir.
    }

    /// <summary>Resmin oranını bozmadan alanı tümüyle kaplayan yer; taşan kenarlar kırpılır.</summary>
    private static Rectangle GetCoverBounds(Size image, Size area)
    {
        float scale = Math.Max((float)area.Width / image.Width, (float)area.Height / image.Height);
        var size = new Size((int)Math.Ceiling(image.Width * scale), (int)Math.Ceiling(image.Height * scale));
        return new Rectangle(new Point((area.Width - size.Width) / 2, (area.Height - size.Height) / 2), size);
    }

    private static Bitmap Resize(Image source, Size size, Rectangle target)
    {
        var bitmap = new Bitmap(size.Width, size.Height, PixelFormat.Format32bppPArgb);
        using Graphics graphics = Graphics.FromImage(bitmap);
        graphics.InterpolationMode = InterpolationMode.HighQualityBilinear;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        using var attributes = new ImageAttributes();
        attributes.SetWrapMode(WrapMode.TileFlipXY); // Kenarlarda saydam çizgi kalmasın.
        graphics.DrawImage(source, target, 0, 0, source.Width, source.Height, GraphicsUnit.Pixel, attributes);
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

    [DllImport("gdi32.dll")]
    private static extern bool BitBlt(IntPtr target, int x, int y, int width, int height,
        IntPtr source, int sourceX, int sourceY, int operation);

    [DllImport("gdi32.dll")]
    private static extern IntPtr CreateCompatibleDC(IntPtr context);

    [DllImport("gdi32.dll")]
    private static extern IntPtr SelectObject(IntPtr context, IntPtr item);

    [DllImport("gdi32.dll")]
    private static extern bool DeleteObject(IntPtr item);

    [DllImport("gdi32.dll")]
    private static extern bool DeleteDC(IntPtr context);
}
