namespace Observatorio.Domain.Dtos;

public class VinculoEdicaoDto
{
    public int Id { get; set; }
    public int PublicacaoAntigaId { get; set; }
    public string PublicacaoAntigaTitulo { get; set; } = string.Empty;
    public int PublicacaoRecenteId { get; set; }
    public string PublicacaoRecenteTitulo { get; set; } = string.Empty;
    public bool MaisRecente { get; set; }
    public string? ObraTitulo { get; set; }
}
