namespace Observatorio.Domain.Entities;

public class Lei
{
    public int Id { get; set; }
    public string Numero { get; set; } = string.Empty;
    public DateTime DataLei { get; set; }
    public string Ementa { get; set; } = string.Empty;
    public string SituacaoVigencia { get; set; } = "Em vigor";
    public DateTime DataConferencia { get; set; }
    public int FonteId { get; set; }
    public int? PublicacaoId { get; set; }
}
