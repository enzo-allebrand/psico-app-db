namespace Observatorio.Domain.Dtos;

public class DashboardResumoDto
{
    public int TotalPublicacoes { get; set; }
    public int TotalVersoes { get; set; }
    public int TotalPaginas { get; set; }
    public int TotalCategorias { get; set; }
    public int PublicacoesSemCategoria { get; set; }
    public int ClassificacoesIaPendentes { get; set; }
    public int ClassificacoesCurador { get; set; }
    public int TotalLeisCitadas { get; set; }
    public int LeisForaDoAcervo { get; set; }
    public int ConsultasExpiradas { get; set; }
    public int TotalLogsAuditoria { get; set; }
}
