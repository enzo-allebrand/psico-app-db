using Observatorio.Domain.DTO;
using Observatorio.Domain.Entities;

namespace Observatorio.Domain.Interfaces.Application;

public interface IGestaoAuditoriaService
{
    Task<GestaoResumoDto> ObterResumoGestaoAsync();
    Task<int> ExecutarExpurgoConsultasVencidasAsync();
    Task<IReadOnlyList<LogAuditoria>> ListarLogsAuditoriaAsync(string? filtroTabela = null, int limite = 100);
    Task<bool> VerificarSaudeBancoAsync();
}
