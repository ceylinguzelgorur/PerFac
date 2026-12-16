namespace PerFac.Exceptions;

/// <summary>
/// Bir iş kuralı çiğnendiğinde fırlatılır. Mesajı kullanıcıya gösterilecek kadar anlaşılırdır.
/// </summary>
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message)
    {
    }
}
