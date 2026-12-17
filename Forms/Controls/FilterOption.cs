namespace PerFac.Forms.Controls;

/// <summary>Liste üstündeki filtre kutusunun bir satırı.</summary>
internal sealed record FilterOption(int Id, string Name)
{
    /// <summary>"Tümü" satırının Id'si; veritabanındaki Id'ler 1'den başlar.</summary>
    public const int All = 0;
}
