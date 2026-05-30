using CrediFlow.Application.Common.Interfaces;
using MediatR;

namespace CrediFlow.Application.Features.Operaciones.Commands;

public record DeleteOperacionCommand(int Id) : IRequest<bool>;

public class DeleteOperacionCommandHandler : IRequestHandler<DeleteOperacionCommand, bool>
{
    private readonly ICrediFlowDbContext _db;
    public DeleteOperacionCommandHandler(ICrediFlowDbContext db) { _db = db; }

    public async Task<bool> Handle(DeleteOperacionCommand req, CancellationToken ct)
    {
        var entity = await _db.Operaciones.FindAsync(new object[] { req.Id }, ct);
        if (entity is null) return false;
        _db.Operaciones.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
