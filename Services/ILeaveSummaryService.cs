using PerFac.Models;
using PerFac.Services.Ai;

namespace PerFac.Services;

/// <summary>İzin talebi için yapay zekâ önerisi. Talebi değiştirmez; karar Admin'indir.</summary>
public interface ILeaveSummaryService
{
    /// <summary>Admin: bekleyen talep için öneri üretir.</summary>
    Task<AiSummary> SummarizeAsync(User caller, int requestId, CancellationToken cancellationToken);
}
