namespace CrediFlow.Domain.Entities;

public class Operacion
{
    public int OperacionID { get; set; }
    public string Identificacion { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public string TipoCreditoCodigo { get; set; } = null!;
    public decimal Monto { get; set; }
    public DateTime FechaInicio { get; set; }
    public int PlazoMeses { get; set; }
    public string EstadoCodigo { get; set; } = null!;
    public DateTime FechaRegistro { get; set; }

    public TipoCredito? TipoCredito { get; set; }
    public EstadoOperacion? Estado { get; set; }

    public DateTime FechaFin => FechaInicio.AddMonths(PlazoMeses);
}
