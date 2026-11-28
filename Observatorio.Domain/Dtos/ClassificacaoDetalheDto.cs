namespace Observatorio.Domain.Dtos;

public class ClassificacaoDetalheDto
{
    public int Id { get; set; }
    public int PublicacaoId { get; set; }
    public string PublicacaoTitulo { get; set; } = string.Empty;
    public int EixoId { get; set; }
    public string EixoNome { get; set; } = string.Empty;
    public string Origem { get; set; } = string.Empty;
    public int? CuradorId { get; set; }
    public string? CuradorNome { get; set; }
    public DateTime DataClassificacao { get; set; }
    public bool RevisadaEmTabelaRevisa { get; set; }
    public DateTime? DataRevisao { get; set; }
}
