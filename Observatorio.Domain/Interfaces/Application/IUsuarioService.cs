using Observatorio.Domain.DTO.Auth;
using Observatorio.Domain.Entities;

namespace Observatorio.Domain.Interfaces.Application;

public interface IUsuarioService
{
    Task<Usuario> RegistrarUsuarioAsync(string nome, string email, string senha, string confirmarSenha, string perfil, string municipio);
    Task<UsuarioLogadoDTO> ObterUsuarioLogadoAsync(AuthData auth);
}
