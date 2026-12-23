using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Observatorio.Api.Auth;
using Observatorio.Domain.DTO;
using Observatorio.Domain.DTO.Requests;
using Observatorio.Domain.Interfaces.Application;

namespace Observatorio.Api.Controllers;

// Manutenção de usuários: só o administrador lista e atribui perfis (curador, gestor, admin...).
[Route("api/usuarios")]
[Authorize(Policy = Politicas.Administrador)]
public class UsuariosController : ObservatorioControllerBase
{
    private readonly IUsuarioService _service;

    public UsuariosController(IUsuarioService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<RetornoApi>> Listar()
        => Ok(RetornoApi.Sucesso(await _service.ListarAsync()));

    [HttpPut("{id:int}/perfil")]
    public async Task<ActionResult<RetornoApi>> AlterarPerfil(int id, [FromBody] AlterarPerfilRequest request)
    {
        await _service.AlterarPerfilAsync(ObterAuth(), id, request.Perfil);
        return Ok(RetornoApi.Sucesso(message: "Perfil atualizado. A pessoa precisa entrar de novo para ver as novas telas."));
    }
}
