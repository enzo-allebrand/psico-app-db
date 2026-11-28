namespace Observatorio.Domain.Dtos;

public class GestaoResumoDto
{
    public IReadOnlyList<MetricaGestoraDto> Metricas { get; set; } = [];
    public int ConsultasAtivas { get; set; }
    public int ConsultasExpiradas { get; set; }
}
