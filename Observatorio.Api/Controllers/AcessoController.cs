using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Observatorio.Domain.DTO;
using Observatorio.Domain.Interfaces.Application;

namespace Observatorio.Api.Controllers;

// Controle de acesso às telas do Observatorio.Web (core/controleAcesso.js). O front só esconde a tela;
// os dados continuam protegidos pelas policies de cada endpoint.
[Route("api/[controller]")]
[Authorize]
public class AcessoController : ObservatorioControllerBase
{
    private readonly IPermissaoAcessoService _service;

    public AcessoController(IPermissaoAcessoService service)
    {
        _service = service;
    }

    [HttpGet("verificar-tela")]
    public ActionResult<RetornoApi> VerificarTela([FromQuery] string? url)
        => Ok(RetornoApi.Sucesso(new { permitido = _service.PodeAcessarTela(ObterAuth(), url) }));
}
