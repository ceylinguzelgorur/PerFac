using PerFac.Exceptions;

namespace PerFac.Services.Ai;

/// <summary>
/// Dekoratör: kendisi de bir IAiAssistant'tır ve iki asistanı sarar. Asıl asistan cevap veremezse
/// yedeğe geçer. Yedekleme kararı programda yalnızca burada verilir.
/// </summary>
public class FallbackAiAssistant : IAiAssistant
{
    private readonly IAiAssistant _primary;
    private readonly IAiAssistant _backup;

    public FallbackAiAssistant(IAiAssistant primary, IAiAssistant backup)
    {
        _primary = primary;
        _backup = backup;
    }

    public async Task<AiSummary> SummarizeAsync(LeaveFacts facts, CancellationToken cancellationToken)
    {
        try
        {
            return await _primary.SummarizeAsync(facts, cancellationToken).ConfigureAwait(false);
        }
        catch (AiServiceException ex)
        {
            AiSummary summary = await _backup.SummarizeAsync(facts, cancellationToken).ConfigureAwait(false);
            return summary with
            {
                FallbackNotice = $"Yapay zekâ servisi şu an kullanılamıyor ({ex.Message}), yedek asistan cevapladı."
            };
        }
    }
}
