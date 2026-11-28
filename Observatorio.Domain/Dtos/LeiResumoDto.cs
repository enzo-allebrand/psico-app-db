namespace Observatorio.Domain.Dtos;

public class LeiResumoDto
{
    public int Id { get; set; }
    public string Numero { get; set; } = string.Empty;
    public DateTime DataLei { get; set; }
    public string Ementa { get; set; } = string.Empty;
    public string SituacaoVigencia { get; set; } = string.Empty;
    public DateTime DataConferencia { get; set; }
    public string FonteNome { get; set; } = string.Empty;
    public int? PublicacaoId { get; set; }
    public bool NoAcervo => PublicacaoId.HasValue;
    public int TotalCitacoesFuncao { get; set; }
    public int PublicacoesQueCitam { get; set; }
}
