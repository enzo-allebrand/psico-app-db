using Observatorio.Domain.DTO;
using Observatorio.Domain.DTO.Auth;
using Observatorio.Domain.Entities;

namespace Observatorio.Domain.Interfaces.Application;

public interface IUsuarioService
{
    Task<Usuario> RegistrarUsuarioAsync(string nome, string email, string senha, string confirmarSenha, string perfil, string municipio);
    Task<UsuarioLogadoDTO> ObterUsuarioLogadoAsync(AuthData auth);

    // Tela Usuários (só administrador).
    Task<IReadOnlyList<UsuarioAdminDto>> ListarAsync();
    Task AlterarPerfilAsync(AuthData auth, int usuarioId, string perfil);
}
