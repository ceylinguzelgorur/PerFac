namespace PerFac.Services.Ai;

/// <summary>
/// Yapay zekâ asistanının sözleşmesi. Yalnızca öneri metni üretir; izni onaylayacak ya da reddedecek metodu yoktur.
/// </summary>
public interface IAiAssistant
{
    /// <summary>İzin talebi için 2-3 cümlelik Türkçe değerlendirme. Cevap alınamazsa AiServiceException fırlatır.</summary>
    Task<AiSummary> SummarizeAsync(LeaveFacts facts, CancellationToken cancellationToken);
}
