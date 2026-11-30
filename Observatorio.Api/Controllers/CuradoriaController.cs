using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Observatorio.Api.Auth;
using Observatorio.Domain.DTO;
using Observatorio.Domain.DTO.Requests;
using Observatorio.Domain.Interfaces.Application;

namespace Observatorio.Api.Controllers;

[Route("api/[controller]")]
[Authorize(Policy = Politicas.Curador)]
public class CuradoriaController : ObservatorioControllerBase
{
    private readonly ICuradoriaService _service;

    public CuradoriaController(ICuradoriaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<RetornoApi>> ObterPainel([FromQuery] string? filtroOrigem)
        => Ok(RetornoApi.Sucesso(await _service.ObterPainelAsync(filtroOrigem)));

    [HttpPost("classificacoes")]
    public async Task<ActionResult<RetornoApi>> CriarClassificacao([FromBody] CriarClassificacaoRequest request)
    {
        await _service.CriarClassificacaoAsync(request.PublicacaoId, request.EixoId, request.Origem, ObterAuth());
        return Ok(RetornoApi.Sucesso(message: "Classificação salva com sucesso."));
    }

    [HttpPost("classificacoes/{id:int}/homologar")]
    public async Task<ActionResult<RetornoApi>> Homologar(int id)
    {
        await _service.HomologarClassificacaoAsync(id, ObterAuth());
        return Ok(RetornoApi.Sucesso(message: "Classificação aprovada e registrada na curadoria."));
    }

    [HttpDelete("classificacoes/{id:int}")]
    public async Task<ActionResult<RetornoApi>> ExcluirClassificacao(int id)
    {
        await _service.ExcluirClassificacaoAsync(id);
        return Ok(RetornoApi.Sucesso(message: "Classificação removida."));
    }

    [HttpPost("eixos")]
    public async Task<ActionResult<RetornoApi>> CriarEixo([FromBody] CriarEixoRequest request)
    {
        var id = await _service.CriarEixoAsync(request.Nome);
        return Ok(RetornoApi.Sucesso(new { id }, $"Eixo temático '{request.Nome}' criado."));
    }
}
