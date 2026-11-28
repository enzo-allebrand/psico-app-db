namespace Observatorio.Domain.Entities;

public class Consulta
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public DateTimeOffset DataHora { get; set; }
    public string Termo { get; set; } = string.Empty;
    public string Finalidade { get; set; } = string.Empty;
    public int PrazoGuardaDias { get; set; }
}
