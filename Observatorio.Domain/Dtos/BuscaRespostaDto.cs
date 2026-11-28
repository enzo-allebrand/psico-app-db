namespace Observatorio.Domain.Dtos;

public class BuscaRespostaDto
{
    public string Termo { get; set; } = string.Empty;
    public long TempoMs { get; set; }
    public IReadOnlyList<ResultadoBuscaDto> Resultados { get; set; } = [];
}
