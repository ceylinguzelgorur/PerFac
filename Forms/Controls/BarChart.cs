using DevExpress.Drawing;
using DevExpress.Utils;
using DevExpress.XtraCharts;

namespace PerFac.Forms.Controls;

/// <summary>Raporların ortak sütun grafiği: aynı zemin, yazı tipi ve eksen ayarları.</summary>
internal static class BarChart
{
    private static readonly DXFont TextFont = new("Segoe UI", 9F);

    /// <param name="isHorizontal">Uzun adlar okunsun diye çubukları yatay çizer.</param>
    public static ChartControl Create(bool isHorizontal, params Series[] series)
    {
        var chart = new ChartControl
        {
            Dock = DockStyle.Fill,
            BackColor = AppTheme.Card,
            BorderOptions = { Visibility = DefaultBoolean.False },
            CrosshairEnabled = DefaultBoolean.False,
            ToolTipEnabled = DefaultBoolean.True
        };
        chart.Series.AddRange(series);

        // Tek serinin ne olduğu zaten grafiğin üstünde yazar.
        chart.Legend.Visibility = series.Length > 1 ? DefaultBoolean.True : DefaultBoolean.False;
        chart.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Right;
        chart.Legend.AlignmentVertical = LegendAlignmentVertical.TopOutside;
        chart.Legend.Direction = LegendDirection.LeftToRight;
        chart.Legend.Border.Visibility = DefaultBoolean.False;
        chart.Legend.BackColor = AppTheme.Card;
        chart.Legend.TextColor = AppTheme.Text;
        chart.Legend.DXFont = TextFont;

        var diagram = (XYDiagram)chart.Diagram; // Diyagramın türünü eklenen ilk seri belirler.
        diagram.Rotated = isHorizontal;
        diagram.AxisX.Reverse = isHorizontal; // Listenin ilk satırı grafikte de üstte dursun.
        diagram.DefaultPane.BackColor = AppTheme.Card;
        diagram.DefaultPane.BorderVisible = false;
        diagram.AxisX.Tickmarks.MinorVisible = diagram.AxisY.Tickmarks.MinorVisible = false;
        diagram.AxisX.Label.DXFont = diagram.AxisY.Label.DXFont = TextFont;
        diagram.AxisX.Label.TextColor = AppTheme.Text;
        diagram.AxisY.Label.TextColor = AppTheme.MutedText;
        diagram.AxisY.GridLines.Color = AppTheme.CardBorder;
        return chart;
    }

    public static Series CreateSeries(string name, ViewType viewType, Color color,
        IEnumerable<(string Argument, int Days)> points)
    {
        var series = new Series(name, viewType)
        {
            ArgumentScaleType = ScaleType.Qualitative,
            ToolTipPointPattern = "{A}, {S}: {V} gün"
        };
        foreach ((string argument, int days) in points)
            series.Points.Add(new SeriesPoint(argument, days));

        var view = (BarSeriesView)series.View;
        view.Color = color;
        view.FillStyle.FillMode = FillMode.Solid;
        view.Border.Visibility = DefaultBoolean.False;
        view.BarWidth = 0.5;
        return series;
    }
}
