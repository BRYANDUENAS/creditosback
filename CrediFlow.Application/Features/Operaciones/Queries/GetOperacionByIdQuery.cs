using AutoMapper;
using CrediFlow.Application.Common.Interfaces;
using CrediFlow.Application.Features.Operaciones.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CrediFlow.Application.Features.Operaciones.Queries;

public record GetOperacionByIdQuery(int Id) : IRequest<OperacionDto?>;

public class GetOperacionByIdQueryHandler : IRequestHandler<GetOperacionByIdQuery, OperacionDto?>
{
    private readonly ICrediFlowDbContext _db;
    private readonly IMapper _mapper;

    public GetOperacionByIdQueryHandler(ICrediFlowDbContext db, IMapper mapper)
    { _db = db; _mapper = mapper; }

    public async Task<OperacionDto?> Handle(GetOperacionByIdQuery req, CancellationToken ct)
    {
        var op = await _db.Operaciones
            .Include(x => x.TipoCredito)
            .Include(x => x.Estado)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.OperacionID == req.Id, ct);
        return op is null ? null : _mapper.Map<OperacionDto>(op);
    }
}
