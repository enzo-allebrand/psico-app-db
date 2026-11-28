using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Observatorio.Application.Interfaces;
using Observatorio.Web.Contracts;
using Observatorio.Web.Security;

namespace Observatorio.Web.Controllers;

[Route("api/[controller]")]
[Authorize(Roles = "curador")]
public class CuradoriaController : ApiControllerBase
{
    private readonly ICuradoriaService _curadoriaService;
    private readonly ICurrentUserAccessor _currentUser;

    public CuradoriaController(ICuradoriaService curadoriaService, ICurrentUserAccessor currentUser)
    {
        _curadoriaService = curadoriaService;
        _currentUser = currentUser;
    }

    [HttpGet]
    public Task<IActionResult> ObterPainel([FromQuery] string? filtroOrigem)
    {
        return ExecutarAsync(async () =>
        {
            var painel = await _curadoriaService.ObterPainelAsync(filtroOrigem);
            return Ok(painel);
        });
    }

    [HttpPost("classificacoes")]
    public Task<IActionResult> CriarClassificacao([FromBody] CriarClassificacaoRequest request)
    {
        return ExecutarAsync(async () =>
        {
            await _curadoriaService.CriarClassificacaoAsync(request.PublicacaoId, request.EixoId, request.Origem, _currentUser.UserId);
            return Ok(new { mensagem = "Classificação salva com sucesso." });
        });
    }

    [HttpPost("classificacoes/{id:int}/homologar")]
    public Task<IActionResult> Homologar(int id)
    {
        return ExecutarAsync(async () =>
        {
            await _curadoriaService.HomologarClassificacaoAsync(id, _currentUser.UserId);
            return Ok(new { mensagem = "Classificação aprovada e registrada na curadoria." });
        });
    }

    [HttpDelete("classificacoes/{id:int}")]
    public Task<IActionResult> ExcluirClassificacao(int id)
    {
        return ExecutarAsync(async () =>
        {
            await _curadoriaService.ExcluirClassificacaoAsync(id);
            return Ok(new { mensagem = "Classificação removida." });
        });
    }

    [HttpPost("eixos")]
    public Task<IActionResult> CriarEixo([FromBody] CriarEixoRequest request)
    {
        return ExecutarAsync(async () =>
        {
            var id = await _curadoriaService.CriarEixoAsync(request.Nome);
            return Ok(new { id, mensagem = $"Eixo temático '{request.Nome}' criado." });
        });
    }
}
