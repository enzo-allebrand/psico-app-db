namespace Observatorio.Domain.Entities;

public class Anotacao
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public int PaginaId { get; set; }
    public string Trecho { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; }
}
