using DevExpress.Utils;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using PerFac.Models;

namespace PerFac.Forms.Controls;

/// <summary>Bir kişinin izin geçmişi tablosu: tür, tarih aralığı, gün sayısı ve durum rozeti.</summary>
public class LeaveHistoryCard : CardPanel
{
    public LeaveHistoryCard(List<LeaveRequest> requests)
    {
        Padding = new Padding(22, 16, 22, 20);

        var grid = new GridControl { Dock = DockStyle.Fill };
        var view = new GridView(grid);
        grid.MainView = view;
        GridStyle.Prepare(view);

        AddColumn(view, nameof(LeaveRequest.LeaveKind), "İzin türü", 85);
        // Sütun başlangıç tarihine bağlıdır; böylece başlığa tıklanınca tarihe göre sıralanır.
        AddColumn(view, nameof(LeaveRequest.StartDate), "Tarih aralığı", 170);
        AddColumn(view, nameof(LeaveRequest.DayCount), "Gün", 55).AppearanceCell.TextOptions.HAlignment =
            HorzAlignment.Center;
        GridStyle.AddLeaveStatusBadge(view, AddColumn(view, nameof(LeaveRequest.Status), "Durum", 110));

        view.CustomColumnDisplayText += (_, e) => e.DisplayText = e.Value switch
        {
            LeaveKind kind => Ui.GetLeaveKindName(kind),
            LeaveStatus status => Ui.GetLeaveStatusName(status),
            DateTime when e.ListSourceRowIndex >= 0 => Ui.DescribeShortDates(requests[e.ListSourceRowIndex]),
            _ => e.DisplayText
        };
        grid.DataSource = requests;

        // Dock sırası: son eklenen en üste yerleşir.
        Controls.Add(grid);
        if (requests.Count == 0)
        {
            grid.Visible = false;
            Controls.Add(Ui.CreateText("Henüz izin talebi yok.", 0, 40, AppTheme.MutedText));
        }
        Controls.Add(Ui.CreateText("İzin geçmişi", 2, 40, AppTheme.Heading));
    }

    private static GridColumn AddColumn(GridView view, string fieldName, string caption, int width)
    {
        GridColumn column = view.Columns.AddVisible(fieldName, caption);
        column.Width = width;
        return column;
    }
}
