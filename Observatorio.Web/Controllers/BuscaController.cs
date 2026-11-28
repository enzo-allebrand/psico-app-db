using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Observatorio.Application.Interfaces;
using Observatorio.Web.Contracts;
using Observatorio.Web.Security;

namespace Observatorio.Web.Controllers;

[Route("api/[controller]")]
[Authorize]
public class BuscaController : ApiControllerBase
{
    private readonly IBuscaService _buscaService;
    private readonly ICurrentUserAccessor _currentUser;

    public BuscaController(IBuscaService buscaService, ICurrentUserAccessor currentUser)
    {
        _buscaService = buscaService;
        _currentUser = currentUser;
    }

    [HttpPost]
    public Task<IActionResult> Pesquisar([FromBody] BuscaRequest request)
    {
        return ExecutarAsync(async () =>
        {
            var resposta = await _buscaService.PesquisarAsync(_currentUser.UserId, request.Termo, request.Finalidade, request.PrazoGuardaDias, request.IncluirNaoVigentes);
            return Ok(resposta);
        });
    }
}
