using Observatorio.Common;
using Observatorio.Domain.DTO.Auth;
using Observatorio.Domain.Entities;
using Observatorio.Domain.Exceptions;
using Observatorio.Domain.Interfaces.Application;
using Observatorio.Domain.Interfaces.Repositories;

namespace Observatorio.Application.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _usuarioRepository;

    public UsuarioService(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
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

        var perfilNormalizado = (perfil ?? string.Empty).Trim().ToLowerInvariant();
        if (!PerfisUsuario.Todos.Contains(perfilNormalizado))
        {
            throw new RegraNegocioException("Perfil de usuário inválido.");
        }

        var novoUsuario = new Usuario
        {
            Nome = nome.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            Senha = Criptografia.GerarMd5(senha),
            Perfil = perfilNormalizado,
            Municipio = municipio.Trim()
        };

        novoUsuario.Id = await _usuarioRepository.CriarAsync(novoUsuario);
        return novoUsuario;
    }

    public async Task<UsuarioLogadoDTO> ObterUsuarioLogadoAsync(AuthData auth)
    {
        var usuario = await _usuarioRepository.ObterPorIdAsync(auth.IdUsuario)
                      ?? throw new NaoAutenticadoException("Sessão inválida. Faça login novamente.");

        return MapearUsuarioLogado(usuario);
    }

    internal static UsuarioLogadoDTO MapearUsuarioLogado(Usuario usuario)
        => new()
        {
            Id = usuario.Id,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Perfil = usuario.Perfil,
            Municipio = usuario.Municipio,
            IsCurador = string.Equals(usuario.Perfil, PerfisUsuario.Curador, StringComparison.OrdinalIgnoreCase),
            IsGestor = string.Equals(usuario.Perfil, PerfisUsuario.Gestor, StringComparison.OrdinalIgnoreCase)
        };
}
