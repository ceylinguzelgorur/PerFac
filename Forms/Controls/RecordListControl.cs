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
public abstract class RecordListControl<T> : XtraUserControl where T : class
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

        // Tablo, lavanta zeminde beyaz bir kart gibi dursun diye kenar boşluğu bırakılır.
        var frame = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 8, 16, 16) };
        frame.Controls.Add(_grid);
        Controls.Add(frame);
        Controls.Add(_toolbar);

        var search = new SearchControl { Client = _grid, Width = 190 };
        search.Properties.NullValuePrompt = "Ara...";
        AddToToolbar(search);
    }

    protected T? SelectedRecord => _view.GetFocusedRow() as T;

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
        // Resim kayıtta durmaz; değeri aşağıdaki olaydan gelen bağsız (unbound) bir sütundur.
        GridColumn column = AddColumn("Avatar", " ", 48);
        column.UnboundDataType = typeof(Image);
        column.OptionsColumn.FixedWidth = true;
        column.OptionsColumn.AllowSort = DefaultBoolean.False;
        var editor = new RepositoryItemPictureEdit { SizeMode = PictureSizeMode.Clip, NullText = " " };
        _grid.RepositoryItems.Add(editor);
        column.ColumnEdit = editor;
        _view.CustomUnboundColumnData += (_, e) =>
        {
            if (e.Column == column && e.IsGetData && e.Row is T record && getUser(record) is { } user)
                e.Value = GetAvatar(user);
        };
    }

    /// <summary>Koşullu biçimlendirme: sütundaki değer eşitse hücre verilen renkle dolar, yazı koyu kalır.</summary>
    protected void AddStatusRule(GridColumn column, object value, Color fill)
    {
        var rule = new FormatConditionRuleValue { Condition = FormatCondition.Equal, Value1 = value };
        AppTheme.StyleBadge(rule.Appearance, fill);
        rule.Appearance.Options.HighPriority = true; // Satır seçiliyken de durum rengi görünsün.
        _view.FormatRules.Add(new GridFormatRule { Column = column, Rule = rule });
        column.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;
        column.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
    }

    /// <summary>İzin durumu gösteren her listede aynı renkler.</summary>
    protected void AddLeaveStatusRules(GridColumn column)
    {
        foreach (LeaveStatus status in Enum.GetValues<LeaveStatus>())
            AddStatusRule(column, status, AppTheme.GetStatusColor(status));
    }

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

    protected void AddToToolbar(Control control)
    {
        control.Margin = new Padding(4);
        _toolbar.Controls.Add(control);
    }

    /// <summary>Listeyi servisten yeniden okur; seçili kayıt seçili kalır.</summary>
    protected void ReloadRecords()
    {
        int? selectedId = SelectedRecord is { } selected ? GetId(selected) : null;

        Ui.TryRun(this, () => _grid.DataSource = LoadRecords());

        for (int row = 0; row < _view.DataRowCount; row++)
        {
            if (_view.GetRow(row) is T record && GetId(record) == selectedId)
                _view.FocusedRowHandle = row;
        }
        UpdateButtons();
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

    private void PrepareView()
    {
        _view.OptionsBehavior.AutoPopulateColumns = false; // Yalnızca AddColumn ile eklenen alanlar görünür.
        _view.OptionsBehavior.Editable = false;
        _view.OptionsDetail.EnableMasterViewMode = false; // Bağlı kayıtlar satır altında açılmasın.
        _view.OptionsView.ShowGroupPanel = false;
        _view.OptionsView.ShowFilterPanelMode = ShowFilterPanelMode.Never;
        _view.OptionsCustomization.AllowFilter = false;
        _view.OptionsMenu.EnableColumnMenu = false;
        _view.OptionsSelection.EnableAppearanceFocusedCell = false;
        _view.FocusRectStyle = DrawFocusRectStyle.None;
        _view.OptionsView.ShowIndicator = false;
        _view.OptionsView.ShowVerticalLines = DefaultBoolean.False;
        _view.OptionsView.RowAutoHeight = true;
        _view.OptionsView.EnableAppearanceEvenRow = true;
        _view.OptionsSelection.EnableAppearanceHotTrackedRow = DefaultBoolean.True;
        _view.RowHeight = 34;
        _view.Appearance.EvenRow.BackColor = AppTheme.EvenRow;
        _view.Appearance.HotTrackedRow.BackColor = AppTheme.Background;
        _view.Appearance.HeaderPanel.ForeColor = AppTheme.AccentDark;
        _view.Appearance.HeaderPanel.FontStyleDelta = FontStyle.Bold;

        _view.CustomColumnDisplayText += (_, e) =>
            e.DisplayText = GetDisplayText(e.Value) ?? e.DisplayText;
        _view.RowCellStyle += (_, e) =>
        {
            if (_view.GetRow(e.RowHandle) is T record)
                StyleCell(record, e.CellValue, e.Appearance);
        };
        _view.FocusedRowObjectChanged += (_, _) => UpdateButtons();
        _view.DoubleClick += (_, e) =>
        {
            // Başlığa yapılan çift tıklama sayılmaz.
            if (e is MouseEventArgs mouse && _view.CalcHitInfo(mouse.Location).InRow)
                OnRecordDoubleClick();
        };
    }
}
