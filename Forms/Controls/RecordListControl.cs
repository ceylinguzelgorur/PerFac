using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace PerFac.Forms.Controls;

/// <summary>
/// Bütün liste ekranlarının ortak üst sınıfı: arama kutusu, düğme çubuğu ve tablo.
/// Alt sınıf sütunlarını, düğmelerini ve kayıtların nereden okunacağını belirler.
/// </summary>
public abstract class RecordListControl<T> : XtraUserControl where T : class
{
    private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
    private readonly GridView _view;
    private readonly FlowLayoutPanel _toolbar = new()
    {
        Dock = DockStyle.Top,
        AutoSize = true,
        Padding = new Padding(8)
    };

    protected RecordListControl()
    {
        _view = new GridView(_grid);
        _grid.MainView = _view;
        PrepareView();

        Controls.Add(_grid);
        Controls.Add(_toolbar);

        var search = new SearchControl { Client = _grid, Width = 180 };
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

    protected GridColumn AddColumn(string fieldName, string caption) =>
        _view.Columns.AddVisible(fieldName, caption);

    protected SimpleButton AddButton(string text, SvgImage icon, Action onClick, int width = 105)
    {
        var button = new SimpleButton { Text = text, Width = width };
        Ui.SetIcon(button, icon);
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
        _view.FocusRectStyle = DrawFocusRectStyle.RowFocus;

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
