namespace Observatorio.Domain.DTO.Requests;

public class AtualizarVigenciaLeiRequest
{
    public string SituacaoVigencia { get; set; } = "Em vigor";
    public DateTime DataConferencia { get; set; }
    public int? PublicacaoId { get; set; }
}
