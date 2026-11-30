using Observatorio.Domain.Entities;

namespace Observatorio.Domain.Interfaces.Repositories;

public interface IUsuarioRepository
{
    Task<Usuario?> ObterPorEmailAsync(string email);
    Task<Usuario?> ObterPorIdAsync(int id);
    Task<IReadOnlyList<Usuario>> ListarTodosAsync();
    Task<int> CriarAsync(Usuario usuario);
}
