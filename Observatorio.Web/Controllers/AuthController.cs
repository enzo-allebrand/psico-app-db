using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Observatorio.Application.Interfaces;
using Observatorio.Domain.Entities;
using Observatorio.Web.Contracts;
using Observatorio.Web.Security;

namespace Observatorio.Web.Controllers;

[Route("api/[controller]")]
public class AuthController : ApiControllerBase
{
    private readonly IAuthService _authService;
    private readonly ICurrentUserAccessor _currentUser;

    public AuthController(IAuthService authService, ICurrentUserAccessor currentUser)
    {
        _authService = authService;
        _currentUser = currentUser;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        return ExecutarAsync(async () =>
        {
            var usuario = await _authService.AutenticarAsync(request.Email, request.Senha);
            if (usuario is null)
            {
                return Unauthorized(new { erro = "E-mail ou senha inválidos." });
            }

            await EfetuarSignInAsync(usuario);
            return Ok(new { mensagem = "Autenticado com sucesso." });
        });
    }

    [HttpPost("cadastro")]
    [AllowAnonymous]
    public Task<IActionResult> Cadastro([FromBody] CadastroRequest request)
    {
        return ExecutarAsync(async () =>
        {
            await _authService.RegistrarUsuarioAsync(request.Nome, request.Email, request.Senha, request.ConfirmarSenha, request.Perfil, request.Municipio);
            return Ok(new { mensagem = "Conta criada com sucesso. Faça login para acessar o portal." });
        });
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok(new { mensagem = "Sessão encerrada." });
    }

    [HttpGet("me")]
    [Authorize]
    public IActionResult Me()
    {
        return Ok(new
        {
            id = _currentUser.UserId,
            nome = _currentUser.Nome,
            email = _currentUser.Email,
            perfil = _currentUser.Perfil,
            municipio = _currentUser.Municipio,
            isCurador = _currentUser.IsCurador,
            isGestor = _currentUser.IsGestor
        });
    }

    private Task EfetuarSignInAsync(Usuario usuario)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.Nome),
            new(ClaimTypes.Email, usuario.Email),
            new(ClaimTypes.Role, usuario.Perfil),
            new("municipio", usuario.Municipio)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        return HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties { IsPersistent = true });
    }
}
