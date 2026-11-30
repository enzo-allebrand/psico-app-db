using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Observatorio.Api.Auth;
using Observatorio.Domain.DTO;
using Observatorio.Domain.Interfaces.Application;

namespace Observatorio.Api.Controllers;

[Route("api/[controller]")]
[Authorize(Policy = Politicas.GestorOuCurador)]
public class GestaoController : ObservatorioControllerBase
{
    private const int LimiteAuditoria = 100;

    private readonly IGestaoAuditoriaService _service;

    public GestaoController(IGestaoAuditoriaService service)
    {
        _service = service;
    }

    // Smoke test pós-deploy e probes do Kubernetes: confere a conexão com o banco.
    [HttpGet("/health")]
    [AllowAnonymous]
    public async Task<IActionResult> Health()
    {
        var dbOk = await _service.VerificarSaudeBancoAsync();
        return dbOk
            ? Ok(new { status = "healthy", database = "connected" })
            : StatusCode(StatusCodes.Status503ServiceUnavailable, new { status = "unhealthy", database = "disconnected" });
    }

    [HttpGet("metricas")]
    public async Task<ActionResult<RetornoApi>> ObterMetricas()
        => Ok(RetornoApi.Sucesso(await _service.ObterResumoGestaoAsync()));

    [HttpPost("expurgar")]
    public async Task<ActionResult<RetornoApi>> Expurgar()
    {
        var removidos = await _service.ExecutarExpurgoConsultasVencidasAsync();
        return Ok(RetornoApi.Sucesso(new { removidos }, $"Expurgo concluído: {removidos} registro(s) com prazo de retenção encerrado foram removidos."));
    }

    [HttpGet("auditoria")]
    public async Task<ActionResult<RetornoApi>> ListarAuditoria([FromQuery] string? filtroTabela)
        => Ok(RetornoApi.Sucesso(await _service.ListarLogsAuditoriaAsync(filtroTabela, LimiteAuditoria)));
}
