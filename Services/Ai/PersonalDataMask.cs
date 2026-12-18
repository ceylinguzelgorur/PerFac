using System.Text.RegularExpressions;
using PerFac.Models;

namespace PerFac.Services.Ai;

/// <summary>
/// Serbest metindeki kişisel bilgileri gizler: e-posta, telefon ve kimlik numarası, talep sahibinin adı ve
/// kullanıcı adı. Başka kişilerin adlarını tanıyamaz.
/// </summary>
internal static partial class PersonalDataMask
{
    private const string Hidden = "[gizlendi]";

    public static string Apply(string text, Employee employee)
    {
        text = EmailPattern().Replace(text, Hidden);
        text = LongNumberPattern().Replace(text, Hidden);

        // Ad "Ayşe Nur" gibi iki kelimeyse kelimeler ayrı ayrı da gizlenir.
        IEnumerable<string> names = $"{employee.Username} {employee.FirstName} {employee.LastName}"
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);
        foreach (string name in names)
        {
            // \b: "Can" adı "canlı" kelimesini bozmasın; "Can'ın" ise gizlensin.
            text = Regex.Replace(text, $@"\b{Regex.Escape(name)}\b", Hidden, RegexOptions.IgnoreCase);
        }
        return text;
    }

    [GeneratedRegex(@"\S+@\S+")]
    private static partial Regex EmailPattern();

    // En az 9 haneli sayılar; aradaki boşluk, tire ve parantez sayılmaz. Tarihler 8 hane olduğu için kalır.
    [GeneratedRegex(@"\+?\d(?:[\s()-]*\d){8,}")]
    private static partial Regex LongNumberPattern();
}
