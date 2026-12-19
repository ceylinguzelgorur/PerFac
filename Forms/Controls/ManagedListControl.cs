using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;

namespace PerFac.Forms.Controls;

/// <summary>
/// Admin'in yönettiği listelerin ortak üst sınıfı: Ekle / Düzenle / Pasife al düğmeleri.
/// Alt sınıf, hangi kaydın nasıl değiştirileceğini soyut metotlarla belirler.
/// </summary>
public abstract class ManagedListControl<T> : RecordListControl<T> where T : class
{
    private readonly SimpleButton _editButton;
    private readonly SimpleButton _toggleButton;

    protected ManagedListControl()
    {
        AddButton("Ekle", AppIcons.Add, () => ShowEditForm(() => CreateEditForm(null)), isPrimary: true);
        _editButton = AddButton("Düzenle", AppIcons.Edit, EditSelected);
        _toggleButton = AddButton("Pasife al", AppIcons.Deactivate, ToggleSelected);
    }

    /// <summary>Ekle/düzenle penceresini oluşturur; yeni kayıt için record null gelir.</summary>
    protected abstract EditForm CreateEditForm(T? record);

    protected abstract string GetName(T record);

    protected abstract bool IsActive(T record);

    protected abstract void Activate(T record);

    protected abstract void Deactivate(T record);

    /// <summary>Onay kutusu yerine renkli "Aktif / Pasif" hücresi gösteren sütun.</summary>
    protected void AddActiveColumn(string fieldName)
    {
        GridColumn column = AddColumn(fieldName, "Durum", 90);
        column.ColumnEdit = new RepositoryItemTextEdit();
        AddStatusRule(column, true, AppTheme.Success);
        AddStatusRule(column, false, AppTheme.Neutral);
    }

    protected override string? GetDisplayText(object? value) =>
        value is bool isActive ? (isActive ? "Aktif" : "Pasif") : null;

    protected override void StyleCell(T record, object? value, AppearanceObject appearance)
    {
        if (!IsActive(record) && value is not bool) // Durum hücresinin rengi AddActiveColumn'dan gelir.
        {
            appearance.ForeColor = AppTheme.MutedText;
            appearance.FontStyleDelta = FontStyle.Italic;
        }
    }

    protected override void UpdateButtons()
    {
        T? record = SelectedRecord;
        _editButton.Enabled = record != null;
        _toggleButton.Enabled = record != null;

        bool canDeactivate = record == null || IsActive(record);
        _toggleButton.Text = canDeactivate ? "Pasife al" : "Aktifleştir";
        Ui.SetIcon(_toggleButton, canDeactivate ? AppIcons.Deactivate : AppIcons.Activate);
    }

    protected override void OnRecordDoubleClick() => EditSelected();

    private void EditSelected()
    {
        if (SelectedRecord is { } record)
            ShowEditForm(() => CreateEditForm(record));
    }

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
