using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Observatorio.Domain.DTO;
using Observatorio.Domain.DTO.Requests;
using Observatorio.Domain.Interfaces.Application;

namespace Observatorio.Api.Controllers;

// Área pessoal: tudo é do usuário do token (RLS no banco via app.current_user_id + filtro por usuario_id).
[Route("api/[controller]")]
[Authorize]
public class EstudoController : ObservatorioControllerBase
{
    private readonly IEstudoService _service;

    public EstudoController(IEstudoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<RetornoApi>> ObterResumo()
        => Ok(RetornoApi.Sucesso(await _service.ObterResumoUsuarioAsync(ObterAuth())));

    [HttpGet("listas")]
    public async Task<ActionResult<RetornoApi>> ListarMinhasListas()
        => Ok(RetornoApi.Sucesso(await _service.ListarMinhasListasAsync(ObterAuth())));

    [HttpPost("listas")]
    public async Task<ActionResult<RetornoApi>> CriarLista([FromBody] CriarListaRequest request)
    {
        var id = await _service.CriarListaAsync(ObterAuth(), request.NomeLista);
        return Ok(RetornoApi.Sucesso(new { id }, $"Lista \"{request.NomeLista}\" criada com sucesso."));
    }

    [HttpDelete("listas/{id:int}")]
    public async Task<ActionResult<RetornoApi>> ExcluirLista(int id)
    {
        await _service.ExcluirListaAsync(ObterAuth(), id);
        return Ok(RetornoApi.Sucesso(message: "Lista removida."));
    }

    [HttpPost("listas/itens")]
    public async Task<ActionResult<RetornoApi>> AdicionarItem([FromBody] AdicionarItemListaRequest request)
    {
        await _service.AdicionarItemListaAsync(ObterAuth(), request.ListaId, request.PublicacaoId, request.PaginaId);
        return Ok(RetornoApi.Sucesso(message: "Página adicionada à sua lista de leitura."));
    }

    [HttpDelete("listas/itens/{id:int}")]
    public async Task<ActionResult<RetornoApi>> RemoverItem(int id)
    {
        await _service.RemoverItemListaAsync(ObterAuth(), id);
        return Ok(RetornoApi.Sucesso(message: "Item removido da lista."));
    }

    [HttpPost("anotacoes")]
    public async Task<ActionResult<RetornoApi>> CriarAnotacao([FromBody] CriarAnotacaoRequest request)
    {
        var id = await _service.CriarAnotacaoAsync(ObterAuth(), request.PaginaId, request.Trecho);
        return Ok(RetornoApi.Sucesso(new { id }, "Anotação registrada com sucesso."));
    }

    [HttpDelete("anotacoes/{id:int}")]
    public async Task<ActionResult<RetornoApi>> ExcluirAnotacao(int id)
    {
        await _service.ExcluirAnotacaoAsync(ObterAuth(), id);
        return Ok(RetornoApi.Sucesso(message: "Anotação excluída."));
    }
}
