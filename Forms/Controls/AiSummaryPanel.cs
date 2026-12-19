using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using PerFac.Services.Ai;

namespace PerFac.Forms.Controls;

/// <summary>Asistanın cevabını "Yapay zekâ önerisi" başlığıyla gösteren cam kart. Karar düğmesi içermez.</summary>
public class AiSummaryPanel : BackdropPanel
{
    private readonly MemoEdit _text = new() { Dock = DockStyle.Fill, TabStop = false };
    private readonly LabelControl _notice = CreateLabel(AppTheme.WarningText, 24);

    public AiSummaryPanel()
    {
        Dock = DockStyle.Bottom;
        Height = 190;
        Padding = new Padding(16, 0, 16, 16); // Kart, üstündeki tabloyla aynı hizada dursun.

        _text.Properties.ReadOnly = true;
        _text.Properties.BorderStyle = BorderStyles.NoBorder;
        _text.Properties.Appearance.BackColor = _text.Properties.AppearanceReadOnly.BackColor = AppTheme.Card;

        LabelControl privacyInfo = CreateLabel(AppTheme.MutedText, 40);
        privacyInfo.Text = "Yıllık izinde personelin açıklaması yapay zekâ servisine gönderilir; hastalık izninde "
                           + "gönderilmez. Personelin adı ve e-postası gönderilmez. Bu yalnızca bir öneridir, kararı siz verirsiniz.";

        // Dock sırası: son eklenen kenara önce yerleşir.
        var card = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(16, 10, 16, 10) };
        card.Controls.Add(_text);
        card.Controls.Add(_notice);
        card.Controls.Add(privacyInfo);
        card.Controls.Add(Ui.CreateText("Yapay zekâ önerisi", 1, 28, AppTheme.Heading));
        Controls.Add(card);
        _text.SizeChanged += (_, _) => UpdateScrollBar();
        Clear();
    }

    public void Clear() => Display("Bir talep seçip \"AI özeti\" düğmesine basın.", null);

    public void ShowWaiting() => Display("Öneri hazırlanıyor...", null);

    public void ShowSummary(AiSummary summary) => Display(summary.Text, summary.FallbackNotice);

    private void Display(string text, string? notice)
    {
        _text.Text = text;
        UpdateScrollBar();
        _notice.Text = notice;
        _notice.Visible = notice != null;
    }

    /// <summary>Kaydırma çubuğu yalnızca yazı sığmayınca görünür.</summary>
    private void UpdateScrollBar()
    {
        Size size = TextRenderer.MeasureText(_text.Text, _text.Font,
            new Size(Math.Max(1, _text.Width - LogicalToDeviceUnits(24)), int.MaxValue), TextFormatFlags.WordBreak);
        _text.Properties.ScrollBars = size.Height > _text.Height - LogicalToDeviceUnits(8)
            ? ScrollBars.Vertical
            : ScrollBars.None;
    }

    private static LabelControl CreateLabel(Color color, int height) => new()
    {
        Dock = DockStyle.Bottom,
        AutoSizeMode = LabelAutoSizeMode.None,
        Height = height,
        Appearance = { ForeColor = color, TextOptions = { WordWrap = WordWrap.Wrap } }
    };
}
