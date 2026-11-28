namespace Observatorio.Domain.Dtos;

public class AnotacaoDetalheDto
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public int PaginaId { get; set; }
    public int PublicacaoId { get; set; }
    public string PublicacaoTitulo { get; set; } = string.Empty;
    public int NumeroVersao { get; set; }
    public bool VersaoVigente { get; set; }
    public int NumeroArquivo { get; set; }
    public int? NumeroImpresso { get; set; }
    public string Trecho { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; }
}
