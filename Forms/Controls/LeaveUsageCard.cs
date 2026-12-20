using DevExpress.XtraEditors;
using PerFac.Services;

namespace PerFac.Forms.Controls;

/// <summary>Kalan yıllık izin kutusu: kalan gün büyük yazılır, kullanılan kısım çubukta görünür.</summary>
public class LeaveUsageCard : CardPanel
{
    private const int NextYearHeight = 28;

    /// <param name="nextYear">
    /// Gelecek yılın özeti. Her yılın hakkı ayrıdır; o yıla izin alındıysa alta ikinci satır olarak yazılır.
    /// </param>
    public LeaveUsageCard(LeaveBalance balance, LeaveBalance nextYear)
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
        if (nextYear.UsedDays > 0)
        {
            Height += NextYearHeight;
            Controls.Add(Ui.CreateText(
                $"{nextYear.Year}: {nextYear.UsedDays} gün kullanıldı veya bekliyor, {nextYear.RemainingDays} gün kaldı",
                0, NextYearHeight, AppTheme.Text));
        }
        Controls.Add(bar);
        Controls.Add(Ui.CreateText(
            $"{balance.TotalDays} günün {balance.UsedDays} günü kullanıldı veya bekliyor.",
            0, 30, AppTheme.MutedText));
        Controls.Add(Ui.CreateText($"{balance.RemainingDays} gün", 13, 46, AppTheme.Accent));
        Controls.Add(Ui.CreateText($"{balance.Year} kalan yıllık izin", 2, 30, AppTheme.Heading));
    }
}
