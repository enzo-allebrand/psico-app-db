using Observatorio.Domain.Entities;

namespace Observatorio.Application.Interfaces;

public interface IAuthService
{
    Task<Usuario?> AutenticarAsync(string email, string senha);
    Task<Usuario> RegistrarUsuarioAsync(string nome, string email, string senha, string confirmarSenha, string perfil, string municipio);
    Task<IReadOnlyList<Usuario>> ListarContasDemoAsync();
}
