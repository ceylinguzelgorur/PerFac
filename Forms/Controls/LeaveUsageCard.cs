using DevExpress.XtraEditors;
using PerFac.Services;

namespace PerFac.Forms.Controls;

/// <summary>Kalan yıllık izin kutusu: kalan gün büyük yazılır, kullanılan kısım çubukta görünür.</summary>
public class LeaveUsageCard : CardPanel
{
    public LeaveUsageCard(LeaveBalance balance)
    {
        Height = 168;
        Padding = new Padding(24, 18, 24, 20);

        var bar = new ProgressBarControl { Dock = DockStyle.Top, Height = 18 };
        bar.Properties.Maximum = Math.Max(1, balance.TotalDays);
        bar.Properties.ShowTitle = false;
        bar.Properties.StartColor = AppTheme.Accent;
        bar.Properties.EndColor = AppTheme.Accent;
        bar.EditValue = Math.Clamp(balance.UsedDays, 0, bar.Properties.Maximum);

        // Dock sırası: son eklenen en üste yerleşir.
        Controls.Add(bar);
        Controls.Add(Ui.CreateText(
            $"{balance.TotalDays} günün {balance.UsedDays} günü kullanıldı veya bekliyor.",
            0, 30, AppTheme.MutedText));
        Controls.Add(Ui.CreateText($"{balance.RemainingDays} gün", 13, 46, AppTheme.Accent));
        Controls.Add(Ui.CreateText($"{balance.Year} kalan yıllık izin", 2, 30, AppTheme.Heading));
    }
}
