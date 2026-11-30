using Observatorio.Domain.Interfaces.Application;
using Observatorio.Domain.Interfaces.Repositories;
using Observatorio.Domain.DTO;
using Observatorio.Domain.Entities;

namespace Observatorio.Application.Services;

public class GestaoAuditoriaService : IGestaoAuditoriaService
{
    private readonly IGestaoAuditoriaRepository _gestaoRepository;

    public GestaoAuditoriaService(IGestaoAuditoriaRepository gestaoRepository)
    {
        _gestaoRepository = gestaoRepository;
    }

    public async Task<GestaoResumoDto> ObterResumoGestaoAsync()
    {
        var metricas = await _gestaoRepository.ListarMetricasGestoraViewAsync();
        var ativas = await _gestaoRepository.ContarConsultasAtivasAsync();
        var expiradas = await _gestaoRepository.ContarConsultasExpiradasAsync();

        return new GestaoResumoDto
        {
            Metricas = metricas,
            ConsultasAtivas = ativas,
            ConsultasExpiradas = expiradas
        };
    }

    public async Task<int> ExecutarExpurgoConsultasVencidasAsync()
    {
        var antes = await _gestaoRepository.ContarConsultasExpiradasAsync();
        await _gestaoRepository.ExecutarExpurgoConsultasVencidasProcedureAsync();
        return antes;
    }

    public Task<IReadOnlyList<LogAuditoria>> ListarLogsAuditoriaAsync(string? filtroTabela = null, int limite = 100) => _gestaoRepository.ListarLogsAuditoriaAsync(filtroTabela, limite);

    public Task<bool> VerificarSaudeBancoAsync() => _gestaoRepository.TestarConexaoAsync();
}
