using AutoMapper;
using CrediFlow.Application.Common.Interfaces;
using CrediFlow.Application.Features.Operaciones.DTOs;
using CrediFlow.Domain.Entities;
using MediatR;

namespace CrediFlow.Application.Features.Operaciones.Commands;

public record CreateOperacionCommand(OperacionCreateDto Dto) : IRequest<int>;

public class CreateOperacionCommandHandler : IRequestHandler<CreateOperacionCommand, int>
{
    private readonly ICrediFlowDbContext _db;
    private readonly IMapper _mapper;

    public CreateOperacionCommandHandler(ICrediFlowDbContext db, IMapper mapper)
    { _db = db; _mapper = mapper; }

    public async Task<int> Handle(CreateOperacionCommand req, CancellationToken ct)
    {
        var entity = _mapper.Map<Operacion>(req.Dto);
        entity.FechaRegistro = DateTime.Now;
        _db.Operaciones.Add(entity);
        await _db.SaveChangesAsync(ct);
        return entity.OperacionID;
    }
}
