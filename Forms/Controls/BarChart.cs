using DevExpress.Drawing;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraCharts.Printing;

namespace PerFac.Forms.Controls;

/// <summary>Raporların ortak sütun grafiği: kalın çubuklar, değer etiketleri ve silik ızgara.</summary>
internal static class BarChart
{
    private static readonly DXFont TextFont = new("Segoe UI", 9F);
    private static readonly DXFont LabelFont = new("Segoe UI", 9F, DXFontStyle.Bold);

    /// <param name="isHorizontal">Uzun adlar okunsun diye çubukları yatay çizer.</param>
    public static ChartControl Create(bool isHorizontal, params Series[] series)
    {
        var chart = new ChartControl
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent, // Arkadaki cam kart görünsün.
            AutoLayout = false, // Küçük pencerede de eksen yazıları gizlenmesin.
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
        chart.Legend.BackColor = Color.Transparent;
        chart.Legend.TextColor = AppTheme.Text;
        chart.Legend.DXFont = TextFont;

        var diagram = (XYDiagram)chart.Diagram; // Diyagramın türünü eklenen ilk seri belirler.
        diagram.Rotated = isHorizontal;
        diagram.AxisX.Reverse = isHorizontal; // Listenin ilk satırı grafikte de üstte dursun.
        diagram.DefaultPane.BackColor = Color.Transparent;
        diagram.DefaultPane.BorderVisible = false;
        diagram.AxisX.Tickmarks.MinorVisible = diagram.AxisY.Tickmarks.MinorVisible = false;
        diagram.AxisX.Label.DXFont = diagram.AxisY.Label.DXFont = TextFont;
        diagram.AxisX.Label.TextColor = AppTheme.Text;
        diagram.AxisY.Label.TextColor = AppTheme.MutedText;
        diagram.AxisY.GridLines.Color = AppTheme.GlassHover;
        diagram.AxisY.Color = Color.Transparent;
        diagram.AxisX.Color = AppTheme.CardBorder;
        diagram.AxisX.Tickmarks.Visible = diagram.AxisY.Tickmarks.Visible = false;
        // Her çubuğun adı yazılsın; uzun ad alt satıra geçsin.
        diagram.AxisX.QualitativeScaleOptions.AutoGrid = false;
        diagram.AxisX.QualitativeScaleOptions.GridSpacing = 1;
        diagram.AxisX.Label.ResolveOverlappingOptions.AllowHide = false;
        if (!isHorizontal)
            diagram.AxisX.Label.MaxWidth = chart.LogicalToDeviceUnits(150);

        HideZeroLabels(chart);
        return chart;
    }

    /// <summary>Ekrandaki grafiğin beyaz kâğıda göre renklendirilmiş kopyası; ekrandaki grafik değişmez.</summary>
    public static ChartControl CreateForPrint(ChartControl source, Size size)
    {
        var chart = (ChartControl)source.Clone();
        chart.Dock = DockStyle.None;
        chart.Size = size;
        chart.BackColor = Color.White;
        chart.Padding.Bottom = 18; // Altındaki tabloya yapışmasın.
        chart.OptionsPrint.SizeMode = PrintSizeMode.Zoom; // Sayfanın genişliğine yayılsın.
        chart.OptionsPrint.ImageFormat = PrintImageFormat.Svg; // Vektör: yakınlaştırınca bulanmaz.
        chart.Legend.TextColor = Color.Black;

        var diagram = (XYDiagram)chart.Diagram;
        diagram.DefaultPane.BackColor = Color.White;
        diagram.AxisX.Label.TextColor = diagram.AxisY.Label.TextColor = Color.Black;
        diagram.AxisX.Color = Color.Gray;
        diagram.AxisY.GridLines.Color = Color.Gainsboro;
        foreach (Series series in chart.Series)
            series.Label.TextColor = Color.Black;

        HideZeroLabels(chart); // Olay işleyicileri kopyaya geçmez.
        return chart;
    }

    /// <summary>Sıfır günlük parçanın çubuğu yoktur; "0" yazısı boşta kalırdı.</summary>
    private static void HideZeroLabels(ChartControl chart) =>
        chart.CustomDrawSeriesPoint += (_, e) =>
        {
            if (e.SeriesPoint.Values[0] == 0 && chart.Series.Count > 1)
                e.LabelText = string.Empty;
        };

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
        view.BarWidth = 0.72;

        series.LabelsVisibility = DefaultBoolean.True;
        series.Label.DXFont = LabelFont;
        series.Label.BackColor = Color.Transparent;
        series.Label.Border.Visibility = DefaultBoolean.False;
        series.Label.TextPattern = "{V}";
        series.Label.TextColor = AppTheme.BadgeText; // Yığılmış çubukta sayı, parçanın üstünde durur.
        if (series.Label is SideBySideBarSeriesLabel label)
        {
            label.Position = BarSeriesLabelPosition.Top;
            label.LineVisibility = DefaultBoolean.False;
            label.TextPattern = "{V} gün";
            label.TextColor = AppTheme.Heading;
        }
        return series;
    }
}
