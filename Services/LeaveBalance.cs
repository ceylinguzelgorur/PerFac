namespace PerFac.Services;

/// <summary>Bir yılın yıllık izin özeti. Veritabanında tutulmaz, her seferinde hesaplanır (İZ6).</summary>
/// <param name="TotalDays">O yılın toplam hakkı.</param>
/// <param name="UsedDays">Onaylı ve bekleyen yıllık izin günleri.</param>
public record LeaveBalance(int Year, int TotalDays, int UsedDays)
{
    public int RemainingDays => TotalDays - UsedDays;
}
