namespace Observatorio.Domain.Dtos;

public class CitacaoLeiDetalheDto
{
    public int CitacaoId { get; set; }
    public int LeiId { get; set; }
    public string LeiNumero { get; set; } = string.Empty;
    public int PublicacaoId { get; set; }
    public string PublicacaoTitulo { get; set; } = string.Empty;
    public int NumeroVersao { get; set; }
    public bool VersaoVigente { get; set; }
    public int PaginaId { get; set; }
    public int NumeroArquivo { get; set; }
    public int? NumeroImpresso { get; set; }
}
