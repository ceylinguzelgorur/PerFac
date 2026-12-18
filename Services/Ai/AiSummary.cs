namespace PerFac.Services.Ai;

/// <summary>Asistanın cevabı.</summary>
/// <param name="FallbackNotice">Cevabı yedek asistan verdiyse bunun nedeni; asıl asistan verdiyse null.</param>
public record AiSummary(string Text, string? FallbackNotice = null);
