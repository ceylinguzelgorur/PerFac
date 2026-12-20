using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms.Controls;

/// <summary>Admin'in rapor ekranı: üstte grafik, altta aynı sayıların tablosu. Yalnızca okur.</summary>
public class ReportsControl : ScreenControl
{
    private readonly IReportService _reportService;
    private readonly User _caller;
    private readonly LookUpEdit _reportFilter = new() { Width = 260 };
    private readonly LookUpEdit _yearFilter = new() { Width = 90 };
    private readonly CardPanel _chartCard = new() { Dock = DockStyle.Fill, Padding = new Padding(20, 12, 20, 14) };
    private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
    private readonly GridView _view;
    private string _note = string.Empty; // Grafiğin altındaki açıklama; PDF'te de yazar.

    /// <param name="report">Ekran açılınca gösterilecek rapor.</param>
    public ReportsControl(IReportService reportService, User caller, ReportKind report = ReportKind.Departments)
    {
        _reportService = reportService;
        _caller = caller;
        _view = new GridView(_grid);
        _grid.MainView = _view;
        GridStyle.Prepare(_view);

        var exportButton = new SimpleButton { Text = "Excel'e aktar", Size = new Size(130, 32) };
        Ui.SetIcon(exportButton, AppIcons.Excel);
        AppTheme.MakePrimary(exportButton);
        exportButton.Click += (_, _) => ExportToExcel();

        var pdfButton = new SimpleButton { Text = "PDF'e aktar", Size = new Size(130, 32) };
        Ui.SetIcon(pdfButton, AppIcons.Pdf);
        AppTheme.MakePrimary(pdfButton);
        pdfButton.Click += (_, _) => ExportToPdf();

        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(12, 10, 12, 2)
        };
        foreach (Control control in new Control[] { _reportFilter, _yearFilter, exportButton, pdfButton })
        {
            control.Margin = new Padding(4);
            toolbar.Controls.Add(control);
        }

        // Grafik ve tablo, pencere büyüdükçe alanı bu oranla paylaşır.
        var body = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12, 4, 12, 12) };
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 56));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 44));
        body.Controls.Add(_chartCard, 0, 0);
        body.Controls.Add(_grid, 0, 1);

        AutoScroll = true; // Küçük pencerede grafik ezilmek yerine ekran kaydırılır.
        Controls.Add(body);
        Controls.Add(toolbar);
        FillFilters(report);
    }

    private ReportKind SelectedReport => (ReportKind)(int)_reportFilter.EditValue;

    private int SelectedYear => (int)_yearFilter.EditValue;

    protected override void OnLoad(EventArgs e)
    {
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        base.OnLoad(e);
        AutoScrollMinSize = new Size(0, LogicalToDeviceUnits(570));
        ShowReport();
    }

    private void FillFilters(ReportKind report)
    {
        Ui.SetUpLookUp(_reportFilter, string.Empty,
            Enum.GetValues<ReportKind>().Select(r => new FilterOption((int)r, GetTitle(r))).ToList(),
            nameof(FilterOption.Id), nameof(FilterOption.Name));
        _reportFilter.EditValue = (int)report;

        // İzinler önceden alındığı için gelecek yıl da seçilebilir.
        int nextYear = DateTime.Today.Year + 1;
        Ui.SetUpLookUp(_yearFilter, string.Empty,
            Enumerable.Range(0, 6).Select(i => new FilterOption(nextYear - i, $"{nextYear - i}")).ToList(),
            nameof(FilterOption.Id), nameof(FilterOption.Name));
        _yearFilter.EditValue = DateTime.Today.Year;

        _reportFilter.EditValueChanged += (_, _) => ShowReport();
        _yearFilter.EditValueChanged += (_, _) => ShowReport();
    }

    private void ShowReport() => Ui.TryRun(this, () =>
    {
        switch (SelectedReport)
        {
            case ReportKind.Departments:
                ShowDepartments(_reportService.GetDepartmentUsage(_caller, SelectedYear));
                break;
            case ReportKind.Months:
                ShowMonths(_reportService.GetMonthlyUsage(_caller, SelectedYear));
                break;
            case ReportKind.Employees:
                ShowEmployees(_reportService.GetMostAndLeastUsage(_caller, SelectedYear));
                break;
        }
    });

    private void ShowDepartments(List<DepartmentUsage> rows)
    {
        ShowChart("Yıllık izin günleri. Kullanılan: onaylı ve bekleyen talepler.", isHorizontal: false,
            BarChart.CreateSeries("Kullanılan", ViewType.StackedBar, AppTheme.Accent,
                rows.Select(r => (r.DepartmentName, r.UsedDays))),
            BarChart.CreateSeries("Kalan", ViewType.StackedBar, AppTheme.ChartGray,
                rows.Select(r => (r.DepartmentName, r.RemainingDays))));
        ShowTable(rows,
            (nameof(DepartmentUsage.DepartmentName), "Departman"),
            (nameof(DepartmentUsage.EmployeeCount), "Personel"),
            (nameof(DepartmentUsage.TotalDays), "Toplam hak"),
            (nameof(DepartmentUsage.UsedDays), "Kullanılan gün"),
            (nameof(DepartmentUsage.RemainingDays), "Kalan gün"),
            (nameof(DepartmentUsage.AverageUsedDays), "Kişi başı kullanılan"));
    }

    private void ShowMonths(List<MonthlyUsage> rows)
    {
        ShowChart("Onaylı ve bekleyen izin günleri. İzin, başladığı aya yazılır.", isHorizontal: false,
            BarChart.CreateSeries("Yıllık izin", ViewType.StackedBar, AppTheme.Accent,
                rows.Select(r => (r.MonthName, r.AnnualDays))),
            BarChart.CreateSeries("Hastalık izni", ViewType.StackedBar, AppTheme.ChartGray,
                rows.Select(r => (r.MonthName, r.SickDays))));
        ShowTable(rows,
            (nameof(MonthlyUsage.MonthName), "Ay"),
            (nameof(MonthlyUsage.AnnualDays), "Yıllık izin (gün)"),
            (nameof(MonthlyUsage.SickDays), "Hastalık izni (gün)"),
            (nameof(MonthlyUsage.TotalDays), "Toplam (gün)"));
    }

    private void ShowEmployees(List<EmployeeUsage> rows)
    {
        // Aynı adlı iki kişi grafikte tek çubukta birleşmesin diye kullanıcı adı eklenir.
        string GetLabel(EmployeeUsage row) => rows.Count(r => r.FullName == row.FullName) > 1
            ? $"{row.FullName} ({row.Username})"
            : row.FullName;

        Series series = BarChart.CreateSeries("Kullanılan", ViewType.Bar, AppTheme.Accent,
            rows.Select(r => (GetLabel(r), r.UsedDays)));
        ShowChart("Kullanılan yıllık izin: onaylı ve bekleyen talepler.", isHorizontal: true, series);
        ShowTable(rows,
            (nameof(EmployeeUsage.Ranking), "Grup"),
            (nameof(EmployeeUsage.FullName), "Ad soyad"),
            (nameof(EmployeeUsage.DepartmentName), "Departman"),
            (nameof(EmployeeUsage.UsedDays), "Kullanılan gün"),
            (nameof(EmployeeUsage.RemainingDays), "Kalan gün"));
    }

    private void ShowChart(string note, bool isHorizontal, params Series[] series)
    {
        foreach (Control old in _chartCard.Controls.Cast<Control>().ToList())
            old.Dispose(); // Dispose, kontrolü karttan da çıkarır.

        _note = $"{note} Yalnızca aktif personel sayılır.";
        // Dock sırası: son eklenen en üste yerleşir.
        bool isEmpty = series.All(s => s.Points.Cast<SeriesPoint>().All(p => p.Values[0] == 0));
        _chartCard.Controls.Add(isEmpty
            ? Ui.CreateText($"Henüz kayıt yok. {SelectedYear} yılı için gösterilecek izin günü bulunmuyor.", 1,
                LogicalToDeviceUnits(60), AppTheme.Text)
            : BarChart.Create(isHorizontal, series));
        _chartCard.Controls.Add(Ui.CreateText(_note, 0,
            LogicalToDeviceUnits(24), AppTheme.MutedText));
        _chartCard.Controls.Add(Ui.CreateText($"{GetTitle(SelectedReport)}, {SelectedYear}", 4,
            LogicalToDeviceUnits(34), AppTheme.Heading));
    }

    private void ShowTable(object rows, params (string FieldName, string Caption)[] columns)
    {
        _grid.DataSource = null;
        _view.BeginUpdate(); // Genişlikler, bütün sütunlar eklendikten sonra birlikte uygulansın.
        _view.Columns.Clear(); // Her raporun sütunları farklıdır.
        foreach ((string fieldName, string caption) in columns)
        {
            GridColumn column = _view.Columns.AddVisible(fieldName, caption);
            // Ad sütunları geniş; sayıların başlığı da sayı gibi ortalı.
            bool isText = fieldName.EndsWith("Name") || fieldName == nameof(EmployeeUsage.Ranking);
            column.Width = fieldName is nameof(EmployeeUsage.FullName) or nameof(DepartmentUsage.DepartmentName) ? 190 : 105;
            if (!isText)
                column.AppearanceHeader.TextOptions.HAlignment =
                    column.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;
        }
        _view.EndUpdate();
        _grid.DataSource = rows;
    }

    private void ExportToExcel() => Ui.TryRun(this, () =>
    {
        _reportService.EnsureCanExport(_caller);
        using var dialog = new SaveFileDialog
        {
            Title = "Raporu kaydet",
            FileName = $"{GetTitle(SelectedReport)} {SelectedYear}.xlsx",
            Filter = "Excel dosyası (*.xlsx)|*.xlsx"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        FileErrors.Run(() => SaveExcel(dialog.FileName),
            "Dosya kaydedilemedi. Excel'de açıksa kapatın ya da başka bir klasör seçin.");
        XtraMessageBox.Show(this, "Rapor kaydedildi.", Ui.AppName, MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    });

    private void SaveExcel(string path) =>
        _view.ExportToXlsx(path, new XlsxExportOptionsEx { SheetName = SelectedYear.ToString() });

    private void ExportToPdf() => Ui.TryRun(this, () =>
    {
        _reportService.EnsureCanExport(_caller);
        // Seçilen yılda izin yoksa kartta grafik değil açıklama yazısı durur.
        ChartControl? chart = _chartCard.Controls.OfType<ChartControl>().FirstOrDefault();
        PdfExport.Save(this, $"{GetTitle(SelectedReport)}, {SelectedYear}", _note, GetPdfName(), _view,
            createChart: chart == null ? null : () => BarChart.CreateForPrint(chart, new Size(690, 330)));
    });

    private string GetPdfName() => SelectedReport switch
    {
        ReportKind.Departments => $"departman-izin-raporu-{SelectedYear}.pdf",
        ReportKind.Months => $"aylik-izin-raporu-{SelectedYear}.pdf",
        ReportKind.Employees => $"personel-izin-raporu-{SelectedYear}.pdf",
        _ => throw new ArgumentOutOfRangeException(nameof(SelectedReport))
    };

    public static string GetTitle(ReportKind report) => report switch
    {
        ReportKind.Departments => "Departman izin kullanımı",
        ReportKind.Months => "Aylık izin dağılımı",
        ReportKind.Employees => "En çok ve en az izin kullananlar",
        _ => throw new ArgumentOutOfRangeException(nameof(report))
    };
}
