using DevExpress.Drawing;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using PerFac.Services;

namespace PerFac.Forms.Controls;

/// <summary>Admin panosundaki dairesel grafik: her dilim bir personel, büyüklüğü kalan yıllık izin günüdür.</summary>
public class BalanceChartCard : CardPanel
{
    private const int MaxNameLength = 18;

    private static readonly DXFont LabelFont = new("Segoe UI", 9.5F);

    public BalanceChartCard(List<EmployeeBalance> balances, int year)
    {
        Dock = DockStyle.Fill;
        Padding = new Padding(20, 14, 20, 14);

        // Hakkı biten kişinin dilimi olmaz; adı grafiğin altında yazılır.
        List<EmployeeBalance> remaining = balances.Where(b => b.Balance.RemainingDays > 0).ToList();
        List<string> finished = balances.Where(b => b.Balance.RemainingDays <= 0)
            .Select(b => b.Employee.FullName).ToList();

        Controls.Add(remaining.Count > 0
            ? CreateChart(remaining)
            : Ui.CreateText("Henüz kayıt yok. Kalan izin günleri burada görünür.", 0, 32, AppTheme.MutedText));
        if (finished.Count > 0)
            Controls.Add(Ui.CreateText($"İzin hakkı kalmayanlar: {string.Join(", ", finished)}", 0, 28,
                AppTheme.MutedText, DockStyle.Bottom));
        Controls.Add(Ui.CreateText($"{year} kalan yıllık izin günleri", 2, 36, AppTheme.Heading));
    }

    private static ChartControl CreateChart(List<EmployeeBalance> balances)
    {
        var series = new Series("Kalan izin", ViewType.Doughnut);

        // Her dilimin rengi farklı olsun diye renk sayısını aşan kişiler tek "Diğer" diliminde toplanır.
        int shown = balances.Count <= AppTheme.CategoryCount ? balances.Count : AppTheme.CategoryCount - 1;
        for (int i = 0; i < shown; i++)
            AddPoint(series, balances[i].Employee.FullName, balances[i].Balance.RemainingDays,
                AppTheme.GetCategoryColor(i));
        if (shown < balances.Count)
            AddPoint(series, $"Diğer ({balances.Count - shown} kişi)",
                balances.Skip(shown).Sum(b => b.Balance.RemainingDays), AppTheme.Neutral);

        series.LabelsVisibility = DefaultBoolean.False; // Ad ve gün, yandaki açıklamada yazılı.
        series.ToolTipPointPattern = "{A}: {V} gün";
        series.LegendTextPattern = "{V} gün · {HINT}"; // Kısaltılmış ad; tamamı ipucunda.

        var view = (DoughnutSeriesView)series.View;
        view.HoleRadiusPercent = 62;
        view.Border.Visibility = DefaultBoolean.True;
        view.Border.Color = AppTheme.Card; // Dilimlerin arasında ince koyu boşluk
        view.Border.Thickness = 2;
        view.TotalLabel.Visible = true;
        view.TotalLabel.TextPattern = "Toplam\n{TV} gün";
        view.TotalLabel.TextColor = AppTheme.Accent;

        var chart = new ChartControl
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            AutoLayout = false, // Dar kartta da adların listesi gizlenmesin.
            BorderOptions = { Visibility = DefaultBoolean.False },
            ToolTipEnabled = DefaultBoolean.True
        };
        chart.Series.Add(series);
        chart.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.RightOutside;
        chart.Legend.AlignmentVertical = LegendAlignmentVertical.Center;
        chart.Legend.MaxHorizontalPercentage = 58;
        chart.Legend.BackColor = Color.Transparent;
        chart.Legend.Border.Visibility = DefaultBoolean.False;
        chart.Legend.TextColor = AppTheme.Text;
        chart.Legend.DXFont = LabelFont;
        return chart;
    }

    private static void AddPoint(Series series, string name, int days, Color color) =>
        series.Points.Add(new SeriesPoint(name, days)
        {
            Color = color,
            ToolTipHint = name.Length > MaxNameLength ? $"{name[..(MaxNameLength - 1)].TrimEnd()}…" : name
        });
}
