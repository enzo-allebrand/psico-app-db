using Observatorio.Common;
using Observatorio.Domain.DTO.Auth;
using Observatorio.Domain.Entities;
using Observatorio.Domain.Interfaces.Application;

namespace Observatorio.Application.Services;

public class PermissaoAcessoService : IPermissaoAcessoService
{
    public bool PodeAcessarTela(AuthData auth, string? url)
        => CatalogoTelas.PodeAcessar(PerfisUsuario.ParaPerfil(auth.Permissao), url);
}
