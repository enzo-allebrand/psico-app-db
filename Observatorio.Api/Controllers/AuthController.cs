using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Observatorio.Domain.DTO;
using Observatorio.Domain.DTO.Requests;
using Observatorio.Domain.Interfaces.Application;

namespace Observatorio.Api.Controllers;

// Login (emite o JWT), cadastro e dados do usuário logado. "Sair" é só apagar o cookie CP-Token no front.
[Route("api/[controller]")]
public class AuthController : ObservatorioControllerBase
{
    private readonly ILoginService _loginService;
    private readonly IUsuarioService _usuarioService;

    public AuthController(ILoginService loginService, IUsuarioService usuarioService)
    {
        _loginService = loginService;
        _usuarioService = usuarioService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(Startup.PoliticaLogin)]
    public async Task<ActionResult<RetornoApi>> Login([FromBody] LoginRequest request)
    {
        var login = await _loginService.LogarAsync(request.Email, request.Senha);
        return Ok(RetornoApi.Sucesso(login.Usuario, "Autenticado com sucesso.", JwtOptions.Token(login.Auth)));
    }

    [HttpPost("cadastro")]
    [AllowAnonymous]
    [EnableRateLimiting(Startup.PoliticaLogin)]
    public async Task<ActionResult<RetornoApi>> Cadastro([FromBody] CadastroRequest request)
    {
        await _usuarioService.RegistrarUsuarioAsync(request.Nome, request.Email, request.Senha, request.ConfirmarSenha, request.Perfil, request.Municipio);
        return Ok(RetornoApi.Sucesso(message: "Conta criada com sucesso. Faça login para acessar o portal."));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<RetornoApi>> Me()
        => Ok(RetornoApi.Sucesso(await _usuarioService.ObterUsuarioLogadoAsync(ObterAuth())));
}
