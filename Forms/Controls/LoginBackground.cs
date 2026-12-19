using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace PerFac.Forms.Controls;

/// <summary>
/// Giriş ekranının arka planı: döngüde oynayan sessiz video. Video hazır olana kadar ya da hiç açılamazsa
/// programa gömülü resim görünür; bu yüzden girişi hiçbir zaman engellemez.
/// </summary>
public class LoginBackground : Panel
{
    private const string ImageResource = "PerFac.Resources.giris_background.jpg";

    private static readonly string VideoPath =
        Path.Combine(AppContext.BaseDirectory, "Resources", "giris_background.mp4");

    private readonly Image? _image = LoadImage();
    private Bitmap? _scaledImage; // Resim her çizimde değil, yalnızca alanın boyutu değişince ölçeklenir.
    private VideoPlayer? _player;
    private bool _isPlaying;
    private bool _isPaused;
    private bool _restartOnResume;

    public LoginBackground()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = AppTheme.Background;
    }

    /// <summary>Videoyu başlatır. Pencere göründükten sonra çağrılır; hata olursa resim kalır.</summary>
    public void StartVideo()
    {
        if (_player != null || !File.Exists(VideoPath))
            return;

        try
        {
            _player = new VideoPlayer { Bounds = GetPlayerBounds() };
            _player.Playing += (_, _) => ShowVideo();
            _player.Failed += (_, _) => HandleFailure();
            Controls.Add(_player);
            _player.SendToBack(); // Giriş kartı videonun üstünde kalsın.
            _player.Play(VideoPath);
        }
        catch (Exception) // WMP kurulu değil, COM hatası vb.: arka plan girişten önemli değildir.
        {
            StopVideo();
        }
    }

    /// <summary>Simge durumundaki pencerede video boşuna oynamasın.</summary>
    public void SetPaused(bool isPaused)
    {
        if (_isPaused == isPaused)
            return;

        _isPaused = isPaused;
        try
        {
            _player?.SetPaused(isPaused);
        }
        catch (Exception)
        {
            HandleFailure();
        }

        if (!isPaused && _restartOnResume)
        {
            _restartOnResume = false;
            RunLater(StartVideo);
        }
    }

    /// <summary>Videoyu kapatır ve bileşeni siler; arkadaki resim görünür.</summary>
    public void StopVideo()
    {
        VideoPlayer? player = _player;
        _player = null;
        _isPlaying = false;
        if (player == null)
            return;

        try
        {
            player.Stop();
        }
        catch (Exception)
        {
            // Hiç açılamamış bileşen durdurulamaz; aşağıda yine de silinir.
        }

        try
        {
            Controls.Remove(player);
            player.Dispose();
        }
        catch (Exception)
        {
            // Bozuk bir COM bileşeni silinirken de hata verebilir; giriş bundan etkilenmesin.
        }
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        if (_player != null)
            _player.Bounds = GetPlayerBounds();
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        if (_image == null || ClientSize.Width == 0 || ClientSize.Height == 0)
        {
            base.OnPaintBackground(e);
            return;
        }

        if (_scaledImage?.Size != ClientSize)
        {
            _scaledImage?.Dispose();
            _scaledImage = ScaleImage(_image, ClientSize);
        }
        e.Graphics.DrawImageUnscaled(_scaledImage, 0, 0);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            StopVideo();
            _scaledImage?.Dispose();
            _image?.Dispose();
        }
        base.Dispose(disposing);
    }

    private static Image? LoadImage()
    {
        using Stream? stream = typeof(LoginBackground).Assembly.GetManifestResourceStream(ImageResource);
        if (stream == null)
            return null;
        using Image image = Image.FromStream(stream);
        return new Bitmap(image); // Kopya, akış kapandıktan sonra da kullanılabilir.
    }

    private static Bitmap ScaleImage(Image image, Size size)
    {
        var bitmap = new Bitmap(size.Width, size.Height, PixelFormat.Format32bppPArgb);
        using Graphics graphics = Graphics.FromImage(bitmap);
        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        graphics.DrawImage(image, GetCoverBounds(image.Size, size));
        return bitmap;
    }

    /// <summary>Görüntünün oranını bozmadan alanı tümüyle kaplayan yer; taşan kenarlar kırpılır.</summary>
    private static Rectangle GetCoverBounds(Size image, Size area)
    {
        float scale = Math.Max((float)area.Width / image.Width, (float)area.Height / image.Height);
        var size = new Size((int)Math.Ceiling(image.Width * scale), (int)Math.Ceiling(image.Height * scale));
        return new Rectangle(new Point((area.Width - size.Width) / 2, (area.Height - size.Height) / 2), size);
    }

    /// <summary>Resim videonun bir karesidir, oranları aynıdır. Video oynamaya başlayana kadar alanın dışında durur.</summary>
    private Rectangle GetPlayerBounds()
    {
        Rectangle bounds = GetCoverBounds(_image?.Size ?? new Size(16, 9), ClientSize);
        if (!_isPlaying)
            bounds.X = -bounds.Width - 10;
        return bounds;
    }

    private void ShowVideo()
    {
        if (_player == null || _isPlaying)
            return;

        _isPlaying = true;
        _player.Bounds = GetPlayerBounds();
    }

    /// <summary>
    /// Video kapanır, resim kalır. WMP tam başa dönerken duraklatılırsa da hata verir; bu arıza sayılmaz,
    /// pencere geri gelince video yeniden başlatılır.
    /// </summary>
    private void HandleFailure()
    {
        _restartOnResume = _isPaused;
        RunLater(StopVideo); // Bileşen, kendi olayı bitmeden silinemez.
    }

    private void RunLater(Action action)
    {
        if (IsHandleCreated && !IsDisposed)
            BeginInvoke(action);
    }
}
