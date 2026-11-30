using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Observatorio.Api.Auth;
using Observatorio.Domain.DTO;
using Observatorio.Domain.DTO.Requests;
using Observatorio.Domain.Interfaces.Application;

namespace Observatorio.Api.Controllers;

[Route("api/[controller]")]
[Authorize]
public class LeisController : ObservatorioControllerBase
{
    private readonly ILeiService _service;

    public LeisController(ILeiService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<RetornoApi>> ObterPainel([FromQuery] int? leiId)
        => Ok(RetornoApi.Sucesso(await _service.ObterPainelAsync(leiId)));

    [HttpPost]
    [Authorize(Policy = Politicas.Curador)]
    public async Task<ActionResult<RetornoApi>> CriarLei([FromBody] CriarLeiRequest request)
    {
        var id = await _service.CriarLeiAsync(request.Numero, request.DataLei, request.Ementa, request.SituacaoVigencia, request.DataConferencia, request.FonteId, request.PublicacaoId);
        return Ok(RetornoApi.Sucesso(new { id }, $"Lei {request.Numero} cadastrada com sucesso."));
    }

    [HttpPut("{id:int}/vigencia")]
    [Authorize(Policy = Politicas.Curador)]
    public async Task<ActionResult<RetornoApi>> AtualizarVigencia(int id, [FromBody] AtualizarVigenciaLeiRequest request)
    {
        await _service.AtualizarVigenciaAsync(id, request.SituacaoVigencia, request.DataConferencia, request.PublicacaoId);
        return Ok(RetornoApi.Sucesso(message: "Situação de vigência da lei atualizada."));
    }
}
