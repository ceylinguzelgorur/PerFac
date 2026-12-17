using DevExpress.XtraEditors.DXErrorProvider;

namespace PerFac.Forms;

/// <summary>Giriş formlarında tekrar eden alan uyarıları (H1).</summary>
public static class FormRules
{
    public static void Require(DXValidationProvider validator, Control control, string errorText) =>
        validator.SetValidationRule(control, new ConditionValidationRule
        {
            ConditionOperator = ConditionOperator.IsNotBlank,
            ErrorText = errorText
        });

    public static void MustMatch(DXValidationProvider validator, Control control, Control other, string errorText) =>
        validator.SetValidationRule(control, new CompareAgainstControlValidationRule
        {
            Control = other,
            CompareControlOperator = CompareControlOperator.Equals,
            CaseSensitive = true,
            ErrorText = errorText
        });
}
