using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;

namespace PerFac.Forms;

/// <summary>
/// Giriş formlarının alan uyarıları (H1). Hatalı alanın yanında simge çıkar, ilk hatanın metni
/// mesaj satırında yazar; alan düzeltilince ikisi de kendiliğinden silinir.
/// </summary>
public sealed class FormRules : IDisposable
{
    private readonly DXValidationProvider _validator = new() { ValidationMode = ValidationMode.Manual };
    private readonly List<(BaseEdit Editor, string ErrorText)> _rules = [];
    private readonly LabelControl _message;
    private readonly string _hint;

    /// <param name="message">Hatanın yazılacağı etiket.</param>
    /// <param name="hint">Hata yokken aynı yerde duran yazı.</param>
    public FormRules(LabelControl message, string hint)
    {
        _message = message;
        _hint = hint;
        ShowMessage();
    }

    public void Require(BaseEdit editor, string errorText) =>
        Add(editor, new ConditionValidationRule { ConditionOperator = ConditionOperator.IsNotBlank }, errorText);

    public void MustMatch(BaseEdit editor, BaseEdit other, string errorText) =>
        Add(editor, new CompareAgainstControlValidationRule
        {
            Control = other,
            CompareControlOperator = CompareControlOperator.Equals,
            CaseSensitive = true
        }, errorText);

    /// <summary>Hazır kurallarla anlatılamayan koşullar için (e-posta biçimi gibi).</summary>
    public void Must(BaseEdit editor, Func<bool> isValid, string errorText) =>
        Add(editor, new PredicateRule(isValid), errorText);

    /// <summary>Bütün alanları kontrol eder; hata varsa imleci ilk hatalı alana götürür.</summary>
    public bool Validate()
    {
        bool isValid = _validator.Validate();
        ShowMessage();
        if (!isValid)
            FindInvalid().First().Editor.Focus();
        return isValid;
    }

    /// <summary>
    /// Yalnızca hatalı görünen alanlara yeniden bakar; henüz doldurulmamış alanlar kullanıcı yazarken kızarmaz.
    /// </summary>
    public void Recheck()
    {
        foreach ((BaseEdit editor, _) in FindInvalid())
            _validator.Validate(editor);
        ShowMessage();
    }

    public void Dispose() => _validator.Dispose();

    private void Add(BaseEdit editor, ValidationRuleBase rule, string errorText)
    {
        rule.ErrorText = errorText;
        _validator.SetValidationRule(editor, rule);
        _validator.SetIconAlignment(editor, ErrorIconAlignment.MiddleRight);
        _rules.Add((editor, errorText));
        editor.EditValueChanged += (_, _) => Recheck();
    }

    // Kuralların eklenme sırası ekrandaki sıradır; "ilk hata" en üstteki alandır.
    private List<(BaseEdit Editor, string ErrorText)> FindInvalid()
    {
        IList<Control> invalid = _validator.GetInvalidControls();
        return _rules.Where(r => invalid.Contains(r.Editor)).ToList();
    }

    private void ShowMessage()
    {
        string? error = FindInvalid().FirstOrDefault().ErrorText;
        _message.Text = error ?? _hint;
        _message.Appearance.ForeColor = error == null ? AppTheme.MutedText : AppTheme.DangerText;
    }

    private sealed class PredicateRule(Func<bool> isValid) : ValidationRule
    {
        public override bool Validate(Control control, object value) => isValid();
    }
}
