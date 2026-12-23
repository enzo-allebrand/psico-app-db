using Observatorio.Domain.DTO;
using Observatorio.Common;
using Observatorio.Domain.DTO.Auth;
using Observatorio.Domain.Entities;
using Observatorio.Domain.Exceptions;
using Observatorio.Domain.Interfaces.Application;
using Observatorio.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace Observatorio.Application.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly ILogger<UsuarioService> _logger;

    public UsuarioService(IUsuarioRepository usuarioRepository, ILogger<UsuarioService> logger)
    {
        _usuarioRepository = usuarioRepository;
        _logger = logger;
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

        // Autocadastro só como profissional ou estudante: curador, gestor e admin são atribuídos pelo administrador.
        var perfilNormalizado = (perfil ?? string.Empty).Trim().ToLowerInvariant();
        if (!PerfisUsuario.Autocadastro.Contains(perfilNormalizado))
        {
            throw new RegraNegocioException("Escolha Psicóloga(o) de serviço ou Estudante. Os demais perfis são atribuídos pela administração.");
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

    public async Task<IReadOnlyList<UsuarioAdminDto>> ListarAsync()
        => (await _usuarioRepository.ListarTodosAsync())
            .Select(u => new UsuarioAdminDto
            {
                Id = u.Id,
                Nome = u.Nome,
                Email = u.Email,
                Municipio = u.Municipio,
                Perfil = u.Perfil
            })
            .ToList();

    public async Task AlterarPerfilAsync(AuthData auth, int usuarioId, string perfil)
    {
        var perfilNormalizado = (perfil ?? string.Empty).Trim().ToLowerInvariant();
        if (!PerfisUsuario.Todos.Contains(perfilNormalizado))
        {
            throw new RegraNegocioException("Perfil de usuário inválido.");
        }

        // Evita o portal ficar sem administrador por engano: o próprio perfil não muda por aqui.
        if (usuarioId == auth.IdUsuario)
        {
            throw new RegraNegocioException("Você não pode alterar o seu próprio perfil.");
        }

        var usuario = await _usuarioRepository.ObterPorIdAsync(usuarioId)
                      ?? throw new RegraNegocioException("Usuário não encontrado.");

        if (string.Equals(usuario.Perfil, perfilNormalizado, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        await _usuarioRepository.AtualizarPerfilAsync(usuarioId, perfilNormalizado);

        _logger.LogInformation("Administrador {AdminId} alterou o perfil do usuário {UsuarioId} de {PerfilAnterior} para {PerfilNovo}.",
            auth.IdUsuario, usuarioId, usuario.Perfil, perfilNormalizado);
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
            IsGestor = string.Equals(usuario.Perfil, PerfisUsuario.Gestor, StringComparison.OrdinalIgnoreCase),
            IsAdmin = string.Equals(usuario.Perfil, PerfisUsuario.Admin, StringComparison.OrdinalIgnoreCase)
        };
}
