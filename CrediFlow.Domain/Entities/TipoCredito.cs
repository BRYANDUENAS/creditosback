namespace CrediFlow.Domain.Entities;

public class TipoCredito
{
    public string Codigo { get; set; } = null!;
    public string Nombre { get; set; } = null!;

    public ICollection<Operacion> Operaciones { get; set; } = new List<Operacion>();
}
