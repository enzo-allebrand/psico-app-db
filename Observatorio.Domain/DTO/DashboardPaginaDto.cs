namespace Observatorio.Domain.DTO;

public class DashboardPaginaDto
{
    public DashboardResumoDto Resumo { get; set; } = new();
    public IReadOnlyList<VinculoEdicaoDto> VinculosEdicao { get; set; } = [];
}
