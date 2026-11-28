namespace Observatorio.Domain.Dtos;

public class PaginaExtraidaDto
{
    public int NumeroArquivo { get; set; }
    public int? NumeroImpresso { get; set; }
    public string Texto { get; set; } = string.Empty;
}
