using DevExpress.Utils;
using DevExpress.XtraEditors;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms.Controls;

/// <summary>Evrak listelerinin ortak üst sınıfı: evrak sütunları, Aç / İndir düğmeleri ve eksik evrak yazısı.</summary>
public abstract class DocumentListControl : RecordListControl<Document>
{
    private readonly SimpleButton _openButton;
    private readonly SimpleButton _downloadButton;
    private readonly LabelControl _missing = new() { Padding = new Padding(8, 7, 8, 7) };

    protected DocumentListControl(IDocumentService documentService, User caller)
    {
        DocumentService = documentService;
        Caller = caller;
        _openButton = AddButton("Aç", AppIcons.Open, OpenSelected);
        _downloadButton = AddButton("İndir", AppIcons.Download, DownloadSelected);
    }

    protected IDocumentService DocumentService { get; }

    protected User Caller { get; }

    protected void AddDocumentColumns()
    {
        AddColumn(nameof(Document.DocumentType), "Evrak türü");
        AddColumn(nameof(Document.FileName), "Dosya adı");
        AddColumn(nameof(Document.UploadedAt), "Yüklenme tarihi");
        AddColumn($"{nameof(Document.LeaveRequest)}.{nameof(LeaveRequest.Status)}", "Bağlı izin");
    }

    /// <summary>Eksik evrak yazısını çubuğun sonuna ekler; alt sınıf kendi düğmelerinden sonra çağırır.</summary>
    protected void AddMissingLabel() => AddToToolbar(_missing);

    /// <param name="employeeId">Eksikleri gösterilecek personel; null ise yazı gizlenir.</param>
    protected void ShowMissingTypes(int? employeeId)
    {
        _missing.Visible = employeeId != null;
        if (employeeId is not { } id)
            return;

        List<DocumentType> missing = DocumentService.GetMissingTypes(Caller, id);
        _missing.Text = missing.Count == 0
            ? "Evraklar tamam"
            : $"Eksik evraklar: {string.Join(", ", missing.Select(Ui.GetDocumentTypeName))}";
        _missing.Appearance.ForeColor = missing.Count == 0 ? AppTheme.SuccessText : AppTheme.WarningText;
    }

    protected override int GetId(Document record) => record.Id;

    protected override string? GetDisplayText(object? value) => value switch
    {
        DocumentType type => Ui.GetDocumentTypeName(type),
        LeaveStatus status => Ui.GetLeaveStatusName(status),
        DateTime date => date.ToString("dd.MM.yyyy HH:mm"),
        _ => null
    };

    protected override void StyleCell(Document record, object? value, AppearanceObject appearance)
    {
        if (value is LeaveStatus status)
            AppTheme.StyleBadge(appearance, AppTheme.GetStatusColor(status));
    }

    protected override void UpdateButtons()
    {
        _openButton.Enabled = SelectedRecord != null;
        _downloadButton.Enabled = SelectedRecord != null;
    }

    protected override void OnRecordDoubleClick() => OpenSelected();

    private void OpenSelected()
    {
        if (SelectedRecord is { } document)
            DocumentFiles.Open(this, DocumentService, Caller, document.Id);
    }

    private void DownloadSelected()
    {
        if (SelectedRecord is { } document)
            DocumentFiles.Download(this, DocumentService, Caller, document.Id);
    }
}
