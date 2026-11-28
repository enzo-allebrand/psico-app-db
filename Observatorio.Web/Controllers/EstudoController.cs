using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Observatorio.Application.Interfaces;
using Observatorio.Web.Contracts;
using Observatorio.Web.Security;

namespace Observatorio.Web.Controllers;

[Route("api/[controller]")]
[Authorize]
public class EstudoController : ApiControllerBase
{
    private readonly IEstudoService _estudoService;
    private readonly ICurrentUserAccessor _currentUser;

    public EstudoController(IEstudoService estudoService, ICurrentUserAccessor currentUser)
    {
        _estudoService = estudoService;
        _currentUser = currentUser;
    }

    [HttpGet]
    public Task<IActionResult> ObterResumo()
    {
        return ExecutarAsync(async () =>
        {
            var resumo = await _estudoService.ObterResumoUsuarioAsync(_currentUser.UserId);
            return Ok(resumo);
        });
    }

    [HttpGet("listas")]
    public Task<IActionResult> ListarMinhasListas()
    {
        return ExecutarAsync(async () =>
        {
            var listas = await _estudoService.ListarMinhasListasAsync(_currentUser.UserId);
            return Ok(listas);
        });
    }

    [HttpPost("listas")]
    public Task<IActionResult> CriarLista([FromBody] CriarListaRequest request)
    {
        return ExecutarAsync(async () =>
        {
            var id = await _estudoService.CriarListaAsync(_currentUser.UserId, request.NomeLista);
            return Ok(new { id, mensagem = $"Lista \"{request.NomeLista}\" criada com sucesso." });
        });
    }

    [HttpDelete("listas/{id:int}")]
    public Task<IActionResult> ExcluirLista(int id)
    {
        return ExecutarAsync(async () =>
        {
            await _estudoService.ExcluirListaAsync(_currentUser.UserId, id);
            return Ok(new { mensagem = "Lista removida." });
        });
    }

    [HttpPost("listas/itens")]
    public Task<IActionResult> AdicionarItem([FromBody] AdicionarItemListaRequest request)
    {
        return ExecutarAsync(async () =>
        {
            await _estudoService.AdicionarItemListaAsync(_currentUser.UserId, request.ListaId, request.PublicacaoId, request.PaginaId);
            return Ok(new { mensagem = "Página adicionada à sua lista de leitura." });
        });
    }

    [HttpDelete("listas/itens/{id:int}")]
    public Task<IActionResult> RemoverItem(int id)
    {
        return ExecutarAsync(async () =>
        {
            await _estudoService.RemoverItemListaAsync(_currentUser.UserId, id);
            return Ok(new { mensagem = "Item removido da lista." });
        });
    }

    [HttpPost("anotacoes")]
    public Task<IActionResult> CriarAnotacao([FromBody] CriarAnotacaoRequest request)
    {
        return ExecutarAsync(async () =>
        {
            var id = await _estudoService.CriarAnotacaoAsync(_currentUser.UserId, request.PaginaId, request.Trecho);
            return Ok(new { id, mensagem = "Anotação registrada com sucesso." });
        });
    }

    [HttpDelete("anotacoes/{id:int}")]
    public Task<IActionResult> ExcluirAnotacao(int id)
    {
        return ExecutarAsync(async () =>
        {
            await _estudoService.ExcluirAnotacaoAsync(_currentUser.UserId, id);
            return Ok(new { mensagem = "Anotação excluída." });
        });
    }
}
