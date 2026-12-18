using PerFac.Models;

namespace PerFac.Services.Ai;

/// <summary>
/// Asistana verilen bilgilerin tamamı. Ad, kullanıcı adı, e-posta ve şifre için alan yoktur;
/// asistan bu bilgileri isteseydi bile alamazdı.
/// </summary>
/// <param name="RemainingDays">O yıl kalan yıllık izin; bu talebin günleri düşülmüş haldedir (İZ6).</param>
/// <param name="ColleaguesOnLeave">Aynı departmanda bu tarihlerde onaylı izni olan kişi sayısı.</param>
/// <param name="Reason">Personelin açıklaması; hastalık izninde her zaman null'dır.</param>
public record LeaveFacts(LeaveKind Kind, bool DeductsFromQuota, DateTime StartDate, DateTime EndDate,
    int DayCount, int RemainingDays, int ColleaguesOnLeave, string? Reason);
