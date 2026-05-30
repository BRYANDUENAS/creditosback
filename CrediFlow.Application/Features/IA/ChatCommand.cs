using CrediFlow.Application.Common.Interfaces;
using CrediFlow.Domain.Entities;
using MediatR;

namespace CrediFlow.Application.Features.IA;

public record ChatRespuestaDto(string Respuesta, string? SqlEjecutado, object? Datos, int? TokensUsados);

public record ChatCommand(string Pregunta) : IRequest<ChatRespuestaDto>;

public class ChatCommandHandler : IRequestHandler<ChatCommand, ChatRespuestaDto>
{
    private readonly IAIService _ai;
    private readonly ICrediFlowDbContext _db;

    public ChatCommandHandler(IAIService ai, ICrediFlowDbContext db) { _ai = ai; _db = db; }

    public async Task<ChatRespuestaDto> Handle(ChatCommand req, CancellationToken ct)
    {
        var result = await _ai.PreguntarSobreDatosAsync(req.Pregunta, ct);

        _db.ConversacionesIA.Add(new ConversacionIA
        {
            Pregunta = req.Pregunta,
            Respuesta = result.Respuesta,
            TokensUsados = result.TokensUsados,
            FechaCreacion = DateTime.Now
        });
        await _db.SaveChangesAsync(ct);

        return new ChatRespuestaDto(result.Respuesta, result.SqlEjecutado, result.Datos, result.TokensUsados);
    }
}

public record AnalizarRiesgoCommand(int OperacionId) : IRequest<string>;

public class AnalizarRiesgoCommandHandler : IRequestHandler<AnalizarRiesgoCommand, string>
{
    private readonly IAIService _ai;
    public AnalizarRiesgoCommandHandler(IAIService ai) { _ai = ai; }

    public Task<string> Handle(AnalizarRiesgoCommand req, CancellationToken ct)
        => _ai.AnalizarRiesgoAsync(req.OperacionId, ct);
}
