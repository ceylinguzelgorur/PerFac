using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace PerFac.Forms.Controls;

/// <summary>
/// Yönetim listelerinin ortak üst sınıfı: arama kutusu, Ekle / Düzenle / Pasife al düğmeleri ve tablo.
/// Alt sınıf, hangi kaydın nasıl okunup değiştirileceğini soyut metotlarla belirler.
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
    private readonly SimpleButton _editButton;
    private readonly SimpleButton _toggleButton;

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
        AddButton("Ekle", AddRecord);
        _editButton = AddButton("Düzenle", EditSelected);
        _toggleButton = AddButton("Pasife al", ToggleSelected);
    }

    protected T? SelectedRecord => _view.GetFocusedRow() as T;

    protected abstract List<T> LoadRecords();

    /// <summary>Ekle/düzenle penceresini oluşturur; yeni kayıt için record null gelir.</summary>
    protected abstract EditForm CreateEditForm(T? record);

    protected abstract int GetId(T record);

    protected abstract string GetName(T record);

    protected abstract bool IsActive(T record);

    protected abstract void Activate(T record);

    protected abstract void Deactivate(T record);

    protected override void OnLoad(EventArgs e)
    {
        // Ekran ölçeğine uyum burada yapılır; böylece alt sınıfın eklediği düğmeler de büyür.
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;

        base.OnLoad(e);
        ReloadRecords();
    }

    protected void AddColumn(string fieldName, string caption) => _view.Columns.AddVisible(fieldName, caption);

    protected SimpleButton AddButton(string text, Action onClick, int width = 100)
    {
        var button = new SimpleButton { Text = text, Width = width };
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

    /// <summary>Hücrede değer yerine görünecek metin; null dönerse değer olduğu gibi görünür.</summary>
    protected virtual string? GetDisplayText(object? value) => null;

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
        _view.RowStyle += (_, e) =>
        {
            if (_view.GetRow(e.RowHandle) is T record && !IsActive(record))
                e.Appearance.ForeColor = SystemColors.GrayText;
        };
        _view.FocusedRowObjectChanged += (_, _) => UpdateButtons();
        _view.DoubleClick += (_, e) =>
        {
            // Başlığa değil, bir satıra çift tıklandıysa düzenleme penceresi açılır.
            if (e is MouseEventArgs mouse && _view.CalcHitInfo(mouse.Location).InRow)
                EditSelected();
        };
    }

    private void UpdateButtons()
    {
        T? record = SelectedRecord;
        _editButton.Enabled = record != null;
        _toggleButton.Enabled = record != null;
        _toggleButton.Text = record == null || IsActive(record) ? "Pasife al" : "Aktifleştir";
    }

    private void AddRecord() => OpenEditForm(null);

    private void EditSelected()
    {
        if (SelectedRecord is { } record)
            OpenEditForm(record);
    }

    private void OpenEditForm(T? record) => Ui.TryRun(this, () =>
    {
        using EditForm form = CreateEditForm(record);
        if (form.ShowDialog(this) == DialogResult.OK)
            ReloadRecords();
    });

    private void ToggleSelected()
    {
        if (SelectedRecord is not { } record)
            return;

        if (IsActive(record))
            ConfirmAndRun($"\"{GetName(record)}\" pasife alınsın mı?", () => Deactivate(record));
        else
            ConfirmAndRun($"\"{GetName(record)}\" yeniden aktifleştirilsin mi?", () => Activate(record));
    }
}
