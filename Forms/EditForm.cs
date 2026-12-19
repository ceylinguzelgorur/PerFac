using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;

namespace PerFac.Forms;

/// <summary>
/// Ekle/düzenle pencerelerinin ortak üst sınıfı: düzen, Kaydet/Vazgeç düğmeleri ve alan uyarıları.
/// Alt sınıf yalnızca alanlarını ekler ve kaydetme işini verir.
/// </summary>
public abstract class EditForm : AppForm
{
    private readonly LayoutControl _layout = new() { Dock = DockStyle.Fill, AllowCustomization = false };
    private readonly LabelControl _message = new() { AutoSizeMode = LabelAutoSizeMode.Vertical };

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
        Rules = new FormRules(_message, "* işaretli alanlar zorunludur.");
    }

    protected FormRules Rules { get; }

    /// <summary>Servis çağrısı. İş kuralı hatası fırlatırsa mesaj gösterilir ve pencere açık kalır.</summary>
    protected abstract void SaveRecord();

    /// <summary>Alan ekler; sonradan gizlenecekse dönen öğe kullanılır.</summary>
    /// <param name="isRequired">Adın yanına kırmızı yıldız koyar. Kuralı Rules ile ayrıca eklemek gerekir.</param>
    protected LayoutControlItem AddField(string caption, Control editor, bool isRequired = false)
    {
        LayoutControlItem item = _layout.AddItem(caption, editor);
        if (isRequired)
        {
            item.AllowHtmlStringInCaption = true;
            item.Text = $"{caption} <color={ColorTranslator.ToHtml(AppTheme.DangerText)}>*</color>";
        }
        return item;
    }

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
        AppTheme.MakePrimary(saveButton);
        saveButton.Click += (_, _) => Save();
        var cancelButton = new SimpleButton { Text = "Vazgeç", DialogResult = DialogResult.Cancel };
        Ui.SetIcon(cancelButton, AppIcons.Cancel);
        AcceptButton = saveButton;
        CancelButton = cancelButton;

        saveButton.MinimumSize = cancelButton.MinimumSize = new Size(0, 34);

        _layout.AddItem(string.Empty, _message).TextVisible = false;
        LayoutControlItem saveItem = _layout.AddItem(string.Empty, saveButton);
        saveItem.TextVisible = false;
        _layout.AddItem(string.Empty, cancelButton, saveItem, InsertType.Right).TextVisible = false;
        _layout.Root.AddItem(new EmptySpaceItem());
        ScaleToScreen();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            Rules.Dispose();
        base.Dispose(disposing);
    }

    private void Save()
    {
        if (Rules.Validate() && Ui.TryRun(this, SaveRecord))
            DialogResult = DialogResult.OK;
    }
}
