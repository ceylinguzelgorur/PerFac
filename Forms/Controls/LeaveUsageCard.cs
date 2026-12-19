using DevExpress.XtraEditors;
using PerFac.Services;

namespace PerFac.Forms.Controls;

/// <summary>Bir yılın yıllık izin kullanımını ilerleme çubuğuyla gösteren kart.</summary>
public class LeaveUsageCard : CardPanel
{
    public LeaveUsageCard(LeaveBalance balance)
    {
        Height = 130;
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
            $"{balance.TotalDays} günün {balance.UsedDays} günü kullanıldı veya bekliyor, {balance.RemainingDays} gün kaldı.",
            0, 32, AppTheme.MutedText));
        Controls.Add(Ui.CreateText($"{balance.Year} yıllık izin kullanımı", 2, 32, AppTheme.Text));
    }
}
