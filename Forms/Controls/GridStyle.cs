using DevExpress.Utils;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using PerFac.Models;

namespace PerFac.Forms.Controls;

/// <summary>Bütün tabloların ortak görünümü: salt okunur satırlar, renkler ve rozetli sütunlar.</summary>
public static class GridStyle
{
    public static void Prepare(GridView view)
    {
        view.OptionsBehavior.AutoPopulateColumns = false; // Yalnızca elle eklenen sütunlar görünür.
        view.OptionsBehavior.Editable = false;
        view.OptionsDetail.EnableMasterViewMode = false; // Bağlı kayıtlar satır altında açılmasın.
        view.OptionsView.ShowGroupPanel = false;
        view.OptionsView.ShowFilterPanelMode = ShowFilterPanelMode.Never;
        view.OptionsCustomization.AllowFilter = false;
        view.OptionsMenu.EnableColumnMenu = false;
        view.OptionsSelection.EnableAppearanceFocusedCell = false;
        view.FocusRectStyle = DrawFocusRectStyle.None;
        view.OptionsView.ShowIndicator = false;
        view.OptionsView.ShowVerticalLines = DefaultBoolean.False;
        view.OptionsView.EnableAppearanceEvenRow = true;
        view.OptionsSelection.EnableAppearanceHotTrackedRow = DefaultBoolean.True;
        view.RowHeight = 34;
        view.Appearance.Row.BackColor = AppTheme.Card;
        view.Appearance.Empty.BackColor = AppTheme.Card;
        view.Appearance.EvenRow.BackColor = AppTheme.EvenRow;
        view.Appearance.HotTrackedRow.BackColor = AppTheme.HoverRow;
        view.Appearance.HeaderPanel.ForeColor = AppTheme.Accent;
        view.Appearance.HeaderPanel.FontStyleDelta = FontStyle.Bold;
        view.Appearance.GroupRow.BackColor = AppTheme.Background;
        PdfExport.PrepareView(view);
        view.CustomDrawEmptyForeground += (_, e) => DrawEmptyMessage(view, e);
    }

    /// <summary>Boş tabloda boş alan yerine nedenini yazar.</summary>
    private static void DrawEmptyMessage(GridView view, CustomDrawEventArgs e)
    {
        if (view.DataRowCount > 0)
            return;

        bool isFiltered = view.DataSource is System.Collections.ICollection { Count: > 0 };
        Rectangle area = e.Bounds;
        area.Height = Math.Min(area.Height, view.RowHeight * 4);
        TextRenderer.DrawText(e.Cache.Graphics, isFiltered ? "Aramaya uyan kayıt yok" : "Henüz kayıt yok",
            e.Appearance.GetFont(), area, AppTheme.MutedText,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        e.Handled = true;
    }

    /// <summary>Hücredeki yazıyı renkli bir rozet içinde gösterir.</summary>
    /// <param name="getFill">Değere göre rozetin rengi; null dönerse hücre olduğu gibi kalır.</param>
    public static void AddBadge(GridView view, GridColumn column, Func<object?, Color?> getFill)
    {
        column.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;
        column.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
        column.AppearanceCell.FontStyleDelta = FontStyle.Bold;
        view.CustomDrawCell += (_, e) =>
        {
            if (e.Column != column || getFill(e.CellValue) is not { } fill)
                return;

            e.Appearance.FillRectangle(e.Cache, e.Bounds); // Satırın kendi zemini (seçili, üstüne gelinmiş...)
            Badge.Draw(e.Cache.Graphics, e.Bounds, e.DisplayText, fill, e.Appearance.GetFont());
            e.Handled = true;
        };
    }

    /// <summary>Sütundaki yazıyı her satırda aynı işi yapan turuncu bir düğme gibi gösterir.</summary>
    /// <param name="isAvailable">Satır numarasını alır; düğmenin olmadığı satırda false döner.</param>
    public static void AddButton(GridView view, GridColumn column, Predicate<int> isAvailable, Action<int> onClick)
    {
        column.OptionsColumn.FixedWidth = true;
        column.OptionsColumn.AllowSort = DefaultBoolean.False;
        AddBadge(view, column, value => value is string ? AppTheme.Accent : null);
        // Düğme hücreye çizilmiş bir resimdir; tıklamayı hücrenin kendisi dinler.
        view.RowCellClick += (_, e) =>
        {
            if (e.Column == column && e.Button == MouseButtons.Left && e.Clicks == 1 && isAvailable(e.RowHandle))
                onClick(e.RowHandle);
        };
        view.MouseMove += (_, e) =>
        {
            GridHitInfo hit = view.CalcHitInfo(e.Location);
            bool isOverButton = hit.InDataRow && hit.Column == column && isAvailable(hit.RowHandle);
            view.GridControl.Cursor = isOverButton ? Cursors.Hand : Cursors.Default;
        };
    }

    public static void AddLeaveStatusBadge(GridView view, GridColumn column) =>
        AddBadge(view, column, value => value is LeaveStatus status ? AppTheme.GetStatusColor(status) : null);
}
