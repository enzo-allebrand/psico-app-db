namespace Observatorio.Domain.Dtos;

public class ItemListaDetalheDto
{
    public int Id { get; set; }
    public int ListaId { get; set; }
    public string NomeLista { get; set; } = string.Empty;
    public int PublicacaoId { get; set; }
    public string PublicacaoTitulo { get; set; } = string.Empty;
    public int? PaginaId { get; set; }
    public int? NumeroArquivo { get; set; }
    public int? NumeroImpresso { get; set; }
    public int? NumeroVersao { get; set; }
    public bool? VersaoVigente { get; set; }
}
