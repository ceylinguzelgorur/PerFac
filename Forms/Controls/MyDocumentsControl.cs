using DevExpress.XtraEditors;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms.Controls;

/// <summary>Personelin kendi evrakları: yükleme, açma, indirme ve silme.</summary>
public class MyDocumentsControl : DocumentListControl
{
    private readonly SimpleButton _deleteButton;

    public MyDocumentsControl(IDocumentService documentService, User caller) : base(documentService, caller)
    {
        AddDocumentColumns();
        AddButton("Yükle", AppIcons.Upload, () => ShowEditForm(() => new DocumentUploadForm(DocumentService, Caller)),
            isPrimary: true);
        _deleteButton = AddButton("Sil", AppIcons.Delete, DeleteSelected);
        AddMissingLabel();
    }

    protected override List<Document> LoadRecords()
    {
        ShowMissingTypes(Caller.Id);
        return DocumentService.GetOwn(Caller);
    }

    protected override void UpdateButtons()
    {
        base.UpdateButtons();
        _deleteButton.Enabled = SelectedRecord != null;
    }

    private void DeleteSelected()
    {
        if (SelectedRecord is not { } document)
            return;

        // Bekleyen izin raporsuz onaylanamaz (İZ7); personel bunu silmeden önce bilmeli.
        string warning = document.LeaveRequest is { Status: LeaveStatus.Pending }
            ? "\n\nBu rapor bekleyen bir izin talebine bağlı. Silerseniz talep onaylanamaz."
            : string.Empty;
        ConfirmAndRun($"\"{document.FileName}\" kalıcı olarak silinsin mi?{warning}",
            () => DocumentService.Delete(Caller, document.Id));
    }
}
