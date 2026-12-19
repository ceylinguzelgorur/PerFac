using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using PerFac.Models;
using PerFac.Services;

namespace PerFac.Forms;

/// <summary>Personelin evrak yükleme penceresi.</summary>
public class DocumentUploadForm : EditForm
{
    private readonly IDocumentService _documentService;
    private readonly User _caller;
    private readonly ImageComboBoxEdit _type = new();
    private readonly ButtonEdit _file = DocumentFiles.CreatePicker();

    public DocumentUploadForm(IDocumentService documentService, User caller)
        : base("Evrak yükle", new Size(480, 260))
    {
        _documentService = documentService;
        _caller = caller;

        foreach (DocumentType type in Enum.GetValues<DocumentType>())
            _type.Properties.Items.Add(new ImageComboBoxItem(Ui.GetDocumentTypeName(type), type));

        AddField("Evrak türü", _type, isRequired: true);
        AddField("Dosya", _file, isRequired: true);
        AddInfo("Aynı türde bir evrakınız varsa yenisi onun yerine geçer (rapor hariç).");
        AddButtons("Yükle", AppIcons.Upload);

        Rules.Must(_type, () => _type.EditValue is DocumentType, "Evrak türünü seçin.");
        Rules.Require(_file, "Yüklenecek dosyayı seçin.");
    }

    protected override void SaveRecord() =>
        _documentService.Upload(_caller, (DocumentType)_type.EditValue, _file.Text);
}
