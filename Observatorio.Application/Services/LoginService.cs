using Observatorio.Common;
using Observatorio.Domain.DTO.Auth;
using Observatorio.Domain.Entities;
using Observatorio.Domain.Exceptions;
using Observatorio.Domain.Interfaces.Application;
using Observatorio.Domain.Interfaces.Repositories;

namespace Observatorio.Application.Services;

public class LoginService : ILoginService
{
    private const string MensagemCredenciaisInvalidas = "E-mail ou senha inválidos.";

    private readonly IUsuarioRepository _usuarioRepository;

    public LoginService(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public async Task<LoginResultadoDTO> LogarAsync(string email, string senha)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
        {
            throw new RegraNegocioException("Informe seu e-mail e sua senha.");
        }

        var usuario = await _usuarioRepository.ObterPorEmailAsync(email.Trim().ToLowerInvariant());

        // Mesma mensagem para e-mail inexistente e senha errada (não revela quais e-mails têm conta).
        if (usuario is null || !Criptografia.ConferirMd5(senha, usuario.Senha))
        {
            throw new NaoAutenticadoException(MensagemCredenciaisInvalidas);
        }

        return new LoginResultadoDTO
        {
            Auth = new AuthData(usuario.Id, PerfisUsuario.ParaTipo(usuario.Perfil)),
            Usuario = UsuarioService.MapearUsuarioLogado(usuario)
        };
    }
}
