namespace CrediFlow.Domain.Entities;

public class ConversacionIA
{
    public int ConversacionID { get; set; }
    public string Pregunta { get; set; } = null!;
    public string Respuesta { get; set; } = null!;
    public int? TokensUsados { get; set; }
    public DateTime FechaCreacion { get; set; }
}
