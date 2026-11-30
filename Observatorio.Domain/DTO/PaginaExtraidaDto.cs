namespace Observatorio.Domain.DTO;

public class PaginaExtraidaDto
{
    public int NumeroArquivo { get; set; }
    public int? NumeroImpresso { get; set; }
    public string Texto { get; set; } = string.Empty;
}
