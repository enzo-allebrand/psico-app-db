namespace Observatorio.Domain.Entities;

public class Publicacao
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public DateTime? DataSite { get; set; }
    public DateTime? DataObra { get; set; }
    public int FonteId { get; set; }
    public int? ObraId { get; set; }
}
