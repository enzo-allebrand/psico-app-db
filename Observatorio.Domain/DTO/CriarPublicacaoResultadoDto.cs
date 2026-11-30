namespace Observatorio.Domain.DTO;

public class CriarPublicacaoResultadoDto
{
    public int PublicacaoId { get; set; }
    public string Mensagem { get; set; } = string.Empty;
    public bool PossuiAviso { get; set; }
}
