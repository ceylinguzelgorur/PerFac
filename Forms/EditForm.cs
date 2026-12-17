using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraLayout;

namespace PerFac.Forms;

/// <summary>
/// Ekle/düzenle pencerelerinin ortak üst sınıfı: düzen, Kaydet/Vazgeç düğmeleri ve alan uyarıları.
/// Alt sınıf yalnızca alanlarını ekler ve kaydetme işini verir.
/// </summary>
public abstract class EditForm : AppForm
{
    private readonly LayoutControl _layout = new() { Dock = DockStyle.Fill, AllowCustomization = false };

    protected EditForm(string title, Size clientSize)
    {
        Text = title;
        ClientSize = clientSize;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Controls.Add(_layout);
    }

    protected DXValidationProvider Validator { get; } = new() { ValidationMode = ValidationMode.Manual };

    /// <summary>Servis çağrısı. İş kuralı hatası fırlatırsa mesaj gösterilir ve pencere açık kalır.</summary>
    protected abstract void SaveRecord();

    /// <summary>Alan ekler; sonradan gizlenecekse dönen öğe kullanılır.</summary>
    protected LayoutControlItem AddField(string caption, Control editor) => _layout.AddItem(caption, editor);

    /// <summary>Bilgi yazısı ekler; sonradan değişecekse dönen etiket kullanılır.</summary>
    protected LabelControl AddInfo(string text)
    {
        var label = new LabelControl { AutoSizeMode = LabelAutoSizeMode.Vertical, Text = text };
        _layout.AddItem(string.Empty, label).TextVisible = false;
        return label;
    }

    /// <summary>Alanlar eklendikten sonra, alt sınıfın yapıcı metodunun sonunda çağrılır.</summary>
    protected void AddButtons(string saveText = "Kaydet", SvgImage? saveIcon = null)
    {
        var saveButton = new SimpleButton { Text = saveText };
        Ui.SetIcon(saveButton, saveIcon ?? AppIcons.Save);
        saveButton.Click += (_, _) => Save();
        var cancelButton = new SimpleButton { Text = "Vazgeç", DialogResult = DialogResult.Cancel };
        Ui.SetIcon(cancelButton, AppIcons.Cancel);
        AcceptButton = saveButton;
        CancelButton = cancelButton;

        _layout.AddItem(string.Empty, saveButton).TextVisible = false;
        _layout.AddItem(string.Empty, cancelButton).TextVisible = false;
        _layout.Root.AddItem(new EmptySpaceItem());
        ScaleToScreen();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            Validator.Dispose();
        base.Dispose(disposing);
    }

    private void Save()
    {
        if (Validator.Validate() && Ui.TryRun(this, SaveRecord))
            DialogResult = DialogResult.OK;
    }
}
