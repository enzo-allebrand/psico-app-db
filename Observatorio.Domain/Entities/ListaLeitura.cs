namespace Observatorio.Domain.Entities;

public class ListaLeitura
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public string NomeLista { get; set; } = string.Empty;
}
