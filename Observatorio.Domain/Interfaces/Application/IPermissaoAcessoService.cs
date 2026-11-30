using Observatorio.Domain.DTO.Auth;

namespace Observatorio.Domain.Interfaces.Application;

// Decide se o perfil do usuário pode abrir uma tela do App.Web (CatalogoTelas). Usado pelo
// Acesso/VerificarTela, chamado pelo core/controleAcesso.js de cada página.
public interface IPermissaoAcessoService
{
    bool PodeAcessarTela(AuthData auth, string? url);
}
