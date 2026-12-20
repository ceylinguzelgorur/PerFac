using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using PerFac.Models;

namespace PerFac.Forms.Controls;

/// <summary>
/// Bütün liste ekranlarının ortak üst sınıfı: arama kutusu, düğme çubuğu ve tablo.
/// Alt sınıf sütunlarını, düğmelerini ve kayıtların nereden okunacağını belirler.
/// </summary>
public abstract class RecordListControl<T> : ScreenControl where T : class
{
    private const int AvatarSize = 26;

    // Aynı kişinin avatarı bir kez çizilir; ekran kapanınca hepsi bırakılır.
    private readonly Dictionary<int, Bitmap> _avatars = [];
    private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
    private readonly GridView _view;
    private readonly FlowLayoutPanel _toolbar = new()
    {
        Dock = DockStyle.Top,
        AutoSize = true,
        Padding = new Padding(12, 10, 12, 2)
    };

    protected RecordListControl()
    {
        _view = new GridView(_grid);
        _grid.MainView = _view;
        PrepareView();

        // Tablo, arka planın üstünde ayrı bir kart gibi dursun diye kenar boşluğu bırakılır.
        var frame = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 8, 16, 16) };
        frame.Controls.Add(_grid);
        Controls.Add(frame);
        Controls.Add(_toolbar);

        var search = new SearchControl { Client = _grid, Width = 190 };
        search.Properties.NullValuePrompt = "Ara...";
        AddToToolbar(search);
    }

    /// <summary>Seçili kayıt; grup başlığı seçiliyse null döner, böylece düğmeler gruba uygulanmaz.</summary>
    protected T? SelectedRecord =>
        _view.IsDataRow(_view.FocusedRowHandle) ? _view.GetFocusedRow() as T : null;

    protected abstract List<T> LoadRecords();

    protected abstract int GetId(T record);

    protected override void OnLoad(EventArgs e)
    {
        // Ekran ölçeğine uyum burada yapılır; böylece alt sınıfın eklediği düğmeler de büyür.
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;

        base.OnLoad(e);
        // Filtre okunamadıysa liste de okunamaz; aynı hata mesajı ikinci kez gösterilmez.
        if (Ui.TryRun(this, FillFilters))
            ReloadRecords();
        else
            UpdateButtons();
    }

    /// <summary>Liste ilk kez okunmadan önce filtre kutularını doldurmak isteyen alt sınıflar için.</summary>
    protected virtual void FillFilters()
    {
    }

    /// <param name="width">Sütunun diğerlerine göre genişliği; boş alan bu oranla paylaşılır.</param>
    protected GridColumn AddColumn(string fieldName, string caption, int width = 100)
    {
        GridColumn column = _view.Columns.AddVisible(fieldName, caption);
        column.Width = width;
        column.MinWidth = Math.Min(width, 70);
        return column;
    }

    /// <summary>Ad gibi kesilmemesi gereken metinler için: sığmazsa satır büyür, yazı alt satıra geçer.</summary>
    protected GridColumn AddWrappingColumn(string fieldName, string caption, int width)
    {
        GridColumn column = AddColumn(fieldName, caption, width);
        var editor = new RepositoryItemMemoEdit { WordWrap = true, ScrollBars = ScrollBars.None };
        _grid.RepositoryItems.Add(editor);
        column.ColumnEdit = editor;
        column.AppearanceCell.TextOptions.VAlignment = VertAlignment.Center;
        return column;
    }

    /// <summary>Satırdaki kişinin baş harfli yuvarlak resmini gösteren dar sütun.</summary>
    protected void AddAvatarColumn(Func<T, User?> getUser)
    {
        GridColumn column = AddCalculatedColumn("Avatar", " ", 48, typeof(Image),
            record => getUser(record) is { } user ? GetAvatar(user) : null);
        column.OptionsColumn.FixedWidth = true;
        column.OptionsColumn.AllowSort = DefaultBoolean.False;
        column.OptionsColumn.Printable = DefaultBoolean.False;
        var editor = new RepositoryItemPictureEdit { SizeMode = PictureSizeMode.Clip, NullText = " " };
        _grid.RepositoryItems.Add(editor);
        column.ColumnEdit = editor;
    }

    /// <summary>Değeri kayıtta durmayan, satır çizilirken hesaplanan (bağsız, unbound) sütun.</summary>
    protected GridColumn AddCalculatedColumn(string name, string caption, int width, Type type,
        Func<T, object?> getValue)
    {
        GridColumn column = AddColumn(name, caption, width);
        column.UnboundDataType = type;
        _view.CustomUnboundColumnData += (_, e) =>
        {
            if (e.Column == column && e.IsGetData && e.Row is T record)
                e.Value = getValue(record);
        };
        return column;
    }

    /// <summary>Her satırda aynı işi yapan bir düğme.</summary>
    /// <param name="isAvailable">Düğmenin görünmediği satırlar için false döner.</param>
    protected void AddButtonColumn(string text, int width, Predicate<T> isAvailable, Action<T> onClick)
    {
        GridColumn column = AddCalculatedColumn(text, " ", width, typeof(string),
            record => isAvailable(record) ? text : null);
        column.OptionsColumn.Printable = DefaultBoolean.False;
        GridStyle.AddButton(_view, column,
            handle => _view.GetRow(handle) is T record && isAvailable(record),
            handle => onClick((T)_view.GetRow(handle)));
    }

    /// <summary>Satırları bu sütuna göre açılır kapanır gruplara ayırır; başlıkta değer ve kayıt sayısı yazar.</summary>
    protected void GroupBy(GridColumn column, string countFormat)
    {
        _view.GroupSummary.Add(SummaryItemType.Count, string.Empty, null, countFormat);
        _view.GroupFormat = "{1}  •  {2}";
        _view.OptionsBehavior.AutoExpandAllGroups = true;
        _view.Appearance.GroupRow.ForeColor = AppTheme.Accent;
        _view.Appearance.GroupRow.FontStyleDelta = FontStyle.Bold;
        _view.GroupRowHeight = 38;
        column.GroupIndex = 0;
        _view.ColumnFilterChanged += (_, _) => LeaveGroupHeader(); // Arama sonucunda da ilk kişi seçili olsun.
    }

    /// <summary>Arama kutusu yalnızca bu sütunlara bakar. DevExpress gizli sütunda arama yapmaz.</summary>
    protected void SearchIn(params string[] fieldNames) =>
        _view.OptionsFind.FindFilterColumns = string.Join(";", fieldNames);

    /// <summary>Ekranın en üstüne büyük bir başlık ve yanına özet rozeti koyar.</summary>
    protected Badge AddTitle(string title)
    {
        var badge = new Badge(AppTheme.Highlight) { Dock = DockStyle.Left, Width = 230 };
        LabelControl label = Ui.CreateText(title, 6, 40, AppTheme.Heading, DockStyle.Left);
        label.Width = 160;
        var header = new Panel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(18, 10, 16, 0) };
        // Dock sırası: son eklenen en sola yerleşir.
        header.Controls.Add(badge);
        header.Controls.Add(label);
        Controls.Add(header);
        return badge;
    }

    /// <summary>Sütundaki yazıyı, değere göre renk alan bir rozet içinde gösterir.</summary>
    protected void AddBadge(GridColumn column, Func<object?, Color?> getFill) =>
        GridStyle.AddBadge(_view, column, getFill);

    /// <summary>İzin durumu gösteren her listede aynı renkler.</summary>
    protected void AddLeaveStatusBadge(GridColumn column) => GridStyle.AddLeaveStatusBadge(_view, column);

    protected SimpleButton AddButton(string text, SvgImage icon, Action onClick, int width = 100,
        bool isPrimary = false)
    {
        var button = new SimpleButton { Text = text, Size = new Size(width, 32) };
        Ui.SetIcon(button, icon);
        if (isPrimary)
            AppTheme.MakePrimary(button);
        button.Click += (_, _) => onClick();
        AddToToolbar(button);
        return button;
    }

    /// <summary>
    /// Listeyi ekrandaki filtre ve aramayla PDF'e aktaran düğme. Liste önce servisten yeniden okunur;
    /// böylece yetkiyi yine servis denetler ve PDF'e güncel kayıtlar girer.
    /// </summary>
    protected void AddPdfButton(string title, string fileName, Func<string> getSubtitle, bool landscape = false) =>
        AddButton("PDF'e aktar", AppIcons.Pdf, () =>
        {
            if (!ReloadRecords())
                return;

            string subtitle = getSubtitle();
            if (!string.IsNullOrEmpty(_view.FindFilterText))
                subtitle += $" • Arama: \"{_view.FindFilterText}\", {_view.DataRowCount} sonuç";
            Ui.TryRun(this, () => PdfExport.Save(this, title, subtitle,
                $"{fileName}-{DateTime.Today:yyyy-MM-dd}.pdf", _view, landscape));
        }, width: 130);

    protected void AddToToolbar(Control control)
    {
        control.Margin = new Padding(4);
        _toolbar.Controls.Add(control);
    }

    /// <summary>Listeyi servisten yeniden okur; seçili kayıt seçili kalır. Okunamazsa false döner.</summary>
    protected bool ReloadRecords()
    {
        int? selectedId = SelectedRecord is { } selected ? GetId(selected) : null;

        bool isLoaded = Ui.TryRun(this, () => _grid.DataSource = LoadRecords());
        LeaveGroupHeader();

        for (int row = 0; row < _view.DataRowCount; row++)
        {
            if (_view.GetRow(row) is T record && GetId(record) == selectedId)
                _view.FocusedRowHandle = row;
        }
        UpdateButtons();
        return isLoaded;
    }

    /// <summary>Kullanıcıya sorar, onaylarsa işlemi yapar ve listeyi yeniler.</summary>
    protected void ConfirmAndRun(string question, Action action)
    {
        if (XtraMessageBox.Show(this, question, Ui.AppName, MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        Ui.TryRun(this, action);
        ReloadRecords();
    }

    /// <summary>Pencereyi açar; kaydedildiyse listeyi yeniler.</summary>
    protected void ShowEditForm(Func<EditForm> createForm) => Ui.TryRun(this, () =>
    {
        using EditForm form = createForm();
        if (form.ShowDialog(this) == DialogResult.OK)
            ReloadRecords();
    });

    /// <summary>Hücrede değer yerine görünecek metin; null dönerse değer olduğu gibi görünür.</summary>
    protected virtual string? GetDisplayText(object? value) => null;

    /// <summary>Hücrenin rengini ve yazı biçimini değiştirmek isteyen alt sınıflar için.</summary>
    protected virtual void StyleCell(T record, object? value, AppearanceObject appearance)
    {
    }

    /// <summary>Satırın zemin rengi; null dönerse tablonun kendi rengi kalır. Seçili satır her zaman seçili görünür.</summary>
    protected virtual Color? GetRowColor(T record) => null;

    /// <summary>Seçili satır veya liste değişince düğmeleri seçime göre açıp kapatmak için.</summary>
    protected virtual void UpdateButtons()
    {
    }

    /// <summary>Bir satıra çift tıklanınca çalışır.</summary>
    protected virtual void OnRecordDoubleClick()
    {
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (!disposing)
            return;

        foreach (Bitmap avatar in _avatars.Values)
            avatar.Dispose();
        _avatars.Clear();
    }

    private Bitmap GetAvatar(User user)
    {
        if (!_avatars.TryGetValue(user.Id, out Bitmap? avatar))
            _avatars[user.Id] = avatar = Avatars.Create(user, LogicalToDeviceUnits(AvatarSize));
        return avatar;
    }

    /// <summary>Liste yenilenince ilk grup başlığı yerine ilk kayıt seçilir.</summary>
    private void LeaveGroupHeader()
    {
        if (_view.DataRowCount > 0 && !_view.IsDataRow(_view.FocusedRowHandle))
            _view.FocusedRowHandle = 0;
    }

    private void PrepareView()
    {
        GridStyle.Prepare(_view);
        _view.OptionsView.RowAutoHeight = true;

        _view.CustomColumnDisplayText += (_, e) =>
            e.DisplayText = GetDisplayText(e.Value) ?? e.DisplayText;
        _view.RowStyle += (_, e) =>
        {
            // Ekranın koyu renkleri PDF'e taşınmaz.
            if (_grid.IsPrinting || (e.State & (GridRowCellState.Focused | GridRowCellState.Selected)) != 0
                || _view.GetRow(e.RowHandle) is not T record || GetRowColor(record) is not { } color)
                return;

            e.Appearance.BackColor = color;
            e.HighPriority = true; // Çift satırların kendi rengi bunu ezmesin.
        };
        _view.RowCellStyle += (_, e) =>
        {
            if (!_grid.IsPrinting && _view.GetRow(e.RowHandle) is T record)
                StyleCell(record, e.CellValue, e.Appearance);
        };
        _view.FocusedRowObjectChanged += (_, _) => UpdateButtons();
        _view.DoubleClick += (_, e) =>
        {
            // Sütun ya da grup başlığına yapılan çift tıklama sayılmaz.
            if (e is MouseEventArgs mouse && _view.CalcHitInfo(mouse.Location).InDataRow)
                OnRecordDoubleClick();
        };
    }
}
