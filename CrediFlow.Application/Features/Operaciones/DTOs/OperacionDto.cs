namespace CrediFlow.Application.Features.Operaciones.DTOs;

public class OperacionDto
{
    public int OperacionID { get; set; }
    public string Identificacion { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public string TipoCreditoCodigo { get; set; } = null!;
    public string TipoCreditoNombre { get; set; } = null!;
    public decimal Monto { get; set; }
    public DateTime FechaInicio { get; set; }
    public int PlazoMeses { get; set; }
    public DateTime FechaFin { get; set; }
    public string EstadoCodigo { get; set; } = null!;
    public string EstadoNombre { get; set; } = null!;
    public string? EstadoColor { get; set; }
    public DateTime FechaRegistro { get; set; }
}

public class OperacionCreateDto
{
    public string Identificacion { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public string TipoCreditoCodigo { get; set; } = null!;
    public decimal Monto { get; set; }
    public DateTime FechaInicio { get; set; }
    public int PlazoMeses { get; set; }
    public string EstadoCodigo { get; set; } = null!;
}

public class OperacionUpdateDto : OperacionCreateDto
{
    public int OperacionID { get; set; }
}
