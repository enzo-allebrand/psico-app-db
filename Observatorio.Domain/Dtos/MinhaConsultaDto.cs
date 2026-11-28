namespace Observatorio.Domain.Dtos;

public class MinhaConsultaDto
{
    public int Id { get; set; }
    public string Termo { get; set; } = string.Empty;
    public string Finalidade { get; set; } = string.Empty;
    public int PrazoGuardaDias { get; set; }
    public DateTimeOffset DataHora { get; set; }
    public bool PrazoExpirado { get; set; }
}
