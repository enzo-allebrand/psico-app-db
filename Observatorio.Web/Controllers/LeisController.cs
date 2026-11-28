using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Observatorio.Application.Interfaces;
using Observatorio.Web.Contracts;

namespace Observatorio.Web.Controllers;

[Route("api/[controller]")]
[Authorize]
public class LeisController : ApiControllerBase
{
    private readonly ILeiService _leiService;

    public LeisController(ILeiService leiService)
    {
        _leiService = leiService;
    }

    [HttpGet]
    public Task<IActionResult> ObterPainel([FromQuery] int? leiId)
    {
        return ExecutarAsync(async () =>
        {
            var painel = await _leiService.ObterPainelAsync(leiId);
            return Ok(painel);
        });
    }

    [HttpPost]
    [Authorize(Roles = "curador")]
    public Task<IActionResult> CriarLei([FromBody] CriarLeiRequest request)
    {
        return ExecutarAsync(async () =>
        {
            var id = await _leiService.CriarLeiAsync(request.Numero, request.DataLei, request.Ementa, request.SituacaoVigencia, request.DataConferencia, request.FonteId, request.PublicacaoId);
            return Ok(new { id, mensagem = $"Lei {request.Numero} cadastrada com sucesso." });
        });
    }

    [HttpPut("{id:int}/vigencia")]
    [Authorize(Roles = "curador")]
    public Task<IActionResult> AtualizarVigencia(int id, [FromBody] AtualizarVigenciaLeiRequest request)
    {
        return ExecutarAsync(async () =>
        {
            await _leiService.AtualizarVigenciaAsync(id, request.SituacaoVigencia, request.DataConferencia, request.PublicacaoId);
            return Ok(new { mensagem = "Situação de vigência da lei atualizada." });
        });
    }
}
