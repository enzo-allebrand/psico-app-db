using System.Security.Cryptography;
using System.Text;
using Observatorio.Application.Interfaces;
using Observatorio.Domain.Entities;
using Observatorio.Domain.Exceptions;

namespace Observatorio.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarioRepository;

    public AuthService(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public async Task<Usuario?> AutenticarAsync(string email, string senha)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
        {
            throw new RegraNegocioException("Informe seu e-mail e sua senha.");
        }

        var usuario = await _usuarioRepository.ObterPorEmailAsync(email.Trim().ToLowerInvariant());
        if (usuario is null)
        {
            return null;
        }

        var senhaHash = GerarMd5(senha);
        if (!string.Equals(usuario.Senha, senhaHash, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return usuario;
    }

    public async Task<Usuario> RegistrarUsuarioAsync(string nome, string email, string senha, string confirmarSenha, string perfil, string municipio)
    {
        if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(municipio))
        {
            throw new RegraNegocioException("Preencha nome, e-mail e município.");
        }

        if (string.IsNullOrWhiteSpace(senha) || senha.Length < 4)
        {
            throw new RegraNegocioException("A senha deve conter pelo menos 4 caracteres.");
        }

        if (!string.Equals(senha, confirmarSenha, StringComparison.Ordinal))
        {
            throw new RegraNegocioException("A confirmação de senha não confere.");
        }

        var perfilNormalizado = perfil.Trim().ToLowerInvariant();
        if (!PerfisUsuario.Todos.Contains(perfilNormalizado))
        {
            throw new RegraNegocioException("Perfil de usuário inválido.");
        }

        var novoUsuario = new Usuario
        {
            Nome = nome.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            Senha = GerarMd5(senha),
            Perfil = perfilNormalizado,
            Municipio = municipio.Trim()
        };

        novoUsuario.Id = await _usuarioRepository.CriarAsync(novoUsuario);
        return novoUsuario;
    }

    public Task<IReadOnlyList<Usuario>> ListarContasDemoAsync() => _usuarioRepository.ListarTodosAsync();

    public static string GerarMd5(string valor)
    {
        var bytes = MD5.HashData(Encoding.UTF8.GetBytes(valor));
        return Convert.ToHexStringLower(bytes);
    }
}
