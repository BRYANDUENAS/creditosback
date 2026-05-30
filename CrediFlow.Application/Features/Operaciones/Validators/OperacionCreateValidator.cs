using CrediFlow.Application.Features.Operaciones.DTOs;
using FluentValidation;

namespace CrediFlow.Application.Features.Operaciones.Validators;

public class OperacionCreateValidator : AbstractValidator<OperacionCreateDto>
{
    public OperacionCreateValidator()
    {
        RuleFor(x => x.Identificacion)
            .NotEmpty().WithMessage("La identificación es obligatoria.")
            .MaximumLength(10)
            .Matches(@"^\d+$").WithMessage("La identificación debe contener solo números.");

        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(100);

        RuleFor(x => x.TipoCreditoCodigo).NotEmpty().MaximumLength(15);

        RuleFor(x => x.Monto)
            .GreaterThan(0).WithMessage("El monto debe ser mayor a cero.");

        RuleFor(x => x.PlazoMeses)
            .GreaterThan(0).WithMessage("El plazo debe ser mayor a cero meses.")
            .LessThanOrEqualTo(600);

        RuleFor(x => x.FechaInicio)
            .NotEmpty().WithMessage("La fecha de inicio es obligatoria.");

        RuleFor(x => x.EstadoCodigo).NotEmpty().MaximumLength(15);
    }
}

public class OperacionUpdateValidator : AbstractValidator<OperacionUpdateDto>
{
    public OperacionUpdateValidator()
    {
        Include(new OperacionCreateValidator());
        RuleFor(x => x.OperacionID).GreaterThan(0);
    }
}
