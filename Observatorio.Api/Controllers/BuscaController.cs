using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Observatorio.Domain.DTO;
using Observatorio.Domain.DTO.Requests;
using Observatorio.Domain.Interfaces.Application;

namespace Observatorio.Api.Controllers;

[Route("api/[controller]")]
[Authorize]
public class BuscaController : ObservatorioControllerBase
{
    private readonly IBuscaService _service;

    public BuscaController(IBuscaService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<ActionResult<RetornoApi>> Pesquisar([FromBody] BuscaRequest request)
        => Ok(RetornoApi.Sucesso(await _service.PesquisarAsync(ObterAuth(), request.Termo, request.Finalidade, request.PrazoGuardaDias, request.IncluirNaoVigentes)));
}
