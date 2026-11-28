namespace Observatorio.Domain.Entities;

public class Obra
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
}
