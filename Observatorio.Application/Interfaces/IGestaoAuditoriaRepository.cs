using Observatorio.Domain.Dtos;
using Observatorio.Domain.Entities;

namespace Observatorio.Application.Interfaces;

public interface IGestaoAuditoriaRepository
{
    Task<IReadOnlyList<MetricaGestoraDto>> ListarMetricasGestoraViewAsync();
    Task<int> ContarConsultasExpiradasAsync();
    Task<int> ContarConsultasAtivasAsync();
    Task ExecutarExpurgoConsultasVencidasProcedureAsync();
    Task<IReadOnlyList<LogAuditoria>> ListarLogsAuditoriaAsync(string? filtroTabela = null, int limite = 100);
    Task<bool> TestarConexaoAsync();
}
