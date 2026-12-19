using DevExpress.Utils;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using PerFac.Models;

namespace PerFac.Forms.Controls;

/// <summary>Ana sayfadaki "Yaklaşan izinler" listesi: kişi, tarih ve tür, durum rozeti ve "Detay" düğmesi.</summary>
public class UpcomingLeavesCard : CardPanel
{
    private const int MaxRowCount = 10;

    private sealed record Row(string Title, string Note, LeaveStatus Status, string Detail, LeaveRequest Request);

    /// <param name="getTitle">Satırın büyük yazısı: admin'de kişinin adı, personelde iznin türü.</param>
    /// <param name="onDetail">"Detay" düğmesine basılınca çalışır.</param>
    public UpcomingLeavesCard(IEnumerable<LeaveRequest> requests, Func<LeaveRequest, string> getTitle,
        Action<LeaveRequest> onDetail)
    {
        Dock = DockStyle.Fill;
        Padding = new Padding(20, 14, 20, 16);

        // Süren ve başlamamış izinler; reddedilen ve iptal edilen talepler listede yer almaz.
        List<Row> rows = requests.Where(r => r.IsOpen && r.EndDate >= DateTime.Today)
            .OrderBy(r => r.StartDate).Take(MaxRowCount)
            .Select(r => new Row(getTitle(r), DescribeLeave(r), r.Status, "Detay", r)).ToList();

        // Dock sırası: son eklenen en üste yerleşir.
        Controls.Add(rows.Count > 0
            ? CreateGrid(rows, onDetail)
            : Ui.CreateText("Henüz kayıt yok. Yaklaşan izinler burada görünür.", 0, 40, AppTheme.MutedText));
        Controls.Add(Ui.CreateText("Yaklaşan izinler", 2, 36, AppTheme.Heading));
    }

    private static string DescribeLeave(LeaveRequest request) =>
        $"{request.StartDate:dd.MM} - {request.EndDate:dd.MM.yyyy} · {Ui.GetLeaveKindName(request.LeaveKind)}";

    private static GridControl CreateGrid(List<Row> rows, Action<LeaveRequest> onDetail)
    {
        var grid = new GridControl { Dock = DockStyle.Fill };
        var view = new GridView(grid);
        grid.MainView = view;
        GridStyle.Prepare(view);
        view.BorderStyle = BorderStyles.NoBorder;
        view.OptionsView.ShowColumnHeaders = false;
        view.OptionsView.EnableAppearanceEvenRow = false;
        view.OptionsSelection.EnableAppearanceFocusedRow = false;
        view.RowHeight = 46;

        GridColumn title = view.Columns.AddVisible(nameof(Row.Title));
        title.Width = 240;
        view.CustomDrawCell += (_, e) =>
        {
            if (e.Column == title && view.GetRow(e.RowHandle) is Row row)
                DrawTitle(e, row);
        };
        GridColumn status = AddFixedColumn(view, nameof(Row.Status), 94);
        GridStyle.AddLeaveStatusBadge(view, status);
        view.CustomColumnDisplayText += (_, e) =>
        {
            if (e.Value is LeaveStatus value)
                e.DisplayText = Ui.GetLeaveStatusName(value);
        };
        GridStyle.AddButton(view, AddFixedColumn(view, nameof(Row.Detail), 66), _ => true,
            handle => onDetail(((Row)view.GetRow(handle)).Request));

        grid.DataSource = rows;
        return grid;
    }

    private static GridColumn AddFixedColumn(GridView view, string fieldName, int width)
    {
        GridColumn column = view.Columns.AddVisible(fieldName);
        column.Width = width;
        column.OptionsColumn.FixedWidth = true;
        return column;
    }

    /// <summary>İki satır yazı: üstte kalın başlık, altta tarih ve tür.</summary>
    private static void DrawTitle(RowCellCustomDrawEventArgs e, Row row)
    {
        const TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis
                                      | TextFormatFlags.SingleLine;
        e.Appearance.FillRectangle(e.Cache, e.Bounds);
        Font font = e.Appearance.GetFont();
        using var bold = new Font(font, FontStyle.Bold);
        Rectangle area = e.Bounds;
        area.Inflate(-4, 0);
        int gap = Math.Max(0, (area.Height - bold.Height - font.Height) / 2);
        TextRenderer.DrawText(e.Cache.Graphics, row.Title, bold,
            new Rectangle(area.X, area.Y + gap, area.Width, bold.Height), AppTheme.Heading, flags);
        TextRenderer.DrawText(e.Cache.Graphics, row.Note, font,
            new Rectangle(area.X, area.Y + gap + bold.Height, area.Width, font.Height), AppTheme.MutedText, flags);
        e.Handled = true;
    }
}
