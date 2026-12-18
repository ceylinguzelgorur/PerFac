namespace PerFac.Services.Ai;

/// <summary>İnternetsiz çalışan yedek asistan: kalan gün ve çakışma sayısına göre hazır cümleler kurar.</summary>
public class RuleBasedAssistant : IAiAssistant
{
    // Beklenecek bir iş yoktur; sözleşmeye uymak için cevap tamamlanmış bir Task olarak döner.
    public Task<AiSummary> SummarizeAsync(LeaveFacts facts, CancellationToken cancellationToken) =>
        Task.FromResult(new AiSummary($"{DescribeQuota(facts)} {DescribeColleagues(facts)} {Suggest(facts)}"));

    private static string DescribeQuota(LeaveFacts facts) => facts.DeductsFromQuota
        ? $"Talep {facts.DayCount} gün sürüyor; onaylanırsa personelin {facts.StartDate.Year} yılı için "
          + $"{facts.RemainingDays} gün yıllık izni kalır."
        : $"Talep {facts.DayCount} gün sürüyor ve yıllık izin hakkından düşmez.";

    private static string DescribeColleagues(LeaveFacts facts) => facts.ColleaguesOnLeave == 0
        ? "Aynı departmanda bu tarihlerde onaylı izni olan başka kimse yok."
        : $"Aynı departmanda bu tarihlerde onaylı izni olan {facts.ColleaguesOnLeave} kişi daha var.";

    private static string Suggest(LeaveFacts facts)
    {
        if (!facts.DeductsFromQuota)
            return "Karar vermeden önce rapor evrakını kontrol edin.";
        return facts.ColleaguesOnLeave == 0
            ? "Onaylamaya engel bir durum görünmüyor."
            : "Onaylamadan önce departmanın iş planını gözden geçirin.";
    }
}
