using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using PerFac.Services.Ai;

namespace PerFac.Forms.Controls;

/// <summary>Asistanın cevabını "Yapay zekâ önerisi" başlığıyla gösteren panel. Karar düğmesi içermez.</summary>
public class AiSummaryPanel : GroupControl
{
    private readonly MemoEdit _text = new() { Dock = DockStyle.Fill, TabStop = false };
    private readonly LabelControl _notice = CreateLabel(AppTheme.WarningText, 24);

    public AiSummaryPanel()
    {
        Text = "Yapay zekâ önerisi";
        Dock = DockStyle.Bottom;
        Height = 175;
        Padding = new Padding(8);

        _text.Properties.ReadOnly = true;
        _text.Properties.BorderStyle = BorderStyles.NoBorder;

        LabelControl privacyInfo = CreateLabel(AppTheme.MutedText, 40);
        privacyInfo.Text = "Yıllık izinde personelin açıklaması yapay zekâ servisine gönderilir; hastalık izninde "
                           + "gönderilmez. Personelin adı ve e-postası gönderilmez. Bu yalnızca bir öneridir, kararı siz verirsiniz.";

        Controls.Add(_text);
        Controls.Add(_notice);
        Controls.Add(privacyInfo);
        Clear();
    }

    public void Clear() => Display("Bir talep seçip \"AI özeti\" düğmesine basın.", null);

    public void ShowWaiting() => Display("Öneri hazırlanıyor...", null);

    public void ShowSummary(AiSummary summary) => Display(summary.Text, summary.FallbackNotice);

    private void Display(string text, string? notice)
    {
        _text.Text = text;
        _notice.Text = notice;
        _notice.Visible = notice != null;
    }

    private static LabelControl CreateLabel(Color color, int height) => new()
    {
        Dock = DockStyle.Bottom,
        AutoSizeMode = LabelAutoSizeMode.None,
        Height = height,
        Appearance = { ForeColor = color, TextOptions = { WordWrap = WordWrap.Wrap } }
    };
}
