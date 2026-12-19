using DevExpress.XtraEditors;
using PerFac.Models;

namespace PerFac.Forms.Controls;

/// <summary>Son izin taleplerini satır satır gösteren kart: tür, tarih, gün sayısı ve renkli durum.</summary>
public class RecentLeavesCard : CardPanel
{
    private const int RowHeight = 62;

    public RecentLeavesCard(List<LeaveRequest> requests)
    {
        Padding = new Padding(22, 16, 22, 18);
        Height = Padding.Vertical + 36 + Math.Max(1, requests.Count) * RowHeight;

        // Dock sırası: son eklenen en üste yerleşir; bu yüzden satırlar tersten eklenir.
        foreach (LeaveRequest request in Enumerable.Reverse(requests))
            Controls.Add(CreateRow(request));
        if (requests.Count == 0)
            Controls.Add(Ui.CreateText("Henüz izin talebi yok.", 0, 40, AppTheme.MutedText));
        Controls.Add(Ui.CreateText("Son izin talepleri", 2, 36, AppTheme.Text));
    }

    private static Panel CreateRow(LeaveRequest request)
    {
        var row = new Panel { Dock = DockStyle.Top, Height = RowHeight, Padding = new Padding(0, 6, 0, 6) };
        var texts = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 0, 4, 0) };
        texts.Controls.Add(Ui.CreateText($"{Ui.DescribeDates(request)} · {request.DayCount} gün", 0, 24,
            AppTheme.MutedText));
        LabelControl title = Ui.CreateText(Ui.GetLeaveKindName(request.LeaveKind), 0, 26, AppTheme.Text);
        title.Appearance.FontStyleDelta = FontStyle.Bold;
        texts.Controls.Add(title);

        // Etiket satırın ortasında dursun diye üstten boşluklu bir panele konur.
        var badgeArea = new Panel { Dock = DockStyle.Right, Width = 108 };
        badgeArea.Controls.Add(new StatusBadge(request.Status) { Location = new Point(2, 12) });

        row.Controls.Add(texts);
        row.Controls.Add(badgeArea);
        row.Controls.Add(new Panel
        {
            Dock = DockStyle.Left,
            Width = 4,
            BackColor = AppTheme.GetStatusColor(request.Status)
        });
        return row;
    }
}
