using Observatorio.Domain.Entities;

namespace Observatorio.Domain.Interfaces.Repositories;

public interface IUsuarioRepository
{
    Task<Usuario?> ObterPorEmailAsync(string email);
    Task<Usuario?> ObterPorIdAsync(int id);
    Task<IReadOnlyList<Usuario>> ListarTodosAsync();
    Task<int> CriarAsync(Usuario usuario);

    // Devolve quantas linhas mudaram (0 = usuário não existe).
    Task<int> AtualizarPerfilAsync(int id, string perfil);
}
