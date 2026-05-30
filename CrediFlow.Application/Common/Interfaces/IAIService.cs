namespace CrediFlow.Application.Common.Interfaces;

public record AIChatResult(string Respuesta, int? TokensUsados, string? SqlEjecutado, object? Datos);

public interface IAIService
{
    Task<AIChatResult> PreguntarSobreDatosAsync(string pregunta, CancellationToken ct = default);
    Task<string> AnalizarRiesgoAsync(int operacionId, CancellationToken ct = default);
}
