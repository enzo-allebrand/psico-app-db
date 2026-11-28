namespace Observatorio.Domain.Dtos;

public class MetricaGestoraDto
{
    public string Municipio { get; set; } = string.Empty;
    public string Perfil { get; set; } = string.Empty;
    public string TermoAgregado { get; set; } = string.Empty;
    public long TotalConsultas { get; set; }
    public long UsuariosDistintos { get; set; }
}
