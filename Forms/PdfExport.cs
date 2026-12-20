using System.ComponentModel;
using System.Diagnostics;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrintingLinks;
using PerFac.Exceptions;
using PerFac.Services;

namespace PerFac.Forms;

/// <summary>
/// Ekrandaki tabloyu (ve varsa grafiği) baskıya uygun, beyaz zeminli PDF olarak kaydeder.
/// Yetkiyi denetlemez; çağıran ekran önce servise sorar.
/// </summary>
public static class PdfExport
{
    private const string FontName = "Segoe UI";
    private const int Margin = 50; // Yazıcı birimi: inçin yüzde biri

    private static readonly Color TextColor = Color.Black;
    private static readonly Color MutedColor = Color.FromArgb(90, 90, 90);
    private static readonly Color HeaderFill = Color.FromArgb(232, 232, 232);
    private static readonly Color GroupFill = Color.FromArgb(244, 244, 244);
    private static readonly Color LineColor = Color.FromArgb(190, 190, 190);

    /// <summary>Tablonun yalnızca baskıda kullanılan renkleri; ekrandaki koyu görünüm değişmez.</summary>
    public static void PrepareView(GridView view)
    {
        view.OptionsPrint.UsePrintStyles = true;
        view.OptionsPrint.AutoWidth = true; // Bütün sütunlar sayfanın genişliğine sığsın.
        view.OptionsPrint.PrintVertLines = false;
        SetPrintStyle(view.AppearancePrint.Row, Color.White);
        SetPrintStyle(view.AppearancePrint.HeaderPanel, HeaderFill, DXFontStyle.Bold);
        SetPrintStyle(view.AppearancePrint.GroupRow, GroupFill, DXFontStyle.Bold);
        view.AppearancePrint.Lines.BackColor = LineColor;
    }

    /// <summary>Dosya yerini sorar, PDF'i yazar ve isteyene dosyayı açar.</summary>
    /// <param name="subtitle">Başlığın altındaki açıklama: kayıt sayısı, tarih aralığı gibi.</param>
    /// <param name="createChart">Varsa tablonun üstüne konacak grafik; yalnızca dosya seçilince oluşturulur.</param>
    public static void Save(IWin32Window owner, string title, string subtitle, string fileName, GridView view,
        bool landscape = false, Func<Control>? createChart = null)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "PDF olarak kaydet",
            FileName = fileName,
            Filter = "PDF dosyası (*.pdf)|*.pdf"
        };
        if (dialog.ShowDialog(owner) != DialogResult.OK)
            return;

        using Control? chart = createChart?.Invoke();
        byte[] content = Create(title, subtitle, view, landscape, chart as IPrintable);
        // Belge önce bellekte hazırlanır; kilitli dosyada yarım kalmış bir PDF oluşmaz.
        FileErrors.Run(() => File.WriteAllBytes(dialog.FileName, content),
            "PDF kaydedilemedi. Dosya başka bir programda açıksa kapatın ya da başka bir klasör seçin.");

        if (AskToOpen(owner, Path.GetFileName(dialog.FileName)))
            Open(dialog.FileName);
    }

    /// <summary>Başlık, grafik ve tabloyu tek belgede birleştirip PDF'in içeriğini döner.</summary>
    private static byte[] Create(string title, string subtitle, GridView view, bool landscape, IPrintable? chart)
    {
        using var printingSystem = new PrintingSystem();
        using var document = new CompositeLink(printingSystem)
        {
            PaperKind = DXPaperKind.A4,
            Landscape = landscape,
            Margins = new DXMargins(Margin, Margin, Margin, Margin + 20)
        };
        document.CreateMarginalFooterArea += (_, e) => DrawPageFooter(e.Graph);

        using var heading = new Link();
        heading.CreateDetailArea += (_, e) => DrawHeading(e.Graph, title, subtitle);
        document.Links.Add(heading);

        using var chartLink = new PrintableComponentLink { Component = chart };
        if (chart != null)
            document.Links.Add(chartLink);

        using var gridLink = new PrintableComponentLink { Component = view.GridControl };
        document.Links.Add(gridLink);
        document.CreateDocument();

        // NeverEmbeddedFonts boş kaldığı için yazı tipi PDF'e gömülür; Türkçe harfler her bilgisayarda aynı görünür.
        var options = new PdfExportOptions { DocumentOptions = { Title = title, Application = Ui.AppName } };
        using var stream = new MemoryStream();
        printingSystem.ExportToPdf(stream, options);
        return stream.ToArray();
    }

    private static void DrawHeading(BrickGraphics graph, string title, string subtitle)
    {
        float width = graph.ClientPageSize.Width;
        DrawLine(graph, title, new RectangleF(0, 0, width, 34), 16F, DXFontStyle.Bold, TextColor);
        DrawLine(graph, subtitle, new RectangleF(0, 34, width, 20), 9.5F, DXFontStyle.Regular, MutedColor);
        DrawLine(graph, $"Oluşturma tarihi: {DateTime.Now:dd.MM.yyyy HH:mm}", new RectangleF(0, 54, width, 30), 9.5F,
            DXFontStyle.Regular, MutedColor);
    }

    private static void DrawLine(BrickGraphics graph, string text, RectangleF area, float fontSize,
        DXFontStyle fontStyle, Color color)
    {
        graph.Font = new DXFont(FontName, fontSize, fontStyle);
        graph.BackColor = Color.Transparent;
        graph.DrawString(text, color, area, BorderSide.None);
    }

    private static void DrawPageFooter(BrickGraphics graph)
    {
        var area = new RectangleF(0, 10, graph.ClientPageSize.Width, 20);
        DrawLine(graph, Ui.AppName, area, 8.5F, DXFontStyle.Regular, MutedColor);
        PageInfoBrick pageNumber = graph.DrawPageInfo(PageInfo.NumberOfTotal, "Sayfa {0} / {1}", MutedColor, area,
            BorderSide.None);
        pageNumber.AutoWidth = true; // Hizalama ancak yazı kadar genişken çalışır.
        pageNumber.Alignment = BrickAlignment.Far;
    }

    private static void SetPrintStyle(AppearanceObject appearance, Color backColor,
        DXFontStyle fontStyle = DXFontStyle.Regular)
    {
        appearance.BackColor = backColor;
        appearance.ForeColor = TextColor;
        appearance.BorderColor = LineColor;
        appearance.Font = new Font(FontName, 8.5F, (FontStyle)fontStyle);
    }

    private static bool AskToOpen(IWin32Window owner, string fileName)
    {
        var message = new XtraMessageBoxArgs
        {
            Owner = owner,
            Caption = Ui.AppName,
            Text = $"\"{fileName}\" kaydedildi.",
            Buttons = [DialogResult.Yes, DialogResult.Cancel],
            DefaultButtonIndex = 0
        };
        message.Showing += (_, e) =>
        {
            e.Buttons[DialogResult.Yes].Text = "Dosyayı aç";
            e.Buttons[DialogResult.Cancel].Text = "Kapat";
        };
        return XtraMessageBox.Show(message) == DialogResult.Yes;
    }

    private static void Open(string path)
    {
        try
        {
            using Process? process = Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        }
        catch (Win32Exception)
        {
            throw new BusinessRuleException("PDF kaydedildi ama bu dosyayı açacak bir program bulunamadı.");
        }
    }
}
