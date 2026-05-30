namespace CrediFlow.Domain.Entities;

public class EstadoOperacion
{
    public string Codigo { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public string? Color { get; set; }

    public ICollection<Operacion> Operaciones { get; set; } = new List<Operacion>();
}
