using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Observatorio.Application.Interfaces;

namespace Observatorio.Web.Controllers;

[Route("api/[controller]")]
public class GestaoController : ApiControllerBase
{
    private readonly IGestaoAuditoriaService _gestaoService;

    public GestaoController(IGestaoAuditoriaService gestaoService)
    {
        _gestaoService = gestaoService;
    }

    [HttpGet("/health")]
    [AllowAnonymous]
    public async Task<IActionResult> Health()
    {
        var dbOk = await _gestaoService.VerificarSaudeBancoAsync();
        if (!dbOk)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { status = "unhealthy", database = "disconnected" });
        }

        return Ok(new { status = "healthy", database = "connected" });
    }

    [HttpGet("metricas")]
    [Authorize(Roles = "gestor,curador")]
    public Task<IActionResult> ObterMetricas()
    {
        return ExecutarAsync(async () =>
        {
            var resumo = await _gestaoService.ObterResumoGestaoAsync();
            return Ok(resumo);
        });
    }

    [HttpPost("expurgar")]
    [Authorize(Roles = "gestor,curador")]
    public Task<IActionResult> Expurgar()
    {
        return ExecutarAsync(async () =>
        {
            var removidos = await _gestaoService.ExecutarExpurgoConsultasVencidasAsync();
            return Ok(new { removidos, mensagem = $"Expurgo concluído: {removidos} registro(s) com prazo de retenção encerrado foram removidos." });
        });
    }

    [HttpGet("auditoria")]
    [Authorize(Roles = "gestor,curador")]
    public Task<IActionResult> ListarAuditoria([FromQuery] string? filtroTabela)
    {
        return ExecutarAsync(async () =>
        {
            var logs = await _gestaoService.ListarLogsAuditoriaAsync(filtroTabela, 100);
            return Ok(logs);
        });
    }
}
