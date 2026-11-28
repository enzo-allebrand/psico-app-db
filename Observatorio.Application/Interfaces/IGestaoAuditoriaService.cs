using Observatorio.Domain.Dtos;
using Observatorio.Domain.Entities;

namespace Observatorio.Application.Interfaces;

public interface IGestaoAuditoriaService
{
    Task<GestaoResumoDto> ObterResumoGestaoAsync();
    Task<int> ExecutarExpurgoConsultasVencidasAsync();
    Task<IReadOnlyList<LogAuditoria>> ListarLogsAuditoriaAsync(string? filtroTabela = null, int limite = 100);
    Task<bool> VerificarSaudeBancoAsync();
}
