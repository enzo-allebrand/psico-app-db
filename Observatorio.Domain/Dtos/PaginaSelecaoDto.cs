namespace Observatorio.Domain.Dtos;

public class PaginaSelecaoDto
{
    public int PaginaId { get; set; }
    public string PublicacaoTitulo { get; set; } = string.Empty;
    public int NumeroVersao { get; set; }
    public int NumeroArquivo { get; set; }
    public int? NumeroImpresso { get; set; }
}
