using System.Security.Cryptography;

namespace PerFac.Services;

/// <summary>Tahmin edilemeyen geçici şifre üretir. Şifre saklanmaz; veritabanına yalnızca BCrypt özeti yazılır.</summary>
internal static class TemporaryPassword
{
    private const int Length = 12;

    // Elle yazarken karışan karakterler (0-O, 1-l-I) kullanılmaz.
    private const string UpperLetters = "ABCDEFGHJKMNPQRSTUVWXYZ";
    private const string LowerLetters = "abcdefghjkmnpqrstuvwxyz";
    private const string Digits = "23456789";

    /// <summary>En az bir büyük harf, bir küçük harf ve bir rakam içerir (G2).</summary>
    public static string Create()
    {
        // Random değil RandomNumberGenerator: Random'ın ürettiği sayılar tahmin edilebilir.
        char[] characters =
        [
            .. RandomNumberGenerator.GetItems<char>(UpperLetters, 1),
            .. RandomNumberGenerator.GetItems<char>(LowerLetters, 1),
            .. RandomNumberGenerator.GetItems<char>(Digits, 1),
            .. RandomNumberGenerator.GetItems<char>(UpperLetters + LowerLetters + Digits, Length - 3)
        ];
        RandomNumberGenerator.Shuffle<char>(characters); // İlk üç karakterin türü belli olmasın.
        return new string(characters);
    }
}
