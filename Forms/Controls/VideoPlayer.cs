using System.ComponentModel;
using System.Runtime.InteropServices;

namespace PerFac.Forms.Controls;

/// <summary>
/// Windows Media Player bileşenini sessiz, düğmesiz ve döngüde çalıştırır. Bileşen Windows'un parçasıdır;
/// ek paket gerektirmez. Bulunamazsa ya da video açılamazsa hata <see cref="Failed"/> veya istisna olarak bildirilir.
/// </summary>
public class VideoPlayer : AxHost
{
    private const string PlayerClassId = "6bf52a52-394a-11d3-b153-00c04f79faa6";
    private const int PlayingState = 3;

    private ConnectionPointCookie? _events;

    public VideoPlayer() : base(PlayerClassId)
    {
        TabStop = false;
    }

    /// <summary>Görüntü gerçekten oynamaya başladı.</summary>
    public event EventHandler? Playing;

    /// <summary>Dosya bozuk, biçimi desteklenmiyor vb.</summary>
    public event EventHandler? Failed;

    /// <summary>Kontrol pencereye eklendikten sonra çağrılır.</summary>
    public void Play(string path)
    {
        dynamic player = GetOcx() ?? throw new InvalidOperationException("Windows Media Player açılamadı.");
        player.uiMode = "none";
        player.enableContextMenu = false;
        player.stretchToFit = true;
        player.settings.volume = 0;
        player.settings.enableErrorDialogs = false;
        player.settings.setMode("loop", true);
        player.URL = path;
    }

    public void SetPaused(bool isPaused)
    {
        dynamic? player = GetOcx();
        if (isPaused)
            player?.controls.pause();
        else
            player?.controls.play();
    }

    /// <summary>Oynatmayı durdurur ve dosyayı bırakır.</summary>
    public void Stop()
    {
        dynamic? player = GetOcx();
        player?.controls.stop();
        player?.close();
    }

    protected override void CreateSink() =>
        _events = new ConnectionPointCookie(GetOcx()!, new EventSink(this), typeof(IPlayerEvents));

    protected override void DetachSink()
    {
        _events?.Disconnect();
        _events = null;
    }

    /// <summary>WMP'nin olay arayüzü (_WMPOCXEvents); yalnızca kullanılan olaylar yazıldı.</summary>
    [ComVisible(true), Guid("6BF52A51-394A-11D3-B153-00C04F79FAA6")]
    [InterfaceType(ComInterfaceType.InterfaceIsIDispatch), EditorBrowsable(EditorBrowsableState.Never)]
    public interface IPlayerEvents
    {
        [DispId(5101)]
        void PlayStateChange(int newState);

        [DispId(5501)]
        void Error();
    }

    [ComVisible(true), ClassInterface(ClassInterfaceType.None)]
    public sealed class EventSink(VideoPlayer owner) : IPlayerEvents
    {
        public void PlayStateChange(int newState)
        {
            if (newState == PlayingState)
                owner.Playing?.Invoke(owner, EventArgs.Empty);
        }

        public void Error() => owner.Failed?.Invoke(owner, EventArgs.Empty);
    }
}
